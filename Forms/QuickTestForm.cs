using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DualShockTools.Core;

namespace DualShockTools.Forms;

/// <summary>Quick hardware test wizard (port of quick-test-modal.js, without SVG/mic capture).</summary>
public sealed partial class QuickTestForm : Form, IControllerInputConsumer
{
    private static readonly string[] TestSequence = { "usb", "buttons", "adaptive", "haptic", "lights", "speaker" };
    private static readonly Dictionary<string, string> TestNames = new()
    {
        ["usb"] = "USB Connector",
        ["buttons"] = "Buttons",
        ["haptic"] = "Haptic Vibration",
        ["adaptive"] = "Adaptive Trigger",
        ["lights"] = "Lights",
        ["speaker"] = "Speaker",
    };

    private static readonly string[] Buttons =
        { "triangle", "cross", "circle", "square", "l1", "r1", "l2", "r2", "l3", "r3", "up", "down", "left", "right", "create", "touchpad", "options", "ps", "mute" };

    private static readonly string[] CheckOnceButtons =
        { "create", "touchpad", "options", "l3", "ps", "mute", "r3" };

    private readonly ControllerManager _manager;
    private readonly List<string> _supported;
    private readonly List<string> _activeTests;
    private readonly HashSet<string> _skipped = new();
    private readonly Dictionary<string, bool?> _results = new();
    private readonly Dictionary<string, int> _buttonPressCount = new();
    private readonly Dictionary<string, System.Windows.Forms.Timer> _longPressTimers = new();
    private readonly Dictionary<string, Label> _buttonChips = new();
    private readonly HashSet<string> _analogDown = new();
    private const int AnalogPressThreshold = 1;

    private string _currentTest;
    private bool _isTransitioning;
    private bool _runningButtonsTest;

    public QuickTestForm()
    {
        InitializeComponent();
    }

    public QuickTestForm(ControllerManager manager)
    {
        InitializeComponent();

        _manager = manager;
        _supported = manager.GetSupportedQuickTests();

        // Load skipped tests from storage
        var saved = Storage.GetObject<List<string>>("QUICK_TEST_SKIPPED_TESTS");
        if (saved != null)
            foreach (var t in saved.Where(t => TestSequence.Contains(t)))
                _skipped.Add(t);

        _activeTests = TestSequence.Where(t => !_skipped.Contains(t) && _supported.Contains(t)).ToList();

        foreach (var t in _activeTests)
        {
            var item = new ListViewItem(TestNames[t]);
            item.SubItems.Add("Not tested");
            _testList.Items.Add(item);
        }

        Shown += async (s, e) =>
        {
            StartTestSequence();
            await Task.CompletedTask;
        };

        FormClosing += (s, e) => StopAllTests();
    }

    // ---------- Public input entry point (UI thread) ----------

    public void HandleControllerInput(InputChangeSet result)
    {
        if (_isTransitioning) return;

        var battery = result.BatteryStatus;
        if (battery != null && (battery.IsError || battery.ChargeLevel <= 5))
            _batteryWarning.Visible = true;

        var changes = result.Changes;

        if (_currentTest == "buttons")
        {
            TrackButtonPresses(changes);
            return;
        }

        if (changes.TryGetValue("square", out object sq) && sq is true)
        {
            SetTransitioning();
            if (_currentTest == null)
            {
                if (FirstUntested() == null)
                    Close();
                else
                    StartTestSequence();
            }
            else
                CompleteTest(_currentTest, true);
        }
        else if (_currentTest != null && changes.TryGetValue("cross", out object cr) && cr is true)
        {
            SetTransitioning();
            CompleteTest(_currentTest, false);
        }
        else if (changes.TryGetValue("triangle", out object tr) && tr is true)
        {
            SetTransitioning();
            MoveToPreviousTest();
        }
        else if (changes.TryGetValue("circle", out object ci) && ci is true)
        {
            SetTransitioning();
            if (_currentTest != null)
                SkipCurrentTest();
            else
                Close();
        }
    }

    // ---------- Test sequence ----------

    private void StartTestSequence()
    {
        if (_currentTest != null) return;
        var next = FirstUntested();
        if (next == null)
        {
            Close();
            return;
        }
        ShowTest(next);
        _instruction.Text = "Press [square] to Pass, [cross] to Fail, or [circle] to skip.";
    }

