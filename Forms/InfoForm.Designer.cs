namespace DualShockTools.Forms;

partial class InfoForm
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.ListView _list;
    private System.Windows.Forms.ListViewGroup _hwGroup;
    private System.Windows.Forms.ListViewGroup _fwGroup;
    private System.Windows.Forms.Button _closeBtn;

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
        this._list = new System.Windows.Forms.ListView();
        this._hwGroup = new System.Windows.Forms.ListViewGroup("Hardware", System.Windows.Forms.HorizontalAlignment.Left);
        this._fwGroup = new System.Windows.Forms.ListViewGroup("Firmware", System.Windows.Forms.HorizontalAlignment.Left);
        this._closeBtn = new System.Windows.Forms.Button();
        this.SuspendLayout();
        // 
        // _list
        // 
        this._list.Columns.Add("Property", 260);
        this._list.Columns.Add("Value", 400);
        this._list.FullRowSelect = true;
        this._list.Groups.AddRange(new System.Windows.Forms.ListViewGroup[] {
            this._hwGroup,
            this._fwGroup});
        this._list.Location = new System.Drawing.Point(16, 16);
        this._list.MultiSelect = false;
        this._list.Name = "_list";
        this._list.Size = new System.Drawing.Size(688, 460);
        this._list.TabIndex = 0;
        this._list.UseCompatibleStateImageBehavior = false;
        this._list.View = System.Windows.Forms.View.Details;
        this._list.DoubleClick += new System.EventHandler(this.List_DoubleClick);
        this._list.KeyDown += new System.Windows.Forms.KeyEventHandler(this.List_KeyDown);
        // 
        // _closeBtn
        // 
        this._closeBtn.Location = new System.Drawing.Point(610, 484);
        this._closeBtn.Size = new System.Drawing.Size(94, 28);
        this._closeBtn.TabIndex = 1;
        this._closeBtn.Text = "Close";
        this._closeBtn.UseVisualStyleBackColor = true;
        this._closeBtn.Click += new System.EventHandler(this.CloseBtn_Click);
        // 
        // InfoForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
        this.BackColor = System.Drawing.SystemColors.Control;
        this.ClientSize = new System.Drawing.Size(720, 520);
        this.Controls.Add(this._closeBtn);
        this.Controls.Add(this._list);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "InfoForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Controller information";
        this.ResumeLayout(false);
    }
}
