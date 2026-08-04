namespace DualShockTools.Forms;

partial class FlashProgressForm
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.Label _label;
    private System.Windows.Forms.ProgressBar _progress;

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
        this._progress = new System.Windows.Forms.ProgressBar();
        this.SuspendLayout();
        // 
        // _label
        // 
        this._label.Location = new System.Drawing.Point(16, 16);
        this._label.Name = "_label";
        this._label.Size = new System.Drawing.Size(388, 30);
        this._label.TabIndex = 0;
        this._label.Text = "Writing changes to the controller... do not disconnect the controller.";
        // 
        // _progress
        // 
        this._progress.Location = new System.Drawing.Point(16, 56);
        this._progress.Maximum = 100;
        this._progress.Name = "_progress";
        this._progress.Size = new System.Drawing.Size(388, 24);
        this._progress.TabIndex = 1;
        // 
        // FlashProgressForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
        this.ClientSize = new System.Drawing.Size(420, 120);
        this.ControlBox = false;
        this.Controls.Add(this._progress);
        this.Controls.Add(this._label);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "FlashProgressForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Writing changes";
        this.ResumeLayout(false);
    }
}
