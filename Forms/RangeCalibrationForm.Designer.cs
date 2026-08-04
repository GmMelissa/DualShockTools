namespace DualShockTools.Forms;

partial class RangeCalibrationForm
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.Label _title;
    private System.Windows.Forms.RadioButton _normalModeRadio;
    private System.Windows.Forms.RadioButton _expertModeRadio;
    private System.Windows.Forms.Label _instructions;
    private System.Windows.Forms.Label _leftCap;
    private System.Windows.Forms.Label _rightCap;
    private DualShockTools.Core.UI.StickDial _leftDial;
    private DualShockTools.Core.UI.StickDial _rightDial;
    private System.Windows.Forms.Label _lxLabel;
    private System.Windows.Forms.Label _lyLabel;
    private System.Windows.Forms.Label _rxLabel;
    private System.Windows.Forms.Label _ryLabel;
    private System.Windows.Forms.ProgressBar _progress;
    private System.Windows.Forms.Label _progressText;
    private System.Windows.Forms.Button _startBtn;
    private System.Windows.Forms.Button _doneBtn;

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
        this._normalModeRadio = new System.Windows.Forms.RadioButton();
        this._expertModeRadio = new System.Windows.Forms.RadioButton();
        this._instructions = new System.Windows.Forms.Label();
        this._leftCap = new System.Windows.Forms.Label();
        this._rightCap = new System.Windows.Forms.Label();
        this._leftDial = new DualShockTools.Core.UI.StickDial();
        this._rightDial = new DualShockTools.Core.UI.StickDial();
        this._lxLabel = new System.Windows.Forms.Label();
        this._lyLabel = new System.Windows.Forms.Label();
        this._rxLabel = new System.Windows.Forms.Label();
        this._ryLabel = new System.Windows.Forms.Label();
        this._progress = new System.Windows.Forms.ProgressBar();
        this._progressText = new System.Windows.Forms.Label();
        this._startBtn = new System.Windows.Forms.Button();
        this._doneBtn = new System.Windows.Forms.Button();
        this.SuspendLayout();
        // 
        // _title
        // 
        this._title.AutoSize = true;
        this._title.Font = new System.Drawing.Font(System.Drawing.FontFamily.GenericSansSerif, 12f, System.Drawing.FontStyle.Bold);
        this._title.Location = new System.Drawing.Point(16, 14);
        this._title.Name = "_title";
        this._title.Text = "Stick range calibration";
        // 
        // _normalModeRadio
        // 
        this._normalModeRadio.AutoSize = true;
        this._normalModeRadio.Location = new System.Drawing.Point(405, 16);
        this._normalModeRadio.Name = "_normalModeRadio";
        this._normalModeRadio.Text = "Normal mode";
        this._normalModeRadio.CheckedChanged += new System.EventHandler(this.NormalModeRadio_CheckedChanged);
        // 
        // _expertModeRadio
        // 
        this._expertModeRadio.AutoSize = true;
        this._expertModeRadio.Location = new System.Drawing.Point(505, 16);
        this._expertModeRadio.Name = "_expertModeRadio";
        this._expertModeRadio.Text = "Expert mode";
        this._expertModeRadio.CheckedChanged += new System.EventHandler(this.ExpertModeRadio_CheckedChanged);
        // 
        // _instructions
        // 
        this._instructions.AutoSize = false;
        this._instructions.Location = new System.Drawing.Point(16, 48);
        this._instructions.Name = "_instructions";
        this._instructions.Size = new System.Drawing.Size(610, 60);
        this._instructions.Text = "Move the sticks in circles to map their full range. The progress fills up as each stick completes a full circle.\r\n\r\nWhen the progress is full, close this window to write the calibration to the controller.";
        // 
        // _leftCap
        // 
        this._leftCap.AutoSize = true;
        this._leftCap.Font = new System.Drawing.Font(System.Drawing.FontFamily.GenericSansSerif, 9f, System.Drawing.FontStyle.Bold);
        this._leftCap.Location = new System.Drawing.Point(60, 120);
        this._leftCap.Name = "_leftCap";
        this._leftCap.Text = "Left stick";
        // 
        // _rightCap
        // 
        this._rightCap.AutoSize = true;
        this._rightCap.Font = new System.Drawing.Font(System.Drawing.FontFamily.GenericSansSerif, 9f, System.Drawing.FontStyle.Bold);
        this._rightCap.Location = new System.Drawing.Point(330, 120);
        this._rightCap.Name = "_rightCap";
        this._rightCap.Text = "Right stick";
        // 
        // _leftDial
        // 
        this._leftDial.BackColor = System.Drawing.Color.White;
        this._leftDial.EnableZoomCenter = false;
        this._leftDial.Location = new System.Drawing.Point(20, 142);
        this._leftDial.Name = "_leftDial";
        this._leftDial.Size = new System.Drawing.Size(150, 150);
        this._leftDial.TabIndex = 0;
        // 
        // _rightDial
        // 
        this._rightDial.BackColor = System.Drawing.Color.White;
        this._rightDial.EnableZoomCenter = false;
        this._rightDial.Location = new System.Drawing.Point(300, 142);
        this._rightDial.Name = "_rightDial";
        this._rightDial.Size = new System.Drawing.Size(150, 150);
        this._rightDial.TabIndex = 1;
        // 
        // _lxLabel
        // 
        this._lxLabel.AutoSize = true;
        this._lxLabel.Font = new System.Drawing.Font("Consolas", 10f);
        this._lxLabel.Location = new System.Drawing.Point(30, 302);
        this._lxLabel.Name = "_lxLabel";
        this._lxLabel.Text = "LX: +0.00";
        // 
        // _lyLabel
        // 
        this._lyLabel.AutoSize = true;
        this._lyLabel.Font = new System.Drawing.Font("Consolas", 10f);
        this._lyLabel.Location = new System.Drawing.Point(30, 322);
        this._lyLabel.Name = "_lyLabel";
        this._lyLabel.Text = "LY: +0.00";
        // 
        // _rxLabel
        // 
        this._rxLabel.AutoSize = true;
        this._rxLabel.Font = new System.Drawing.Font("Consolas", 10f);
        this._rxLabel.Location = new System.Drawing.Point(310, 302);
        this._rxLabel.Name = "_rxLabel";
        this._rxLabel.Text = "RX: +0.00";
        // 
        // _ryLabel
        // 
        this._ryLabel.AutoSize = true;
        this._ryLabel.Font = new System.Drawing.Font("Consolas", 10f);
        this._ryLabel.Location = new System.Drawing.Point(310, 322);
        this._ryLabel.Name = "_ryLabel";
        this._ryLabel.Text = "RY: +0.00";
        // 
        // _progress
        // 
        this._progress.Location = new System.Drawing.Point(20, 356);
        this._progress.Maximum = 100;
        this._progress.Name = "_progress";
        this._progress.Size = new System.Drawing.Size(460, 20);
        this._progress.TabIndex = 2;
        // 
        // _progressText
        // 
        this._progressText.AutoSize = true;
        this._progressText.Location = new System.Drawing.Point(490, 356);
        this._progressText.Name = "_progressText";
        this._progressText.Text = "0% (L:0/4, R:0/4)";
        // 
        // _startBtn
        // 
        this._startBtn.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
        this._startBtn.ForeColor = System.Drawing.Color.White;
        this._startBtn.Location = new System.Drawing.Point(430, 415);
        this._startBtn.Size = new System.Drawing.Size(90, 32);
        this._startBtn.TabIndex = 3;
        this._startBtn.Text = "Start";
        this._startBtn.UseVisualStyleBackColor = false;
        this._startBtn.Click += new System.EventHandler(this.StartBtn_Click);
        // 
        // _doneBtn
        // 
        this._doneBtn.Enabled = false;
        this._doneBtn.Location = new System.Drawing.Point(530, 415);
        this._doneBtn.Size = new System.Drawing.Size(90, 32);
        this._doneBtn.TabIndex = 4;
        this._doneBtn.Text = "Done (15)";
        this._doneBtn.UseVisualStyleBackColor = true;
        this._doneBtn.Click += new System.EventHandler(this.DoneBtn_Click);
        // 
        // RangeCalibrationForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
        this.BackColor = System.Drawing.SystemColors.Control;
        this.ClientSize = new System.Drawing.Size(640, 470);
        this.Controls.Add(this._doneBtn);
        this.Controls.Add(this._startBtn);
        this.Controls.Add(this._progressText);
        this.Controls.Add(this._progress);
        this.Controls.Add(this._ryLabel);
        this.Controls.Add(this._rxLabel);
        this.Controls.Add(this._lyLabel);
        this.Controls.Add(this._lxLabel);
        this.Controls.Add(this._rightDial);
        this.Controls.Add(this._leftDial);
        this.Controls.Add(this._rightCap);
        this.Controls.Add(this._leftCap);
        this.Controls.Add(this._instructions);
        this.Controls.Add(this._expertModeRadio);
        this.Controls.Add(this._normalModeRadio);
        this.Controls.Add(this._title);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "RangeCalibrationForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Stick range calibration";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