    private void ShowTest(string testType)
    {
        _currentTest = testType;
        _testList.Items.OfType<ListViewItem>()
            .FirstOrDefault(i => i.Text == TestNames[testType])?.EnsureVisible();

        _contentPanel.Controls.Clear();
        _contentY = 4; // Reset the Y position
        _contentPanel.AutoScroll = true; // Enable auto-scroll

        // Set the panel to auto-scroll and handle resizing
        _contentPanel.AutoScrollMinSize = new Size(0, 0);

        if (testType == null) return;

        _backBtn.Enabled = _activeTests.IndexOf(testType) > 0;

        StopCurrentAutoTest(testType);
        switch (testType)
        {
            case "usb":
                AddText("This test checks the reliability of the USB port.");
                AddText("Wiggle the USB cable to see if the controller disconnects.");
                AddWarn("Be gentle to avoid damage.");
                break;
            case "buttons":
                BuildButtonsTest();
                StartButtonsTest();
                break;
            case "haptic":
                AddText("This test will activate the controller's vibration motors, first the heavy one, and then the light one.");
                AddText("Feel for vibration in the controller.");
                AddActionButton("Run test", () => _ = RunHapticTest());
                _ = RunHapticTest();
                break;
            case "adaptive":
                AddText("This test will enable heavy resistance on both L2 and R2 triggers.");
                AddText("Press L2 and R2 triggers to feel the trigger resistance.");
                _ = _manager.CurrentController.SetAdaptiveTrigger("single", 20, 120, 255);
                break;
            case "lights":
                AddText("This test will cycle through red, green, and blue colors on the controller lightbar, animate the player indicator lights, and flash the mute button.");
                AddText("Watch the controller lights change colors, the player lights animate, and the mute button flash.");
                StartLightsTest();
                break;
            case "speaker":
                AddText("This test will play a tone through the controller's built-in speaker.");
                AddText("Listen for a tone from the controller speaker.");
                AddActionButton("Play tone", () => _ = _manager.SetSpeakerTone(300, null, "speaker"));
                _ = _manager.SetSpeakerTone(300, null, "speaker");
                break;
        }

        // Force a final scroll to bottom after all content is added
        if (_contentPanel.Controls.Count > 0)
        {
            _contentPanel.ScrollControlIntoView(
                _contentPanel.Controls[_contentPanel.Controls.Count - 1]
            );
        }

        UpdateSummary();
        UpdateInstructionText();
    }

    private void UpdateInstructionText()
    {
        if (_currentTest == "buttons")
            _instruction.Text = "Test all buttons, or long-press [square] to Pass and [cross] to Fail, or [circle] to skip.";
        else if (_currentTest != null)
            _instruction.Text = "Press [square] to Pass, [cross] to Fail, or [circle] to skip.";
        else
            _instruction.Text = "Press [square] to begin or [circle] to close.";
    }

    private void CompleteTest(string testType, bool passed)
    {
        if (testType == null) return;
        _results[testType] = passed;
        StopCurrentAutoTest(testType);

        var item = _testList.Items.OfType<ListViewItem>().FirstOrDefault(i => i.Text == TestNames[testType]);
        if (item != null)
        {
            item.SubItems[1].Text = passed ? "Passed" : "Failed";
            item.SubItems[1].ForeColor = passed ? Color.ForestGreen : Color.Firebrick;
        }

        UpdateSummary();
        AdvanceNext(testType);
    }

    private void SkipCurrentTest()
    {
        if (_currentTest == null) return;
        _skipped.Add(_currentTest);
        Storage.SetObject("QUICK_TEST_SKIPPED_TESTS", _skipped.ToList());
        StopCurrentAutoTest(_currentTest);

        var item = _testList.Items.OfType<ListViewItem>().FirstOrDefault(i => i.Text == TestNames[_currentTest]);
        item?.Remove();
        _activeTests.Remove(_currentTest);

        UpdateSummary();
        AdvanceNext(_currentTest);
    }

    private void MoveToPreviousTest()
    {
        if (_currentTest == null) return;
        int idx = _activeTests.IndexOf(_currentTest);
        if (idx <= 0) return;
        ShowTest(_activeTests[idx - 1]);
    }

