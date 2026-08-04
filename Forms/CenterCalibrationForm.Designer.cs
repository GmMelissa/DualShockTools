namespace DualShockTools.Forms;

partial class CenterCalibrationForm
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.Label _title;
    private System.Windows.Forms.ListBox _steps;
    private System.Windows.Forms.Panel _panel;
    private System.Windows.Forms.Label _instruction;
    private System.Windows.Forms.Label _progressLabel;
    private System.Windows.Forms.ProgressBar _progress;
    private System.Windows.Forms.Button _quickBtn;
    private System.Windows.Forms.Button _nextBtn;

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
        this._title = new System.Windows.Forms.Label();
        this._steps = new System.Windows.Forms.ListBox();
        this._panel = new System.Windows.Forms.Panel();
        this._instruction = new System.Windows.Forms.Label();
        this._progressLabel = new System.Windows.Forms.Label();
        this._progress = new System.Windows.Forms.ProgressBar();
        this._quickBtn = new System.Windows.Forms.Button();
        this._nextBtn = new System.Windows.Forms.Button();
        this._panel.SuspendLayout();
        this.SuspendLayout();
        // 
        // _title
        // 
        this._title.AutoSize = true;
        this._title.Font = new System.Drawing.Font(System.Drawing.FontFamily.GenericSansSerif, 12f, System.Drawing.FontStyle.Bold);
        this._title.Location = new System.Drawing.Point(16, 14);
        this._title.Name = "_title";
        this._title.Text = "Stick center calibration";
        // 
        // _steps
        // 
        this._steps.Enabled = false;
        this._steps.FormattingEnabled = true;
        this._steps.IntegralHeight = false;
        this._steps.Items.AddRange(new object[] {
            "Welcome",
            "Step 1",
            "Step 2",
            "Step 3",
            "Step 4",
            "Completed"});
        this._steps.Location = new System.Drawing.Point(16, 52);
        this._steps.Name = "_steps";
        this._steps.Size = new System.Drawing.Size(170, 250);
        this._steps.TabIndex = 0;
        // 
        // _panel
        // 
        this._panel.Controls.Add(this._instruction);
        this._panel.Location = new System.Drawing.Point(200, 52);
        this._panel.Name = "_panel";
        this._panel.Size = new System.Drawing.Size(400, 190);
        this._panel.TabIndex = 1;
        // 
        // _instruction
        // 
        this._instruction.AutoSize = false;
        this._instruction.Font = new System.Drawing.Font(System.Drawing.FontFamily.GenericSansSerif, 9.5f);
        this._instruction.Location = new System.Drawing.Point(4, 4);
        this._instruction.Name = "_instruction";
        this._instruction.Size = new System.Drawing.Size(390, 180);
        this._instruction.TextAlign = System.Drawing.ContentAlignment.TopLeft;
        // 
        // _progressLabel
        // 
        this._progressLabel.AutoSize = true;
        this._progressLabel.Location = new System.Drawing.Point(200, 52);
        this._progressLabel.Name = "_progressLabel";
        this._progressLabel.Text = "Recentering the controller sticks.";
        this._progressLabel.Visible = false;
        // 
        // _progress
        // 
        this._progress.Location = new System.Drawing.Point(200, 76);
        this._progress.Maximum = 100;
        this._progress.Name = "_progress";
        this._progress.Size = new System.Drawing.Size(400, 22);
        this._progress.TabIndex = 2;
        this._progress.Visible = false;
        // 
        // _quickBtn
        // 
        this._quickBtn.Location = new System.Drawing.Point(200, 250);
        this._quickBtn.Size = new System.Drawing.Size(150, 32);
        this._quickBtn.TabIndex = 3;
        this._quickBtn.Text = "Quick calibrate";
        this._quickBtn.UseVisualStyleBackColor = true;
        this._quickBtn.Click += new System.EventHandler(this.QuickBtn_Click);
        // 
        // _nextBtn
        // 
        this._nextBtn.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
        this._nextBtn.ForeColor = System.Drawing.Color.White;
        this._nextBtn.Location = new System.Drawing.Point(470, 250);
        this._nextBtn.Size = new System.Drawing.Size(130, 32);
        this._nextBtn.TabIndex = 4;
        this._nextBtn.Text = "Start";
        this._nextBtn.UseVisualStyleBackColor = false;
        this._nextBtn.Click += new System.EventHandler(this.NextBtn_Click);
        // 
        // CenterCalibrationForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
        this.BackColor = System.Drawing.SystemColors.Control;
        this.ClientSize = new System.Drawing.Size(620, 360);
        this.Controls.Add(this._nextBtn);
        this.Controls.Add(this._quickBtn);
        this.Controls.Add(this._progress);
        this.Controls.Add(this._progressLabel);
        this.Controls.Add(this._panel);
        this.Controls.Add(this._steps);
        this.Controls.Add(this._title);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "CenterCalibrationForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Stick center calibration";
        this._panel.ResumeLayout(false);
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
