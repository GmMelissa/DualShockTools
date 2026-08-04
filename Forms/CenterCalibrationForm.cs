using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using DualShockTools.Core;

namespace DualShockTools.Forms;

/// <summary>Step-by-step (manual or quick) stick center calibration.</summary>
public sealed partial class CenterCalibrationForm : Form
{
    private readonly ControllerManager _manager;
    private readonly Action<bool, string> _doneCallback;

    private int _step;

    public CenterCalibrationForm()
    {
        InitializeComponent();
    }

    public CenterCalibrationForm(ControllerManager manager, Action<bool, string> doneCallback = null)
    {
        InitializeComponent();
        _manager = manager;
        _doneCallback = doneCallback;

        Shown += async (s, e) => await ShowStep(1);
    }

    private void SetInstruction(string text) => _instruction.Text = text;

    private Task ShowStep(int step)
    {
        _step = step;
        _steps.SelectedIndex = step - 1;

        switch (step)
        {
            case 1:
                SetInstruction(
                    "Welcome to the stick center-calibration wizard!\n\n" +
                    "This tool will guide you in re-centering the analog sticks of your controller.\n\n" +
                    "Please be aware that, once the calibration is running, it cannot be canceled. Do not close this window or disconnect your controller until it is completed.\n\n" +
                    "Press Start to begin calibration.");
                _nextBtn.Text = "Start";
                _quickBtn.Visible = true;
                break;
            case 2:
                SetInstruction("Please move both sticks to the top-left corner and release them.\n\nWhen the sticks are back in the center, press Continue.");
                _nextBtn.Text = "Continue";
                _quickBtn.Visible = false;
                break;
            case 3:
                SetInstruction("Please move both sticks to the top-right corner and release them.\n\nWhen the sticks are back in the center, press Continue.");
                _nextBtn.Text = "Continue";
                break;
            case 4:
                SetInstruction("Please move both sticks to the bottom-left corner and release them.\n\nWhen the sticks are back in the center, press Continue.");
                _nextBtn.Text = "Continue";
                break;
            case 5:
                SetInstruction("Please move both sticks to the bottom-right corner and release them.\n\nWhen the sticks are back in the center, press Continue.");
                _nextBtn.Text = "Continue";
                break;
            case 6:
                SetInstruction("Calibration completed successfully!\n\nHave a nice day :)");
                _nextBtn.Text = "Done";
                break;
        }
        return Task.CompletedTask;
    }

    private async void QuickBtn_Click(object sender, EventArgs e) => await RunQuickCalibration();

    private async void NextBtn_Click(object sender, EventArgs e) => await OnNext();

    private async Task OnNext()
    {
        try
        {
            _nextBtn.Enabled = false;
            switch (_step)
            {
                case 1:
                    SetInstruction("Initializing...");
                    await Utils.Sleep(100);
                    await _manager.CalibrateSticksBegin();
                    await ShowStep(2);
                    break;
                case 2:
                    await Sample();
                    await ShowStep(3);
                    break;
                case 3:
                    await Sample();
                    await ShowStep(4);
                    break;
                case 4:
                    await Sample();
                    await ShowStep(5);
                    break;
                case 5:
                    await Sample();
                    await Utils.Sleep(200);
                    SetInstruction("Storing calibration...");
                    await Utils.Sleep(500);
                    await _manager.CalibrateSticksEnd();
                    await ShowStep(6);
                    break;
                case 6:
                    _doneCallback?.Invoke(true, "Stick calibration completed");
                    Close();
                    return;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Calibration error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            _doneCallback?.Invoke(false, ex.Message);
            Close();
            return;
        }
        finally
        {
            _nextBtn.Enabled = true;
        }
    }

    private async Task Sample()
    {
        SetInstruction("Sampling...");
        await Utils.Sleep(150);
        await _manager.CalibrateSticksSample();
    }

    private async Task RunQuickCalibration()
    {
        try
        {
            _quickBtn.Enabled = false;
            _nextBtn.Enabled = false;
            _steps.Enabled = false;
            _instruction.Visible = false;
            _quickBtn.Visible = false;
            _progressLabel.Visible = true;
            _progress.Visible = true;

            var result = await _manager.CalibrateSticks(p => _progress.Value = p);
            await Utils.Sleep(500);
            _doneCallback?.Invoke(result.Success, result.Message);
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Calibration error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            _doneCallback?.Invoke(false, ex.Message);
            Close();
        }
    }
}
