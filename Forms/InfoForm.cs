using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using DualShockTools.Core;
using DualShockTools.Core.Controller;

namespace DualShockTools.Forms;

/// <summary>Shows controller hardware/firmware information with copyable values.</summary>
public sealed partial class InfoForm : Form
{
    private readonly ControllerManager _manager;

    public InfoForm()
    {
        InitializeComponent();
    }

    public InfoForm(ControllerManager manager)
    {
        InitializeComponent();
        _manager = manager;

        Shown += async (s, e) =>
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                var items = await LoadInfoAsync();
                foreach (var item in items)
                {
                    var lv = new ListViewItem(item.Key) { Group = item.Category == "hw" ? _hwGroup : _fwGroup };
                    lv.SubItems.Add(item.Value);
                    if (item.IsDanger)
                        lv.ForeColor = Color.Firebrick;
                    _list.Items.Add(lv);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Controller info error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        };
    }

    private async Task<List<InfoItem>> LoadInfoAsync()
    {
        return await _manager.CurrentController.GetInfo();
    }

    private void List_DoubleClick(object sender, EventArgs e)
    {
        if (_list.SelectedItems.Count == 0) return;
        Clipboard.SetText(_list.SelectedItems[0].SubItems[1].Text);
    }

    private void List_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Control && e.KeyCode == Keys.C && _list.SelectedItems.Count > 0)
        {
            Clipboard.SetText(_list.SelectedItems[0].SubItems[1].Text);
            e.SuppressKeyPress = true;
        }
    }

    private void CloseBtn_Click(object sender, EventArgs e) => Close();
}
