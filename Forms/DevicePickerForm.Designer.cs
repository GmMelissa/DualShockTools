namespace DualShockTools.Forms;

partial class DevicePickerForm
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.Label _label;
    private System.Windows.Forms.ListBox _list;
    private System.Windows.Forms.Button _okBtn;
    private System.Windows.Forms.Button _cancelBtn;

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
        this._label = new System.Windows.Forms.Label();
        this._list = new System.Windows.Forms.ListBox();
        this._okBtn = new System.Windows.Forms.Button();
        this._cancelBtn = new System.Windows.Forms.Button();
        this.SuspendLayout();
        // 
        // _label
        // 
        this._label.AutoSize = true;
        this._label.Location = new System.Drawing.Point(16, 14);
        this._label.Name = "_label";
        this._label.Text = "Multiple supported controllers found. Select one:";
        // 
        // _list
        // 
        this._list.FormattingEnabled = true;
        this._list.Location = new System.Drawing.Point(16, 44);
        this._list.Name = "_list";
        this._list.Size = new System.Drawing.Size(428, 150);
        this._list.TabIndex = 0;
        // 
        // _okBtn
        // 
        this._okBtn.Location = new System.Drawing.Point(268, 208);
        this._okBtn.Size = new System.Drawing.Size(84, 30);
        this._okBtn.TabIndex = 1;
        this._okBtn.Text = "OK";
        this._okBtn.UseVisualStyleBackColor = true;
        this._okBtn.Click += new System.EventHandler(this.OkBtn_Click);
        // 
        // _cancelBtn
        // 
        this._cancelBtn.Location = new System.Drawing.Point(360, 208);
        this._cancelBtn.Size = new System.Drawing.Size(84, 30);
        this._cancelBtn.TabIndex = 2;
        this._cancelBtn.Text = "Cancel";
        this._cancelBtn.UseVisualStyleBackColor = true;
        this._cancelBtn.Click += new System.EventHandler(this.CancelBtn_Click);
        // 
        // DevicePickerForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
        this.ClientSize = new System.Drawing.Size(460, 260);
        this.Controls.Add(this._cancelBtn);
        this.Controls.Add(this._okBtn);
        this.Controls.Add(this._list);
        this.Controls.Add(this._label);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "DevicePickerForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Select controller";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
