namespace DualShockTools;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.Label _controllerLabel;
    private System.Windows.Forms.Label _batteryLabel;
    private System.Windows.Forms.Label _nvsLabel;

    private System.Windows.Forms.TabControl _tabs;
    private System.Windows.Forms.TabPage _controllerTab;
    private System.Windows.Forms.TabPage _testsTab;

    private System.Windows.Forms.GroupBox _stickGroup;
    private DualShockTools.Core.UI.StickDial _leftDial;
    private DualShockTools.Core.UI.StickDial _rightDial;
    private System.Windows.Forms.Label _lxLabel;
    private System.Windows.Forms.Label _lyLabel;
    private System.Windows.Forms.Label _rxLabel;
    private System.Windows.Forms.Label _ryLabel;
    private System.Windows.Forms.CheckBox _circCheck;
    private System.Windows.Forms.CheckBox _zoomCheck;
    private System.Windows.Forms.Label _touchLabel;

    private System.Windows.Forms.GroupBox _buttonGroup;
    private System.Windows.Forms.FlowLayoutPanel _buttonPanel;

    private System.Windows.Forms.GroupBox _actionGroup;
    private System.Windows.Forms.Button _calCenterBtn;
    private System.Windows.Forms.Button _calRangeBtn;
    private System.Windows.Forms.Button _finetuneBtn;
    private System.Windows.Forms.Button _quickTestBtn;
    private System.Windows.Forms.Button _infoBtn;
    private System.Windows.Forms.Button _historyBtn;
    private System.Windows.Forms.Button _writeChangesBtn;
    private System.Windows.Forms.Button _nvsBtn;
    private System.Windows.Forms.Button _resetBtn;
    private System.Windows.Forms.Label _hintLabel;

    private System.Windows.Forms.GroupBox _testsGroup;
    private System.Windows.Forms.Button _quickTestWizardBtn;
    private System.Windows.Forms.Button _hapticTestBtn;
    private System.Windows.Forms.Button _triggerTestBtn;
    private System.Windows.Forms.Button _lightsTestBtn;
    private System.Windows.Forms.Button _speakerTestBtn;
    private System.Windows.Forms.Button _stopTestsBtn;

    private System.Windows.Forms.StatusStrip _statusStrip;
    private System.Windows.Forms.ToolStripStatusLabel _statusLabel;
    private System.Windows.Forms.ToolStripStatusLabel _statusBattery;

    /// <summary>Required method for Designer support.</summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        _controllerLabel = new Label();
        _batteryLabel = new Label();
        _nvsLabel = new Label();
        _tabs = new TabControl();
        _controllerTab = new TabPage();
        _actionGroup = new GroupBox();
        _hintLabel = new Label();
        _resetBtn = new Button();
        _nvsBtn = new Button();
        _writeChangesBtn = new Button();
        _historyBtn = new Button();
        _infoBtn = new Button();
        _quickTestBtn = new Button();
        _finetuneBtn = new Button();
        _calRangeBtn = new Button();
        _calCenterBtn = new Button();
        _buttonGroup = new GroupBox();
        _buttonPanel = new FlowLayoutPanel();
        _stickGroup = new GroupBox();
        _touchLabel = new Label();
        _zoomCheck = new CheckBox();
        _circCheck = new CheckBox();
        _ryLabel = new Label();
        _rxLabel = new Label();
        _lyLabel = new Label();
        _lxLabel = new Label();
        _rightDial = new DualShockTools.Core.UI.StickDial();
        _leftDial = new DualShockTools.Core.UI.StickDial();
        _testsTab = new TabPage();
        _testsGroup = new GroupBox();
        _stopTestsBtn = new Button();
        _speakerTestBtn = new Button();
        _lightsTestBtn = new Button();
        _triggerTestBtn = new Button();
        _hapticTestBtn = new Button();
        _quickTestWizardBtn = new Button();
        _statusStrip = new StatusStrip();
        _statusLabel = new ToolStripStatusLabel();
        _statusBattery = new ToolStripStatusLabel();
        _tabs.SuspendLayout();
        _controllerTab.SuspendLayout();
        _actionGroup.SuspendLayout();
        _buttonGroup.SuspendLayout();
        _stickGroup.SuspendLayout();
        _testsTab.SuspendLayout();
        _testsGroup.SuspendLayout();
        _statusStrip.SuspendLayout();
        SuspendLayout();
        // 
        // _controllerLabel
        // 
        _controllerLabel.AutoSize = true;
        _controllerLabel.Font = new Font("Microsoft Sans Serif", 9.5F, FontStyle.Bold);
        _controllerLabel.Location = new Point(16, 9);
        _controllerLabel.Name = "_controllerLabel";
        _controllerLabel.Size = new Size(179, 16);
        _controllerLabel.TabIndex = 9;
        _controllerLabel.Text = "Controller: not connected";
        // 
        // _batteryLabel
        // 
        _batteryLabel.AutoSize = true;
        _batteryLabel.Location = new Point(236, 9);
        _batteryLabel.Name = "_batteryLabel";
        _batteryLabel.Size = new Size(55, 15);
        _batteryLabel.TabIndex = 8;
        _batteryLabel.Text = "Battery: -";
        // 
        // _nvsLabel
        // 
        _nvsLabel.AutoSize = true;
        _nvsLabel.Location = new Point(376, 9);
        _nvsLabel.Name = "_nvsLabel";
        _nvsLabel.Size = new Size(40, 15);
        _nvsLabel.TabIndex = 7;
        _nvsLabel.Text = "NVS: -";
        // 
        // _tabs
        // 
        _tabs.Controls.Add(_controllerTab);
        _tabs.Controls.Add(_testsTab);
        _tabs.Location = new Point(16, 35);
        _tabs.Name = "_tabs";
        _tabs.SelectedIndex = 0;
        _tabs.Size = new Size(928, 570);
        _tabs.TabIndex = 5;
        // 
        // _controllerTab
        // 
        _controllerTab.Controls.Add(_actionGroup);
        _controllerTab.Controls.Add(_buttonGroup);
        _controllerTab.Controls.Add(_stickGroup);
        _controllerTab.Location = new Point(4, 24);
        _controllerTab.Name = "_controllerTab";
        _controllerTab.Padding = new Padding(3);
        _controllerTab.Size = new Size(920, 542);
        _controllerTab.TabIndex = 0;
        _controllerTab.Text = "Controller";
        _controllerTab.UseVisualStyleBackColor = true;
        // 
        // _actionGroup
        // 
        _actionGroup.Controls.Add(_hintLabel);
        _actionGroup.Controls.Add(_resetBtn);
        _actionGroup.Controls.Add(_nvsBtn);
        _actionGroup.Controls.Add(_writeChangesBtn);
        _actionGroup.Controls.Add(_historyBtn);
        _actionGroup.Controls.Add(_infoBtn);
        _actionGroup.Controls.Add(_quickTestBtn);
        _actionGroup.Controls.Add(_finetuneBtn);
        _actionGroup.Controls.Add(_calRangeBtn);
        _actionGroup.Controls.Add(_calCenterBtn);
        _actionGroup.Location = new Point(458, 12);
        _actionGroup.Name = "_actionGroup";
        _actionGroup.Size = new Size(450, 540);
        _actionGroup.TabIndex = 2;
        _actionGroup.TabStop = false;
        _actionGroup.Text = "Tools";
        // 
        // _hintLabel
        // 
        _hintLabel.ForeColor = SystemColors.GrayText;
        _hintLabel.Location = new Point(16, 440);
        _hintLabel.Name = "_hintLabel";
        _hintLabel.Size = new Size(420, 80);
        _hintLabel.TabIndex = 0;
        _hintLabel.Text = "Connect a DualShock 4, DualSense, DualSense Edge or PSVR2 Sense controller via USB, then run a tool.\r\n\r\nL1+R1: quick test shortcut while connected.";
        // 
        // _resetBtn
        // 
        _resetBtn.Location = new Point(16, 388);
        _resetBtn.Name = "_resetBtn";
        _resetBtn.Size = new Size(410, 36);
        _resetBtn.TabIndex = 8;
        _resetBtn.Text = "Reset controller";
        _resetBtn.UseVisualStyleBackColor = true;
        _resetBtn.Click += ResetBtn_Click;
        // 
        // _nvsBtn
        // 
        _nvsBtn.Location = new Point(16, 344);
        _nvsBtn.Name = "_nvsBtn";
        _nvsBtn.Size = new Size(410, 36);
        _nvsBtn.TabIndex = 7;
        _nvsBtn.Text = "Lock NVS";
        _nvsBtn.UseVisualStyleBackColor = true;
        _nvsBtn.Click += NvsBtn_Click;
        // 
        // _writeChangesBtn
        // 
        _writeChangesBtn.Location = new Point(16, 300);
        _writeChangesBtn.Name = "_writeChangesBtn";
        _writeChangesBtn.Size = new Size(410, 36);
        _writeChangesBtn.TabIndex = 6;
        _writeChangesBtn.Text = "Write changes to controller";
        _writeChangesBtn.UseVisualStyleBackColor = true;
        _writeChangesBtn.Click += WriteChangesBtn_Click;
        // 
        // _historyBtn
        // 
        _historyBtn.Location = new Point(16, 248);
        _historyBtn.Name = "_historyBtn";
        _historyBtn.Size = new Size(410, 36);
        _historyBtn.TabIndex = 5;
        _historyBtn.Text = "Calibration history";
        _historyBtn.UseVisualStyleBackColor = true;
        _historyBtn.Click += HistoryBtn_Click;
        // 
        // _infoBtn
        // 
        _infoBtn.Location = new Point(16, 204);
        _infoBtn.Name = "_infoBtn";
        _infoBtn.Size = new Size(410, 36);
        _infoBtn.TabIndex = 4;
        _infoBtn.Text = "Controller information";
        _infoBtn.UseVisualStyleBackColor = true;
        _infoBtn.Click += InfoBtn_Click;
        // 
        // _quickTestBtn
        // 
        _quickTestBtn.Location = new Point(16, 160);
        _quickTestBtn.Name = "_quickTestBtn";
        _quickTestBtn.Size = new Size(410, 36);
        _quickTestBtn.TabIndex = 3;
        _quickTestBtn.Text = "Quick test";
        _quickTestBtn.UseVisualStyleBackColor = true;
        _quickTestBtn.Click += QuickTestBtn_Click;
        // 
        // _finetuneBtn
        // 
        _finetuneBtn.Location = new Point(16, 116);
        _finetuneBtn.Name = "_finetuneBtn";
        _finetuneBtn.Size = new Size(410, 36);
        _finetuneBtn.TabIndex = 2;
        _finetuneBtn.Text = "Finetune";
        _finetuneBtn.UseVisualStyleBackColor = true;
        _finetuneBtn.Click += FinetuneBtn_Click;
        // 
        // _calRangeBtn
        // 
        _calRangeBtn.Location = new Point(16, 72);
        _calRangeBtn.Name = "_calRangeBtn";
        _calRangeBtn.Size = new Size(410, 36);
        _calRangeBtn.TabIndex = 1;
        _calRangeBtn.Text = "Stick range calibration";
        _calRangeBtn.UseVisualStyleBackColor = true;
        _calRangeBtn.Click += CalRangeBtn_Click;
        // 
        // _calCenterBtn
        // 
        _calCenterBtn.Location = new Point(16, 28);
        _calCenterBtn.Name = "_calCenterBtn";
        _calCenterBtn.Size = new Size(410, 36);
        _calCenterBtn.TabIndex = 0;
        _calCenterBtn.Text = "Stick center calibration";
        _calCenterBtn.UseVisualStyleBackColor = true;
        _calCenterBtn.Click += CalCenterBtn_Click;
        // 
        // _buttonGroup
        // 
        _buttonGroup.Controls.Add(_buttonPanel);
        _buttonGroup.Location = new Point(12, 322);
        _buttonGroup.Name = "_buttonGroup";
        _buttonGroup.Size = new Size(430, 230);
        _buttonGroup.TabIndex = 1;
        _buttonGroup.TabStop = false;
        _buttonGroup.Text = "Buttons";
        // 
        // _buttonPanel
        // 
        _buttonPanel.AutoScroll = true;
        _buttonPanel.Location = new Point(12, 20);
        _buttonPanel.Name = "_buttonPanel";
        _buttonPanel.Size = new Size(406, 200);
        _buttonPanel.TabIndex = 0;
        // 
        // _stickGroup
        // 
        _stickGroup.Controls.Add(_touchLabel);
        _stickGroup.Controls.Add(_zoomCheck);
        _stickGroup.Controls.Add(_circCheck);
        _stickGroup.Controls.Add(_ryLabel);
        _stickGroup.Controls.Add(_rxLabel);
        _stickGroup.Controls.Add(_lyLabel);
        _stickGroup.Controls.Add(_lxLabel);
        _stickGroup.Controls.Add(_rightDial);
        _stickGroup.Controls.Add(_leftDial);
        _stickGroup.Location = new Point(12, 12);
        _stickGroup.Name = "_stickGroup";
        _stickGroup.Size = new Size(430, 300);
        _stickGroup.TabIndex = 0;
        _stickGroup.TabStop = false;
        _stickGroup.Text = "Analog sticks";
        // 
        // _touchLabel
        // 
        _touchLabel.AutoSize = true;
        _touchLabel.Location = new Point(16, 284);
        _touchLabel.Name = "_touchLabel";
        _touchLabel.Size = new Size(70, 15);
        _touchLabel.TabIndex = 0;
        _touchLabel.Text = "Touchpad: -";
        // 
        // _zoomCheck
        // 
        _zoomCheck.AutoSize = true;
        _zoomCheck.Location = new Point(150, 266);
        _zoomCheck.Name = "_zoomCheck";
        _zoomCheck.Size = new Size(94, 19);
        _zoomCheck.TabIndex = 1;
        _zoomCheck.Text = "Center zoom";
        _zoomCheck.CheckedChanged += ZoomCheck_CheckedChanged;
        // 
        // _circCheck
        // 
        _circCheck.AutoSize = true;
        _circCheck.Location = new Point(16, 266);
        _circCheck.Name = "_circCheck";
        _circCheck.Size = new Size(110, 19);
        _circCheck.TabIndex = 2;
        _circCheck.Text = "Show circularity";
        _circCheck.CheckedChanged += CircCheck_CheckedChanged;
        // 
        // _ryLabel
        // 
        _ryLabel.AutoSize = true;
        _ryLabel.Font = new Font("Consolas", 10F);
        _ryLabel.Location = new Point(234, 234);
        _ryLabel.Name = "_ryLabel";
        _ryLabel.Size = new Size(80, 17);
        _ryLabel.TabIndex = 3;
        _ryLabel.Text = "RY: +0.00";
        // 
        // _rxLabel
        // 
        _rxLabel.AutoSize = true;
        _rxLabel.Font = new Font("Consolas", 10F);
        _rxLabel.Location = new Point(234, 214);
        _rxLabel.Name = "_rxLabel";
        _rxLabel.Size = new Size(80, 17);
        _rxLabel.TabIndex = 4;
        _rxLabel.Text = "RX: +0.00";
        // 
        // _lyLabel
        // 
        _lyLabel.AutoSize = true;
        _lyLabel.Font = new Font("Consolas", 10F);
        _lyLabel.Location = new Point(16, 234);
        _lyLabel.Name = "_lyLabel";
        _lyLabel.Size = new Size(80, 17);
        _lyLabel.TabIndex = 5;
        _lyLabel.Text = "LY: +0.00";
        // 
        // _lxLabel
        // 
        _lxLabel.AutoSize = true;
        _lxLabel.Font = new Font("Consolas", 10F);
        _lxLabel.Location = new Point(16, 214);
        _lxLabel.Name = "_lxLabel";
        _lxLabel.Size = new Size(80, 17);
        _lxLabel.TabIndex = 6;
        _lxLabel.Text = "LX: +0.00";
        // 
        // _rightDial
        // 
        _rightDial.BackColor = Color.White;
        _rightDial.Location = new Point(234, 24);
        _rightDial.Name = "_rightDial";
        _rightDial.Size = new Size(180, 180);
        _rightDial.TabIndex = 1;
        // 
        // _leftDial
        // 
        _leftDial.BackColor = Color.White;
        _leftDial.Location = new Point(16, 24);
        _leftDial.Name = "_leftDial";
        _leftDial.Size = new Size(180, 180);
        _leftDial.TabIndex = 0;
        // 
        // _testsTab
        // 
        _testsTab.Controls.Add(_testsGroup);
        _testsTab.Location = new Point(4, 24);
        _testsTab.Name = "_testsTab";
        _testsTab.Padding = new Padding(3);
        _testsTab.Size = new Size(920, 542);
        _testsTab.TabIndex = 1;
        _testsTab.Text = "Tests";
        _testsTab.UseVisualStyleBackColor = true;
        // 
        // _testsGroup
        // 
        _testsGroup.Controls.Add(_stopTestsBtn);
        _testsGroup.Controls.Add(_speakerTestBtn);
        _testsGroup.Controls.Add(_lightsTestBtn);
        _testsGroup.Controls.Add(_triggerTestBtn);
        _testsGroup.Controls.Add(_hapticTestBtn);
        _testsGroup.Controls.Add(_quickTestWizardBtn);
        _testsGroup.Location = new Point(12, 12);
        _testsGroup.Name = "_testsGroup";
        _testsGroup.Size = new Size(430, 320);
        _testsGroup.TabIndex = 0;
        _testsGroup.TabStop = false;
        _testsGroup.Text = "Quick tests";
        // 
        // _stopTestsBtn
        // 
        _stopTestsBtn.Location = new Point(16, 248);
        _stopTestsBtn.Name = "_stopTestsBtn";
        _stopTestsBtn.Size = new Size(398, 36);
        _stopTestsBtn.TabIndex = 5;
        _stopTestsBtn.Text = "Stop active tests";
        _stopTestsBtn.UseVisualStyleBackColor = true;
        _stopTestsBtn.Click += StopTestsBtn_Click;
        // 
        // _speakerTestBtn
        // 
        _speakerTestBtn.Location = new Point(16, 204);
        _speakerTestBtn.Name = "_speakerTestBtn";
        _speakerTestBtn.Size = new Size(398, 36);
        _speakerTestBtn.TabIndex = 4;
        _speakerTestBtn.Text = "Test speaker";
        _speakerTestBtn.UseVisualStyleBackColor = true;
        _speakerTestBtn.Click += SpeakerTestBtn_Click;
        // 
        // _lightsTestBtn
        // 
        _lightsTestBtn.Location = new Point(16, 160);
        _lightsTestBtn.Name = "_lightsTestBtn";
        _lightsTestBtn.Size = new Size(398, 36);
        _lightsTestBtn.TabIndex = 3;
        _lightsTestBtn.Text = "Test lights";
        _lightsTestBtn.UseVisualStyleBackColor = true;
        _lightsTestBtn.Click += LightsTestBtn_Click;
        // 
        // _triggerTestBtn
        // 
        _triggerTestBtn.Location = new Point(16, 116);
        _triggerTestBtn.Name = "_triggerTestBtn";
        _triggerTestBtn.Size = new Size(398, 36);
        _triggerTestBtn.TabIndex = 2;
        _triggerTestBtn.Text = "Test adaptive triggers";
        _triggerTestBtn.UseVisualStyleBackColor = true;
        _triggerTestBtn.Click += TriggerTestBtn_Click;
        // 
        // _hapticTestBtn
        // 
        _hapticTestBtn.Location = new Point(16, 72);
        _hapticTestBtn.Name = "_hapticTestBtn";
        _hapticTestBtn.Size = new Size(398, 36);
        _hapticTestBtn.TabIndex = 1;
        _hapticTestBtn.Text = "Test haptic vibration";
        _hapticTestBtn.UseVisualStyleBackColor = true;
        _hapticTestBtn.Click += HapticTestBtn_Click;
        // 
        // _quickTestWizardBtn
        // 
        _quickTestWizardBtn.Location = new Point(16, 28);
        _quickTestWizardBtn.Name = "_quickTestWizardBtn";
        _quickTestWizardBtn.Size = new Size(398, 36);
        _quickTestWizardBtn.TabIndex = 0;
        _quickTestWizardBtn.Text = "Open quick test wizard";
        _quickTestWizardBtn.UseVisualStyleBackColor = true;
        _quickTestWizardBtn.Click += QuickTestWizardBtn_Click;
        // 
        // _statusStrip
        // 
        _statusStrip.Items.AddRange(new ToolStripItem[] { _statusLabel, _statusBattery });
        _statusStrip.Location = new Point(0, 614);
        _statusStrip.Name = "_statusStrip";
        _statusStrip.Size = new Size(944, 22);
        _statusStrip.TabIndex = 6;
        // 
        // _statusLabel
        // 
        _statusLabel.Name = "_statusLabel";
        _statusLabel.Size = new Size(136, 17);
        _statusLabel.Text = "No controller connected";
        // 
        // _statusBattery
        // 
        _statusBattery.Name = "_statusBattery";
        _statusBattery.Size = new Size(793, 17);
        _statusBattery.Spring = true;
        _statusBattery.Text = "Battery: -";
        _statusBattery.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // MainForm
        // 
        AutoScaleMode = AutoScaleMode.None;
        ClientSize = new Size(944, 636);
        Controls.Add(_statusStrip);
        Controls.Add(_tabs);
        Controls.Add(_nvsLabel);
        Controls.Add(_batteryLabel);
        Controls.Add(_controllerLabel);
        MaximizeBox = false;
        MaximumSize = new Size(960, 675);
        MinimumSize = new Size(960, 675);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "DualShock Calibration Tools";
        Load += MainForm_Load;
        _tabs.ResumeLayout(false);
        _controllerTab.ResumeLayout(false);
        _actionGroup.ResumeLayout(false);
        _buttonGroup.ResumeLayout(false);
        _stickGroup.ResumeLayout(false);
        _stickGroup.PerformLayout();
        _testsTab.ResumeLayout(false);
        _testsGroup.ResumeLayout(false);
        _statusStrip.ResumeLayout(false);
        _statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