    private void AdvanceNext(string currentTest)
    {
        int idx = _activeTests.IndexOf(currentTest);
        for (int i = idx + 1; i < _activeTests.Count; i++)
        {
            var next = _activeTests[i];
            if (!_results.ContainsKey(next))
            {
                ShowTest(next);
                return;
            }
        }
        _currentTest = null;
        _contentPanel.Controls.Clear();
        UpdateSummary();
        UpdateInstructionText();
    }

    private string FirstUntested() => _activeTests.FirstOrDefault(t => !_results.ContainsKey(t));

    private void UpdateSummary()
    {
        int completed = _results.Count;
        int passed = _results.Values.Count(v => v == true);
        int numTests = _activeTests.Count;
        int skipped = _skipped.Count;

        if (completed + skipped == 0)
        {
            _summary.Text = "No tests completed yet.";
            _summary.ForeColor = SystemColors.GrayText;
        }
        else
        {
            var text = $"{completed}/{numTests} tests completed. {passed} passed, {completed - passed} failed.";
            if (skipped > 0) text += $" {skipped} skipped.";
            _summary.Text = text;
            _summary.ForeColor = completed + skipped == numTests ? Color.ForestGreen : Color.SteelBlue;
        }
    }

    // ---------- Auto tests ----------

    private void StopCurrentAutoTest(string testType)
    {
        switch (testType)
        {
            case "adaptive":
                _ = _manager.CurrentController.SetAdaptiveTriggerOff();
                break;
            case "lights":
                StopLightsTest();
                break;
            case "buttons":
                StopButtonsTest();
                break;
        }
    }

    private void StopAllTests()
    {
        StopLightsTest();
        _ = _manager.CurrentController.SetAdaptiveTriggerOff();
        _ = _manager.CurrentController.ResetLights();
        StopButtonsTest();
    }

    private async Task RunHapticTest()
    {
        try
        {
            await _manager.SetVibration(255, 0, 500);
            await Task.Delay(500);
            await _manager.SetVibration(0, 255, 500);
        }
        catch { /* ignore */ }
    }

    private System.Windows.Forms.Timer _lightsTimer;
    private int _lightsColorIndex;
    private int _lightsPatternIndex;

    private void StartLightsTest()
    {
        if (_manager.CurrentController.Model != "DS5" && _manager.CurrentController.Model != "DS5_Edge")
        {
            AddWarn("This controller does not support light control. Only DualSense (DS5) controllers support this feature.");
            return;
        }

        _lightsColorIndex = 0;
        _lightsPatternIndex = 0;
        _lightsTimer?.Dispose();
        _lightsTimer = new System.Windows.Forms.Timer { Interval = 200 };
        _lightsTimer.Tick += async (s, e) =>
        {
            try
            {
                int[][] colors = { new[] { 255, 0, 0 }, new[] { 0, 255, 0 }, new[] { 0, 0, 255 } };
                int[] patterns = { 0b10001, 0b01010, 0b00100, 0b01010, 0b10001, 0b11111, 0b00000, 0b11111, 0b00000 };
                var color = colors[_lightsColorIndex];
                await _manager.CurrentController.SetLightbarColor(color[0], color[1], color[2]);
                await _manager.CurrentController.SetPlayerIndicator(patterns[_lightsPatternIndex]);
                _lightsPatternIndex = (_lightsPatternIndex + 1) % patterns.Length;
                if (_lightsPatternIndex == 0)
                    _lightsColorIndex = (_lightsColorIndex + 1) % colors.Length;
            }
            catch { _lightsTimer.Stop(); }
        };
        _ = _manager.CurrentController.SetMuteLed(2);
        _lightsTimer.Start();
    }

    private void StopLightsTest()
    {
        if (_lightsTimer != null)
        {
            _lightsTimer.Stop();
            _lightsTimer.Dispose();
            _lightsTimer = null;
        }
        _ = _manager.CurrentController.ResetLights();
    }

    // ---------- Buttons test ----------

