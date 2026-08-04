using System;
using System.Drawing;
using System.Windows.Forms;
using DualShockTools.Core;

namespace DualShockTools.Forms;

/// <summary>Modal progress dialog that flashes changes to the controller.</summary>
public sealed partial class FlashProgressForm : Form
{
    private readonly ControllerManager _manager;

    public FlashProgressForm()
    {
        InitializeComponent();
    }

    public FlashProgressForm(ControllerManager manager)
    {
        InitializeComponent();
        _manager = manager;

        Shown += async (s, e) =>
        {
            try
            {
                await _manager.Flash(p => { if (_progress.IsHandleCreated) _progress.Value = p; });
                _label.Text = "Done.";
            }
            catch (Exception ex)
            {
                _label.Text = ex.Message;
            }
            finally
            {
                var closeTimer = new System.Windows.Forms.Timer { Interval = 700 };
                closeTimer.Tick += (s2, e2) =>
                {
                    closeTimer.Stop();
                    closeTimer.Dispose();
                    Close();
                };
                closeTimer.Start();
            }
        };
    }
}
