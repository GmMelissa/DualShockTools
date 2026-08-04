using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace DualShockTools.Core.UI;

/// <summary>An analog stick dial visualizer (port of stick-renderer.js).</summary>
public sealed class StickDial : Control
{
    public const int CircularityDataSize = 48;

    private double[] _circularityData;
    private double _stickX;
    private double _stickY;
    private bool _enableZoomCenter;
    private bool _highlight;

    public StickDial()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Color.White;
        Size = new Size(200, 200);
    }

    [System.ComponentModel.Browsable(false)]
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public double[] CircularityData
    {
        get => _circularityData;
        set { _circularityData = value; Invalidate(); }
    }

    [System.ComponentModel.Browsable(false)]
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public double StickX
    {
        get => _stickX;
        set { _stickX = value; Invalidate(); }
    }

    [System.ComponentModel.Browsable(false)]
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public double StickY
    {
        get => _stickY;
        set { _stickY = value; Invalidate(); }
    }

    [System.ComponentModel.Browsable(false)]
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public bool EnableZoomCenter
    {
        get => _enableZoomCenter;
        set { _enableZoomCenter = value; Invalidate(); }
    }

    [System.ComponentModel.Browsable(false)]
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public bool Highlight
    {
        get => _highlight;
        set { _highlight = value; Invalidate(); }
    }

    public void SetStickPosition(double x, double y)
    {
        _stickX = x;
        _stickY = y;
        Invalidate();
    }

    public void SetCircularityData(double[] data)
    {
        _circularityData = data;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        float centerX = Width / 2f;
        float centerY = Height / 2f;
        float sz = Math.Min(Width, Height) / 2f - 4;

        using var baseBrush = new SolidBrush(Color.White);
        using var blackPen = new Pen(Color.Black, 1f);
        g.FillEllipse(baseBrush, centerX - sz, centerY - sz, sz * 2, sz * 2);
        g.DrawEllipse(blackPen, centerX - sz, centerY - sz, sz * 2, sz * 2);

        if (_circularityData != null && _circularityData.Length > 0)
        {
            int n = CircularityDataSize;
            for (int i = 0; i < n; i++)
            {
                double kd = _circularityData[i];
                double kd1 = _circularityData[(i + 1) % n];
                if (double.IsNaN(kd) || double.IsNaN(kd1)) continue;

                double ka = i * Math.PI * 2 / n;
                double ka1 = (i + 1) * 2 * Math.PI / n;

                var p1 = new PointF((float)(centerX + Math.Cos(ka) * kd * sz), (float)(centerY + Math.Sin(ka) * kd * sz));
                var p2 = new PointF((float)(centerX + Math.Cos(ka1) * kd1 * sz), (float)(centerY + Math.Sin(ka1) * kd1 * sz));

                double cc = (kd + kd1) / 2;
                double hh = CircularityToColor(cc);
                using var wedgeBrush = new SolidBrush(FromHsl(hh, 1.0, 0.5, 0.5));
                using var wedgePath = new GraphicsPath();
                wedgePath.AddPolygon(new[] { new PointF(centerX, centerY), p1, p2 });
                g.FillPath(wedgeBrush, wedgePath);
            }

            int count = 0;
            foreach (double v in _circularityData)
                if (v > 0.3) count++;
            if (count > 10)
            {
                double error = CalculateCircularityError(_circularityData);
                string text = $"{error:F1} %";
                using var font = new Font("Arial", 20f, FontStyle.Bold);
                using var outline = new Pen(Color.FromArgb(70, 70, 70), 3f);
                using var textBrush = new SolidBrush(Color.White);
                var textSize = g.MeasureString(text, font);
                var textPoint = new PointF(centerX - textSize.Width / 2f, centerY + sz * 0.5f - textSize.Height / 2f);
                g.DrawString(text, font, new SolidBrush(Color.FromArgb(70, 70, 70)), textPoint.X + 1, textPoint.Y + 1);
                g.DrawString(text, font, textBrush, textPoint);
            }
        }

        using var crossPen = new Pen(Color.FromArgb(170, 170, 170), 1f);
        g.DrawLine(crossPen, centerX - sz, centerY, centerX + sz, centerY);
        g.DrawLine(crossPen, centerX, centerY - sz, centerX, centerY + sz);

        double displayX = _stickX;
        double displayY = _stickY;
        if (_enableZoomCenter)
        {
            var (zx, zy) = ApplyCenterZoom(_stickX, _stickY);
            displayX = zx;
            displayY = zy;

            using var zoomPen = new Pen(Color.LightGray, 1f);
            g.DrawEllipse(zoomPen, centerX - sz * 0.5f, centerY - sz * 0.5f, sz, sz);
        }

        double stickDistance = Math.Sqrt(displayX * displayX + displayY * displayY);
        const double boundaryRadius = 0.5;

        using (var linePen = new Pen(Color.Black, _enableZoomCenter ? 3f : 1f))
        {
            if (_enableZoomCenter && stickDistance > boundaryRadius)
            {
                double boundaryX = displayX / stickDistance * boundaryRadius;
                double boundaryY = displayY / stickDistance * boundaryRadius;
                g.DrawLine(linePen, centerX, centerY, (float)(centerX + boundaryX * sz), (float)(centerY + boundaryY * sz));

                using var thinPen = new Pen(Color.Black, 1f);
                g.DrawLine(thinPen, (float)(centerX + boundaryX * sz), (float)(centerY + boundaryY * sz),
                    (float)(centerX + displayX * sz), (float)(centerY + displayY * sz));
            }
            else
            {
                g.DrawLine(linePen, centerX, centerY, (float)(centerX + displayX * sz), (float)(centerY + displayY * sz));
            }
        }

        using var stickBrush = new SolidBrush(_highlight ? Color.FromArgb(0x29, 0x89, 0xf7, 0xff) : Color.FromArgb(0x03, 0x0b, 0x84, 0xff));
        float dotRadius = _highlight ? 4f : 3f;
        g.FillEllipse(stickBrush, (float)(centerX + displayX * sz) - dotRadius, (float)(centerY + displayY * sz) - dotRadius, dotRadius * 2, dotRadius * 2);
    }

    /// <summary>Computes the wedge hue for a circularity value (port of cc_to_color).</summary>
    public static double CircularityToColor(double cc)
    {
        double dd = Math.Sqrt(Math.Pow(1.0 - cc, 2));
        if (cc <= 1.0)
            return 220 - 220 * Math.Min(1.0, Math.Max(0, (dd - 0.05)) / 0.1);
        return (245 + (360 - 245) * Math.Min(1.0, Math.Max(0, (dd - 0.05)) / 0.15)) % 360;
    }

    /// <summary>RMS deviation from the ideal radius as a percentage (port of calculateCircularityError).</summary>
    public static double CalculateCircularityError(double[] data)
    {
        if (data == null) return 0;
        double sumSquared = 0;
        int validCount = 0;
        foreach (double val in data)
        {
            if (val > 0.2)
            {
                sumSquared += Math.Pow(val - 1, 2);
                validCount++;
            }
        }
        return validCount > 0 ? Math.Sqrt(sumSquared / validCount) * 100 : 0;
    }

    /// <summary>Applies the center zoom transform (port of apply_center_zoom).</summary>
    public static (double X, double Y) ApplyCenterZoom(double x, double y)
    {
        double distance = Math.Sqrt(x * x + y * y);
        if (distance == 0) return (x, y);

        double angle = Math.Atan2(y, x);
        double newDistance = distance <= 0.05
            ? (distance / 0.05) * 0.5
            : 0.5 + ((distance - 0.05) / 0.95) * 0.5;

        return (Math.Cos(angle) * newDistance, Math.Sin(angle) * newDistance);
    }

    private static Color FromHsl(double h, double s, double l, double alpha)
    {
        double hh = ((h % 360) + 360) % 360 / 360.0;
        double r, g, b;
        if (s <= 0)
        {
            r = g = b = l;
        }
        else
        {
            double q = l < 0.5 ? l * (1 + s) : l + s - l * s;
            double p = 2 * l - q;
            r = HueToRgb(p, q, hh + 1.0 / 3.0);
            g = HueToRgb(p, q, hh);
            b = HueToRgb(p, q, hh - 1.0 / 3.0);
        }
        return Color.FromArgb(
            (int)(alpha * 255),
            (int)Math.Round(r * 255),
            (int)Math.Round(g * 255),
            (int)Math.Round(b * 255));
    }

    private static double HueToRgb(double p, double q, double t)
    {
        if (t < 0) t += 1;
        if (t > 1) t -= 1;
        if (t < 1.0 / 6.0) return p + (q - p) * 6 * t;
        if (t < 1.0 / 2.0) return q;
        if (t < 2.0 / 3.0) return p + (q - p) * (2.0 / 3.0 - t) * 6;
        return p;
    }
}
