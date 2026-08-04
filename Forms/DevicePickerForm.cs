using System;
using System.Collections.Generic;
using System.Windows.Forms;
using DualShockTools.Core.Hid;

namespace DualShockTools.Forms;

/// <summary>Lets the user pick one of several supported controllers.</summary>
public sealed partial class DevicePickerForm : Form
{
    private readonly IReadOnlyList<HidDeviceInfo> _devices;

    public HidDeviceInfo Selected { get; private set; }

    public DevicePickerForm()
    {
        InitializeComponent();
    }

    public DevicePickerForm(IReadOnlyList<HidDeviceInfo> devices)
    {
        InitializeComponent();
        _devices = devices;

        foreach (var d in devices)
        {
            string desc = string.IsNullOrEmpty(d.Product)
                ? d.DevicePath
                : $"{d.Product} ({d.VendorId:X4}:{d.ProductId:X4})";
            _list.Items.Add(desc);
        }
    }

    private void OkBtn_Click(object sender, EventArgs e)
    {
        if (_list.SelectedIndex < 0)
        {
            MessageBox.Show(this, "Select a controller.", "Select controller", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        Selected = _devices[_list.SelectedIndex];
        DialogResult = DialogResult.OK;
        Close();
    }

    private void CancelBtn_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
