using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using DualShockTools.Core;

namespace DualShockTools.Forms;

/// <summary>Lists saved finetune values for the current controller, with restore/delete.</summary>
public sealed partial class CalibrationHistoryForm : Form
{
    private static readonly string[] Suffixes = { "LL", "LT", "RL", "RT", "LR", "LB", "RR", "RB", "LX", "LY", "RX", "RY" };

    private readonly ControllerManager _manager;
    private string _serial;

    public CalibrationHistoryForm()
    {
        InitializeComponent();
    }

    public CalibrationHistoryForm(ControllerManager manager)
    {
        InitializeComponent();
        _manager = manager;

        Shown += async (s, e) =>
        {
            try
            {
                _serial = await _manager.CurrentController.GetSerialNumber();
                RefreshList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Calibration history", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        };
    }

    private void RefreshList()
    {
        _list.Items.Clear();
        foreach (var entry in FinetuneHistory.GetAll(_serial))
        {
            var lv = new ListViewItem(DateTimeOffset.FromUnixTimeMilliseconds(entry.Timestamp).ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss"));
            lv.SubItems.Add(string.Join(" ", entry.Data));
            lv.Tag = entry.Id;
            _list.Items.Add(lv);
        }
    }

    private async void RestoreBtn_Click(object sender, EventArgs e) => await Restore();

    private void DeleteBtn_Click(object sender, EventArgs e) => Delete();

    private void ClearAllBtn_Click(object sender, EventArgs e) => ClearAll();

    private void CloseBtn_Click(object sender, EventArgs e) => Close();

    private async Task Restore()
    {
        if (_list.SelectedItems.Count == 0)
        {
            MessageBox.Show(this, "Select an entry to restore.", "Calibration history", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        string id = (string)_list.SelectedItems[0].Tag;
        var data = FinetuneHistory.GetDataById(id, _serial);
        if (data == null) return;

        try
        {
            await _manager.WriteFinetuneData(data);
            _manager.SetHasChangesToWrite(true);
            MessageBox.Show(this, "Values restored. Write the changes to the controller to apply them.", "Calibration history", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Calibration history", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void Delete()
    {
        if (_list.SelectedItems.Count == 0) return;
        string id = (string)_list.SelectedItems[0].Tag;
        FinetuneHistory.Delete(id, _serial);
        RefreshList();
    }

    private void ClearAll()
    {
        FinetuneHistory.ClearAll(_serial);
        RefreshList();
    }
}
