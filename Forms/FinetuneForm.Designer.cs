namespace DualShockTools.Forms;

partial class FinetuneForm
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.RadioButton _centerRadio;
    private System.Windows.Forms.RadioButton _circularityRadio;
    private System.Windows.Forms.Label _stepSizeLabel;
    private System.Windows.Forms.ComboBox _stepSizeCombo;
    private System.Windows.Forms.CheckBox _showRawCheckBox;
    private System.Windows.Forms.GroupBox _leftCard;
    private System.Windows.Forms.GroupBox _rightCard;
    private DualShockTools.Core.UI.StickDial _leftDial;
    private DualShockTools.Core.UI.StickDial _rightDial;
    private System.Windows.Forms.Label _lxLabel;
    private System.Windows.Forms.Label _lyLabel;
    private System.Windows.Forms.Label _rxLabel;
    private System.Windows.Forms.Label _ryLabel;
    private System.Windows.Forms.Button _leftSlackBtn;
    private System.Windows.Forms.Button _leftUndoBtn;
    private System.Windows.Forms.Button _rightSlackBtn;
    private System.Windows.Forms.Button _rightUndoBtn;
    private System.Windows.Forms.TrackBar _leftSlider;
    private System.Windows.Forms.TrackBar _rightSlider;
    private System.Windows.Forms.Button _leftResetSlider;
    private System.Windows.Forms.Button _rightResetSlider;
    private System.Windows.Forms.Label _centerSuccess;
    private System.Windows.Forms.Label _centerWarning;
    private System.Windows.Forms.Label _circularitySuccess;
    private System.Windows.Forms.Label _circularityWarning;
    private System.Windows.Forms.GroupBox _leftValuesGroup;
    private System.Windows.Forms.GroupBox _rightValuesGroup;
    private System.Windows.Forms.Button _historyBtn;
    private System.Windows.Forms.Button _quickCenterBtn;
    private System.Windows.Forms.Button _quickRangeBtn;
    private System.Windows.Forms.Button _cancelBtn;
    private System.Windows.Forms.Button _saveBtn;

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
        this._centerRadio = new System.Windows.Forms.RadioButton();
        this._circularityRadio = new System.Windows.Forms.RadioButton();
        this._stepSizeLabel = new System.Windows.Forms.Label();
        this._stepSizeCombo = new System.Windows.Forms.ComboBox();
        this._showRawCheckBox = new System.Windows.Forms.CheckBox();
        this._leftCard = new System.Windows.Forms.GroupBox();
        this._leftSlider = new System.Windows.Forms.TrackBar();
        this._leftResetSlider = new System.Windows.Forms.Button();
        this._leftDial = new DualShockTools.Core.UI.StickDial();
        this._leftSlackBtn = new System.Windows.Forms.Button();
        this._leftUndoBtn = new System.Windows.Forms.Button();
        this._lxLabel = new System.Windows.Forms.Label();
        this._lyLabel = new System.Windows.Forms.Label();
        this._rightCard = new System.Windows.Forms.GroupBox();
        this._rightSlider = new System.Windows.Forms.TrackBar();
        this._rightResetSlider = new System.Windows.Forms.Button();
        this._rightDial = new DualShockTools.Core.UI.StickDial();
        this._rightSlackBtn = new System.Windows.Forms.Button();
        this._rightUndoBtn = new System.Windows.Forms.Button();
        this._rxLabel = new System.Windows.Forms.Label();
        this._ryLabel = new System.Windows.Forms.Label();
        this._centerSuccess = new System.Windows.Forms.Label();
        this._centerWarning = new System.Windows.Forms.Label();
        this._circularitySuccess = new System.Windows.Forms.Label();
        this._circularityWarning = new System.Windows.Forms.Label();
        this._leftValuesGroup = new System.Windows.Forms.GroupBox();
        this._rightValuesGroup = new System.Windows.Forms.GroupBox();
        this._historyBtn = new System.Windows.Forms.Button();
        this._quickCenterBtn = new System.Windows.Forms.Button();
        this._quickRangeBtn = new System.Windows.Forms.Button();
        this._cancelBtn = new System.Windows.Forms.Button();
        this._saveBtn = new System.Windows.Forms.Button();
        this._leftCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this._leftSlider)).BeginInit();
        this._rightCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this._rightSlider)).BeginInit();
        this.SuspendLayout();
        // 
        // _centerRadio
        // 
        this._centerRadio.AutoSize = true;
        this._centerRadio.Checked = true;
        this._centerRadio.Location = new System.Drawing.Point(16, 18);
        this._centerRadio.Name = "_centerRadio";
        this._centerRadio.Text = "Center (L1)";
        this._centerRadio.CheckedChanged += new System.EventHandler(this.CenterRadio_CheckedChanged);
        // 
        // _circularityRadio
        // 
        this._circularityRadio.AutoSize = true;
        this._circularityRadio.Location = new System.Drawing.Point(130, 18);
        this._circularityRadio.Name = "_circularityRadio";
        this._circularityRadio.Text = "Circularity (R1)";
        this._circularityRadio.CheckedChanged += new System.EventHandler(this.CircularityRadio_CheckedChanged);
        // 
        // _stepSizeLabel
        // 
        this._stepSizeLabel.AutoSize = true;
        this._stepSizeLabel.Location = new System.Drawing.Point(270, 20);
        this._stepSizeLabel.Name = "_stepSizeLabel";
        this._stepSizeLabel.Text = "Step size:";
        // 
        // _stepSizeCombo
        // 
        this._stepSizeCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._stepSizeCombo.FormattingEnabled = true;
        this._stepSizeCombo.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10",
            "11",
            "12",
            "13",
            "14",
            "15"});
        this._stepSizeCombo.Location = new System.Drawing.Point(340, 16);
        this._stepSizeCombo.Name = "_stepSizeCombo";
        this._stepSizeCombo.Size = new System.Drawing.Size(60, 23);
        this._stepSizeCombo.TabIndex = 0;
        this._stepSizeCombo.SelectedIndexChanged += new System.EventHandler(this.StepSizeCombo_SelectedIndexChanged);
        // 
        // _showRawCheckBox
        // 
        this._showRawCheckBox.AutoSize = true;
        this._showRawCheckBox.Location = new System.Drawing.Point(430, 18);
        this._showRawCheckBox.Name = "_showRawCheckBox";
        this._showRawCheckBox.Text = "Show raw numbers";
        this._showRawCheckBox.CheckedChanged += new System.EventHandler(this.ShowRawCheckBox_CheckedChanged);
        // 
        // _leftCard
        // 
        this._leftCard.Controls.Add(this._lyLabel);
        this._leftCard.Controls.Add(this._lxLabel);
        this._leftCard.Controls.Add(this._leftUndoBtn);
        this._leftCard.Controls.Add(this._leftSlackBtn);
        this._leftCard.Controls.Add(this._leftDial);
        this._leftCard.Controls.Add(this._leftResetSlider);
        this._leftCard.Controls.Add(this._leftSlider);
        this._leftCard.Location = new System.Drawing.Point(16, 56);
        this._leftCard.Name = "_leftCard";
        this._leftCard.Size = new System.Drawing.Size(460, 286);
        this._leftCard.TabIndex = 1;
        this._leftCard.TabStop = false;
        this._leftCard.Text = "Left stick";
        this._leftCard.Click += new System.EventHandler(this.LeftCard_Click);
        // 
        // _leftSlider
        // 
        this._leftSlider.LargeChange = 5;
        this._leftSlider.Location = new System.Drawing.Point(12, 228);
        this._leftSlider.Maximum = 100;
        this._leftSlider.Name = "_leftSlider";
        this._leftSlider.Size = new System.Drawing.Size(330, 45);
        this._leftSlider.SmallChange = 1;
        this._leftSlider.TabIndex = 0;
        this._leftSlider.TickFrequency = 10;
        this._leftSlider.Visible = false;
        this._leftSlider.MouseUp += new System.Windows.Forms.MouseEventHandler(this.LeftSlider_MouseUp);
        this._leftSlider.ValueChanged += new System.EventHandler(this.LeftSlider_ValueChanged);
        // 
        // _leftResetSlider
        // 
        this._leftResetSlider.Location = new System.Drawing.Point(352, 222);
        this._leftResetSlider.Size = new System.Drawing.Size(80, 26);
        this._leftResetSlider.TabIndex = 1;
        this._leftResetSlider.Text = "Reset";
        this._leftResetSlider.UseVisualStyleBackColor = true;
        this._leftResetSlider.Click += new System.EventHandler(this.LeftResetSlider_Click);
        // 
        // _leftDial
        // 
        this._leftDial.BackColor = System.Drawing.Color.White;
        this._leftDial.EnableZoomCenter = false;
        this._leftDial.Location = new System.Drawing.Point(12, 22);
        this._leftDial.Name = "_leftDial";
        this._leftDial.Size = new System.Drawing.Size(190, 190);
        this._leftDial.TabIndex = 2;
        // 
        // _leftSlackBtn
        // 
        this._leftSlackBtn.Location = new System.Drawing.Point(218, 84);
        this._leftSlackBtn.Size = new System.Drawing.Size(120, 30);
        this._leftSlackBtn.TabIndex = 3;
        this._leftSlackBtn.Text = "Error slack";
        this._leftSlackBtn.UseVisualStyleBackColor = true;
        this._leftSlackBtn.Click += new System.EventHandler(this.LeftSlackBtn_Click);
        // 
        // _leftUndoBtn
        // 
        this._leftUndoBtn.Location = new System.Drawing.Point(218, 84);
        this._leftUndoBtn.Size = new System.Drawing.Size(120, 30);
        this._leftUndoBtn.TabIndex = 4;
        this._leftUndoBtn.Text = "Undo slack";
        this._leftUndoBtn.UseVisualStyleBackColor = true;
        this._leftUndoBtn.Visible = false;
        this._leftUndoBtn.Click += new System.EventHandler(this.LeftUndoBtn_Click);
        // 
        // _lxLabel
        // 
        this._lxLabel.AutoSize = true;
        this._lxLabel.Font = new System.Drawing.Font("Consolas", 11f);
        this._lxLabel.Location = new System.Drawing.Point(218, 30);
        this._lxLabel.Name = "_lxLabel";
        this._lxLabel.Text = "X: +0.000";
        // 
        // _lyLabel
        // 
        this._lyLabel.AutoSize = true;
        this._lyLabel.Font = new System.Drawing.Font("Consolas", 11f);
        this._lyLabel.Location = new System.Drawing.Point(218, 54);
        this._lyLabel.Name = "_lyLabel";
        this._lyLabel.Text = "Y: +0.000";
        // 
        // _rightCard
        // 
        this._rightCard.Controls.Add(this._ryLabel);
        this._rightCard.Controls.Add(this._rxLabel);
        this._rightCard.Controls.Add(this._rightUndoBtn);
        this._rightCard.Controls.Add(this._rightSlackBtn);
        this._rightCard.Controls.Add(this._rightDial);
        this._rightCard.Controls.Add(this._rightResetSlider);
        this._rightCard.Controls.Add(this._rightSlider);
        this._rightCard.Location = new System.Drawing.Point(492, 56);
        this._rightCard.Name = "_rightCard";
        this._rightCard.Size = new System.Drawing.Size(460, 286);
        this._rightCard.TabIndex = 2;
        this._rightCard.TabStop = false;
        this._rightCard.Text = "Right stick";
        this._rightCard.Click += new System.EventHandler(this.RightCard_Click);
        // 
        // _rightSlider
        // 
        this._rightSlider.LargeChange = 5;
        this._rightSlider.Location = new System.Drawing.Point(12, 228);
        this._rightSlider.Maximum = 100;
        this._rightSlider.Name = "_rightSlider";
        this._rightSlider.Size = new System.Drawing.Size(330, 45);
        this._rightSlider.SmallChange = 1;
        this._rightSlider.TabIndex = 0;
        this._rightSlider.TickFrequency = 10;
        this._rightSlider.Visible = false;
        this._rightSlider.MouseUp += new System.Windows.Forms.MouseEventHandler(this.RightSlider_MouseUp);
        this._rightSlider.ValueChanged += new System.EventHandler(this.RightSlider_ValueChanged);
        // 
        // _rightResetSlider
        // 
        this._rightResetSlider.Location = new System.Drawing.Point(352, 222);
        this._rightResetSlider.Size = new System.Drawing.Size(80, 26);
        this._rightResetSlider.TabIndex = 1;
        this._rightResetSlider.Text = "Reset";
        this._rightResetSlider.UseVisualStyleBackColor = true;
        this._rightResetSlider.Click += new System.EventHandler(this.RightResetSlider_Click);
        // 
        // _rightDial
        // 
        this._rightDial.BackColor = System.Drawing.Color.White;
        this._rightDial.EnableZoomCenter = false;
        this._rightDial.Location = new System.Drawing.Point(12, 22);
        this._rightDial.Name = "_rightDial";
        this._rightDial.Size = new System.Drawing.Size(190, 190);
        this._rightDial.TabIndex = 2;
        // 
        // _rightSlackBtn
        // 
        this._rightSlackBtn.Location = new System.Drawing.Point(218, 84);
        this._rightSlackBtn.Size = new System.Drawing.Size(120, 30);
        this._rightSlackBtn.TabIndex = 3;
        this._rightSlackBtn.Text = "Error slack";
        this._rightSlackBtn.UseVisualStyleBackColor = true;
        this._rightSlackBtn.Click += new System.EventHandler(this.RightSlackBtn_Click);
        // 
        // _rightUndoBtn
        // 
        this._rightUndoBtn.Location = new System.Drawing.Point(218, 84);
        this._rightUndoBtn.Size = new System.Drawing.Size(120, 30);
        this._rightUndoBtn.TabIndex = 4;
        this._rightUndoBtn.Text = "Undo slack";
        this._rightUndoBtn.UseVisualStyleBackColor = true;
        this._rightUndoBtn.Visible = false;
        this._rightUndoBtn.Click += new System.EventHandler(this.RightUndoBtn_Click);
        // 
        // _rxLabel
        // 
        this._rxLabel.AutoSize = true;
        this._rxLabel.Font = new System.Drawing.Font("Consolas", 11f);
        this._rxLabel.Location = new System.Drawing.Point(218, 30);
        this._rxLabel.Name = "_rxLabel";
        this._rxLabel.Text = "X: +0.000";
        // 
        // _ryLabel
        // 
        this._ryLabel.AutoSize = true;
        this._ryLabel.Font = new System.Drawing.Font("Consolas", 11f);
        this._ryLabel.Location = new System.Drawing.Point(218, 54);
        this._ryLabel.Name = "_ryLabel";
        this._ryLabel.Text = "Y: +0.000";
        // 
        // _centerSuccess
        // 
        this._centerSuccess.AutoSize = true;
        this._centerSuccess.ForeColor = System.Drawing.Color.ForestGreen;
        this._centerSuccess.Location = new System.Drawing.Point(16, 352);
        this._centerSuccess.Name = "_centerSuccess";
        this._centerSuccess.Text = "Stick is centered. Use the D-pad or face buttons to fine-tune.";
        // 
        // _centerWarning
        // 
        this._centerWarning.AutoSize = true;
        this._centerWarning.ForeColor = System.Drawing.Color.Firebrick;
        this._centerWarning.Location = new System.Drawing.Point(16, 352);
        this._centerWarning.Name = "_centerWarning";
        this._centerWarning.Text = "Move the stick away from the edges before adjusting.";
        // 
        // _circularitySuccess
        // 
        this._circularitySuccess.AutoSize = true;
        this._circularitySuccess.ForeColor = System.Drawing.Color.ForestGreen;
        this._circularitySuccess.Location = new System.Drawing.Point(16, 352);
        this._circularitySuccess.Name = "_circularitySuccess";
        this._circularitySuccess.Text = "Stick is in an extreme position. Use the D-pad or face buttons to fine-tune.";
        // 
        // _circularityWarning
        // 
        this._circularityWarning.AutoSize = true;
        this._circularityWarning.ForeColor = System.Drawing.Color.Firebrick;
        this._circularityWarning.Location = new System.Drawing.Point(16, 352);
        this._circularityWarning.Name = "_circularityWarning";
        this._circularityWarning.Text = "Move the stick to an extreme position (close to an edge, not diagonal) before adjusting.";
        // 
        // _leftValuesGroup
        // 
        this._leftValuesGroup.Location = new System.Drawing.Point(16, 384);
        this._leftValuesGroup.Name = "_leftValuesGroup";
        this._leftValuesGroup.Size = new System.Drawing.Size(460, 148);
        this._leftValuesGroup.TabIndex = 3;
        this._leftValuesGroup.TabStop = false;
        this._leftValuesGroup.Text = "Left stick values";
        // 
        // _rightValuesGroup
        // 
        this._rightValuesGroup.Location = new System.Drawing.Point(492, 384);
        this._rightValuesGroup.Name = "_rightValuesGroup";
        this._rightValuesGroup.Size = new System.Drawing.Size(460, 148);
        this._rightValuesGroup.TabIndex = 4;
        this._rightValuesGroup.TabStop = false;
        this._rightValuesGroup.Text = "Right stick values";
        // 
        // _historyBtn
        // 
        this._historyBtn.Location = new System.Drawing.Point(16, 548);
        this._historyBtn.Size = new System.Drawing.Size(130, 32);
        this._historyBtn.TabIndex = 5;
        this._historyBtn.Text = "Save to history";
        this._historyBtn.UseVisualStyleBackColor = true;
        this._historyBtn.Click += new System.EventHandler(this.HistoryBtn_Click);
        // 
        // _quickCenterBtn
        // 
        this._quickCenterBtn.Location = new System.Drawing.Point(160, 548);
        this._quickCenterBtn.Size = new System.Drawing.Size(140, 32);
        this._quickCenterBtn.TabIndex = 6;
        this._quickCenterBtn.Text = "Quick cal. center";
        this._quickCenterBtn.UseVisualStyleBackColor = true;
        this._quickCenterBtn.Click += new System.EventHandler(this.QuickCenterBtn_Click);
        // 
        // _quickRangeBtn
        // 
        this._quickRangeBtn.Location = new System.Drawing.Point(310, 548);
        this._quickRangeBtn.Size = new System.Drawing.Size(140, 32);
        this._quickRangeBtn.TabIndex = 7;
        this._quickRangeBtn.Text = "Quick cal. range";
        this._quickRangeBtn.UseVisualStyleBackColor = true;
        this._quickRangeBtn.Click += new System.EventHandler(this.QuickRangeBtn_Click);
        // 
        // _cancelBtn
        // 
        this._cancelBtn.Location = new System.Drawing.Point(720, 548);
        this._cancelBtn.Size = new System.Drawing.Size(100, 32);
        this._cancelBtn.TabIndex = 8;
        this._cancelBtn.Text = "Cancel";
        this._cancelBtn.UseVisualStyleBackColor = true;
        this._cancelBtn.Click += new System.EventHandler(this.CancelBtn_Click);
        // 
        // _saveBtn
        // 
        this._saveBtn.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
        this._saveBtn.ForeColor = System.Drawing.Color.White;
        this._saveBtn.Location = new System.Drawing.Point(830, 548);
        this._saveBtn.Size = new System.Drawing.Size(110, 32);
        this._saveBtn.TabIndex = 9;
        this._saveBtn.Text = "Save";
        this._saveBtn.UseVisualStyleBackColor = false;
        this._saveBtn.Click += new System.EventHandler(this.SaveBtn_Click);
        // 
        // FinetuneForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
        this.BackColor = System.Drawing.SystemColors.Control;
        this.ClientSize = new System.Drawing.Size(960, 600);
        this.Controls.Add(this._saveBtn);
        this.Controls.Add(this._cancelBtn);
        this.Controls.Add(this._quickRangeBtn);
        this.Controls.Add(this._quickCenterBtn);
        this.Controls.Add(this._historyBtn);
        this.Controls.Add(this._rightValuesGroup);
        this.Controls.Add(this._leftValuesGroup);
        this.Controls.Add(this._circularityWarning);
        this.Controls.Add(this._circularitySuccess);
        this.Controls.Add(this._centerWarning);
        this.Controls.Add(this._centerSuccess);
        this.Controls.Add(this._rightCard);
        this.Controls.Add(this._leftCard);
        this.Controls.Add(this._showRawCheckBox);
        this.Controls.Add(this._stepSizeCombo);
        this.Controls.Add(this._stepSizeLabel);
        this.Controls.Add(this._circularityRadio);
        this.Controls.Add(this._centerRadio);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "FinetuneForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Finetune";
        this._leftCard.ResumeLayout(false);
        this._leftCard.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this._leftSlider)).EndInit();
        this._rightCard.ResumeLayout(false);
        this._rightCard.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this._rightSlider)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
