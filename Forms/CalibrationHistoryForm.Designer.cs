namespace DualShockTools.Forms;

partial class CalibrationHistoryForm
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.ListView _list;
    private System.Windows.Forms.Button _restoreBtn;
    private System.Windows.Forms.Button _deleteBtn;
    private System.Windows.Forms.Button _clearBtn;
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
        this._restoreBtn = new System.Windows.Forms.Button();
        this._deleteBtn = new System.Windows.Forms.Button();
        this._clearBtn = new System.Windows.Forms.Button();
        this._closeBtn = new System.Windows.Forms.Button();
        this.SuspendLayout();
        // 
        // _list
        // 
        this._list.Columns.Add("Date", 130);
        this._list.Columns.Add("Values", 540);
        this._list.FullRowSelect = true;
        this._list.Location = new System.Drawing.Point(16, 16);
        this._list.MultiSelect = false;
        this._list.Name = "_list";
        this._list.Size = new System.Drawing.Size(688, 320);
        this._list.TabIndex = 0;
        this._list.UseCompatibleStateImageBehavior = false;
        this._list.View = System.Windows.Forms.View.Details;
        // 
        // _restoreBtn
        // 
        this._restoreBtn.Location = new System.Drawing.Point(16, 350);
        this._restoreBtn.Size = new System.Drawing.Size(110, 32);
        this._restoreBtn.TabIndex = 1;
        this._restoreBtn.Text = "Restore";
        this._restoreBtn.UseVisualStyleBackColor = true;
        this._restoreBtn.Click += new System.EventHandler(this.RestoreBtn_Click);
        // 
        // _deleteBtn
        // 
        this._deleteBtn.Location = new System.Drawing.Point(136, 350);
        this._deleteBtn.Size = new System.Drawing.Size(110, 32);
        this._deleteBtn.TabIndex = 2;
        this._deleteBtn.Text = "Delete";
        this._deleteBtn.UseVisualStyleBackColor = true;
        this._deleteBtn.Click += new System.EventHandler(this.DeleteBtn_Click);
        // 
        // _clearBtn
        // 
        this._clearBtn.Location = new System.Drawing.Point(256, 350);
        this._clearBtn.Size = new System.Drawing.Size(110, 32);
        this._clearBtn.TabIndex = 3;
        this._clearBtn.Text = "Clear all";
        this._clearBtn.UseVisualStyleBackColor = true;
        this._clearBtn.Click += new System.EventHandler(this.ClearAllBtn_Click);
        // 
        // _closeBtn
        // 
        this._closeBtn.Location = new System.Drawing.Point(610, 350);
        this._closeBtn.Size = new System.Drawing.Size(94, 32);
        this._closeBtn.TabIndex = 4;
        this._closeBtn.Text = "Close";
        this._closeBtn.UseVisualStyleBackColor = true;
        this._closeBtn.Click += new System.EventHandler(this.CloseBtn_Click);
        // 
        // CalibrationHistoryForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
        this.BackColor = System.Drawing.SystemColors.Control;
        this.ClientSize = new System.Drawing.Size(720, 420);
        this.Controls.Add(this._closeBtn);
        this.Controls.Add(this._clearBtn);
        this.Controls.Add(this._deleteBtn);
        this.Controls.Add(this._restoreBtn);
        this.Controls.Add(this._list);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "CalibrationHistoryForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Calibration history";
        this.ResumeLayout(false);
    }
}
