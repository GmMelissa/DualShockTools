namespace DualShockTools.Forms;

partial class QuickTestForm
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.Label _instruction;
    private System.Windows.Forms.ListView _testList;
    private System.Windows.Forms.Panel _contentPanel;
    private System.Windows.Forms.Label _batteryWarning;
    private System.Windows.Forms.Label _summary;
    private System.Windows.Forms.Button _backBtn;
    private System.Windows.Forms.Button _skipBtn;
    private System.Windows.Forms.Button _passBtn;
    private System.Windows.Forms.Button _failBtn;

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
        _instruction = new Label();
        _testList = new ListView();
        _contentPanel = new Panel();
        _batteryWarning = new Label();
        _summary = new Label();
        _backBtn = new Button();
        _skipBtn = new Button();
        _passBtn = new Button();
        _failBtn = new Button();
        SuspendLayout();
        // 
        // _instruction
        // 
        _instruction.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
        _instruction.Location = new Point(16, 14);
        _instruction.Name = "_instruction";
        _instruction.Size = new Size(648, 40);
        _instruction.TabIndex = 0;
        _instruction.Text = "Press [square] to begin or [circle] to close.";
        // 
        // _testList
        // 
        _testList.FullRowSelect = true;
        _testList.Location = new Point(16, 60);
        _testList.Name = "_testList";
        _testList.Size = new Size(200, 380);
        _testList.TabIndex = 1;
        _testList.UseCompatibleStateImageBehavior = false;
        _testList.View = View.Details;
        _testList.Columns.Add("Test", 110);
        _testList.Columns.Add("Status", 70);
        // 
        // _contentPanel
        // 
        _contentPanel.AutoScroll = true;
        _contentPanel.Location = new Point(230, 60);
        _contentPanel.Name = "_contentPanel";
        _contentPanel.Size = new Size(434, 380);
        _contentPanel.TabIndex = 2;
        // 
        // _batteryWarning
        // 
        _batteryWarning.ForeColor = Color.DarkOrange;
        _batteryWarning.Location = new Point(16, 446);
        _batteryWarning.Name = "_batteryWarning";
        _batteryWarning.Size = new Size(648, 20);
        _batteryWarning.TabIndex = 3;
        _batteryWarning.Text = "tests";
        _batteryWarning.Visible = false;
        // 
        // _summary
        // 
        _summary.Location = new Point(16, 470);
        _summary.Name = "_summary";
        _summary.Size = new Size(440, 20);
        _summary.TabIndex = 4;
        // 
        // _backBtn
        // 
        _backBtn.Enabled = false;
        _backBtn.Location = new Point(230, 470);
        _backBtn.Name = "_backBtn";
        _backBtn.Size = new Size(80, 32);
        _backBtn.TabIndex = 5;
        _backBtn.Text = "Back";
        _backBtn.UseVisualStyleBackColor = true;
        _backBtn.Click += BackBtn_Click;
        // 
        // _skipBtn
        // 
        _skipBtn.Location = new Point(320, 470);
        _skipBtn.Name = "_skipBtn";
        _skipBtn.Size = new Size(80, 32);
        _skipBtn.TabIndex = 6;
        _skipBtn.Text = "Skip";
        _skipBtn.UseVisualStyleBackColor = true;
        _skipBtn.Click += SkipBtn_Click;
        // 
        // _passBtn
        // 
        _passBtn.BackColor = Color.FromArgb(0, 120, 215);
        _passBtn.ForeColor = Color.White;
        _passBtn.Location = new Point(470, 470);
        _passBtn.Name = "_passBtn";
        _passBtn.Size = new Size(90, 32);
        _passBtn.TabIndex = 7;
        _passBtn.Text = "Pass";
        _passBtn.UseVisualStyleBackColor = false;
        _passBtn.Click += PassBtn_Click;
        // 
        // _failBtn
        // 
        _failBtn.Location = new Point(570, 470);
        _failBtn.Name = "_failBtn";
        _failBtn.Size = new Size(90, 32);
        _failBtn.TabIndex = 8;
        _failBtn.Text = "Fail";
        _failBtn.UseVisualStyleBackColor = true;
        _failBtn.Click += FailBtn_Click;
        // 
        // QuickTestForm
        // 
        AutoScaleMode = AutoScaleMode.None;
        BackColor = SystemColors.Control;
        ClientSize = new Size(680, 520);
        Controls.Add(_failBtn);
        Controls.Add(_passBtn);
        Controls.Add(_skipBtn);
        Controls.Add(_backBtn);
        Controls.Add(_summary);
        Controls.Add(_batteryWarning);
        Controls.Add(_contentPanel);
        Controls.Add(_testList);
        Controls.Add(_instruction);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "QuickTestForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Quick test";
        ResumeLayout(false);
    }
}