    private void BuildButtonsTest()
    {
        var available = Buttons;
        if (_manager.GetModel() == "DS4")
            available = Buttons.Where(b => b != "mute").ToArray();

        int cols = 5;
        var layout = new TableLayoutPanel
        {
            ColumnCount = cols,
            RowCount = (available.Length + cols - 1) / cols,
            Dock = DockStyle.Top,  // Changed from Fill to Top
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Width = _contentPanel.ClientSize.Width - 10
        };
        _buttonChips.Clear();

        for (int i = 0; i < available.Length; i++)
        {
            string button = available[i];
            var chip = new Label
            {
                Text = button.ToUpperInvariant(),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(74, 40),
                BackColor = Color.FromArgb(255, 165, 0),
                ForeColor = Color.White,
                Font = new Font(Font.FontFamily, 8.5f, FontStyle.Bold),
                Margin = new Padding(4),
                BorderStyle = BorderStyle.FixedSingle,
            };
            _buttonChips[button] = chip;
            layout.Controls.Add(chip, i % cols, i / cols);
        }

        _contentPanel.Controls.Add(layout);
        _contentY += layout.Height + 10;

        // Scroll to show the buttons
        ScrollToBottom();

        foreach (var b in available)
            _buttonPressCount[b] = 0;
    }

    private void ScrollToBottom()
    {
        // Ensure the panel can scroll
        _contentPanel.AutoScroll = true;

        // Force a layout update
        _contentPanel.PerformLayout();

        // Scroll to the bottom
        _contentPanel.ScrollControlIntoView(
            _contentPanel.Controls[_contentPanel.Controls.Count - 1]
        );
    }

    private void StartButtonsTest()
    {
        _runningButtonsTest = true;
        // Reset colors
        foreach (var chip in _buttonChips)
            UpdateChipColor(chip.Key);
    }

    private void StopButtonsTest()
    {
        _runningButtonsTest = false;
        foreach (var timer in _longPressTimers.Values)
        {
            timer.Stop();
            timer.Dispose();
        }
        _longPressTimers.Clear();
    }

    private void TrackButtonPresses(Dictionary<string, object> changes)
    {
        var handledByBoolean = new HashSet<string>();

        foreach (var button in _buttonChips.Keys.ToList())
        {
            bool isFace = button is "cross" or "square" or "triangle" or "circle";

            if (changes.TryGetValue(button, out object v))
            {
                handledByBoolean.Add(button);
                if (v is true)
                {
                    _buttonPressCount[button]++;
                    SetChipPressed(button, true);
                    if (isFace)
                        StartLongPressTimer(button);
                }
                else if (v is false)
                {
                    SetChipPressed(button, false);
                    if (isFace)
                        ClearLongPressTimer(button);
                }
            }
        }

        // Analog L2/R2 (DS5): no digital bits, only l2_analog/r2_analog values.
        foreach (var (analogKey, button) in new[] { ("l2_analog", "l2"), ("r2_analog", "r2") })
        {
            if (handledByBoolean.Contains(button)) continue;
            if (!_buttonChips.ContainsKey(button)) continue;
            if (!changes.TryGetValue(analogKey, out object v) || v is not int value) continue;

            bool pressed = value >= AnalogPressThreshold;
            bool wasDown = _analogDown.Contains(button);
            if (pressed && !wasDown)
            {
                _analogDown.Add(button);
                _buttonPressCount[button]++;
                SetChipPressed(button, true);
            }
            else if (!pressed && wasDown)
            {
                _analogDown.Remove(button);
                SetChipPressed(button, false);
            }
        }

        CheckButtonsTestComplete();
    }

    private void SetChipPressed(string button, bool pressed)
    {
        if (!_buttonChips.TryGetValue(button, out var chip)) return;
        chip.BackColor = pressed ? Color.FromArgb(0, 0, 120) : GetChipColor(button);
        chip.Invalidate();
    }

    private Color GetChipColor(string button)
    {
        int count = _buttonPressCount.GetValueOrDefault(button);
        bool checkOnce = CheckOnceButtons.Contains(button);
        if (checkOnce)
            return count >= 1 ? Color.FromArgb(0x16, 0xc0, 0x16) : Color.FromArgb(255, 165, 0);
        return count switch
        {
            0 => Color.FromArgb(255, 165, 0),
            1 => Color.FromArgb(0xa5, 0xc9, 0xfc),
            2 => Color.FromArgb(0x28, 0x7f, 0xfa),
            _ => Color.FromArgb(0x16, 0xc0, 0x16),
        };
    }

    private void UpdateChipColor(string button)
    {
        if (_buttonChips.TryGetValue(button, out var chip))
            chip.BackColor = GetChipColor(button);
    }

    private void CheckButtonsTestComplete()
    {
        if (!_runningButtonsTest) return;
        bool allPressed = _buttonChips.Keys.All(button =>
        {
            int count = _buttonPressCount.GetValueOrDefault(button);
            bool checkOnce = CheckOnceButtons.Contains(button);
            return checkOnce ? count >= 1 : count >= 3;
        });
        if (allPressed)
        {
            _runningButtonsTest = false;
            var timer = new System.Windows.Forms.Timer { Interval = 500 };
            timer.Tick += (s, e) =>
            {
                timer.Stop();
                timer.Dispose();
                CompleteTest("buttons", true);
            };
            timer.Start();
        }
    }

    private void StartLongPressTimer(string button)
    {
        ClearLongPressTimer(button);
        var timer = new System.Windows.Forms.Timer { Interval = 400 };
        timer.Tick += (s, e) => HandleLongPress(button);
        _longPressTimers[button] = timer;
        timer.Start();
    }

    private void ClearLongPressTimer(string button)
    {
        if (_longPressTimers.TryGetValue(button, out var timer))
        {
            timer.Stop();
            timer.Dispose();
            _longPressTimers.Remove(button);
        }
    }

    private void HandleLongPress(string button)
    {
        ClearLongPressTimer(button);
        if (_currentTest != "buttons") return;
        if (_isTransitioning) return;
        SetTransitioning();

        if (button == "square")
            CompleteTest("buttons", true);
        else if (button == "cross")
            CompleteTest("buttons", false);
        else if (button == "triangle")
            MoveToPreviousTest();
        else if (button == "circle")
            SkipCurrentTest();
    }

    // ---------- Content helpers ----------

    private int _contentY;

    private void AddText(string text)
    {
        var lbl = new Label
        {
            Text = text,
            AutoSize = false,
            Size = new Size(_contentPanel.ClientSize.Width - 20, 40),
            Location = new Point(4, _contentY),
            TextAlign = ContentAlignment.TopLeft,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        _contentPanel.Controls.Add(lbl);
        _contentY += 44;

        // Scroll to bottom after adding
        ScrollToBottom();
    }

    private void AddWarn(string text)
    {
        var lbl = new Label
        {
            Text = text,
            AutoSize = false,
            Size = new Size(_contentPanel.ClientSize.Width - 20, 30),
            Location = new Point(4, _contentY),
            ForeColor = Color.DarkOrange,
            Font = new Font(Font.FontFamily, 9f, FontStyle.Bold),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        _contentPanel.Controls.Add(lbl);
        _contentY += 34;

        // Scroll to bottom after adding
        ScrollToBottom();
    }

    private void AddBullet(string text)
    {
        var lbl = new Label
        {
            Text = "• " + text,
            AutoSize = false,
            Size = new Size(_contentPanel.ClientSize.Width - 20, 30),
            Location = new Point(10, _contentY),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        _contentPanel.Controls.Add(lbl);
        _contentY += 34;

        // Scroll to bottom after adding
        ScrollToBottom();
    }

    private void AddActionButton(string text, Action action)
    {
        var btn = new Button
        {
            Text = text,
            Location = new Point(4, _contentY),
            Size = new Size(140, 30),
            Anchor = AnchorStyles.Top | AnchorStyles.Left
        };
        btn.Click += (s, e) => action();
        _contentPanel.Controls.Add(btn);
        _contentY += 40;

        // Scroll to bottom after adding
        ScrollToBottom();
    }

    private void SetTransitioning()
    {
        _isTransitioning = true;
        var timer = new System.Windows.Forms.Timer { Interval = 750 };
        timer.Tick += (s, e) =>
        {
            timer.Stop();
            timer.Dispose();
            _isTransitioning = false;
        };
        timer.Start();
    }

    // ---------- Designer event handlers ----------

    private void BackBtn_Click(object sender, EventArgs e) => MoveToPreviousTest();

    private void SkipBtn_Click(object sender, EventArgs e) => SkipCurrentTest();

    private void PassBtn_Click(object sender, EventArgs e) => CompleteTest(_currentTest, true);

    private void FailBtn_Click(object sender, EventArgs e) => CompleteTest(_currentTest, false);
}
