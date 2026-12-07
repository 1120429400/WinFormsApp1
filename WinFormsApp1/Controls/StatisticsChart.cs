using System.Drawing.Drawing2D;
using System.ComponentModel;

namespace WinFormsApp1.Controls;

internal enum StatisticsChartType
{
    Bar,
    Pie
}

internal sealed class StatisticsChart : Control
{
    private readonly List<string> labels = [];
    private readonly List<double> values = [];
    private readonly List<double> rawValues = [];

    public StatisticsChart(StatisticsChartType chartType)
    {
        ChartType = chartType;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        BackColor = Color.White;
        ForeColor = Color.FromArgb(45, 55, 72);
        MinimumSize = new Size(280, 220);
    }

    public StatisticsChartType ChartType { get; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Title { get; set; } = string.Empty;

    public void SetData(IEnumerable<string> chartLabels, IEnumerable<double> chartValues)
    {
        SetData(chartLabels, chartValues, chartValues);
    }

    public void SetData(IEnumerable<string> chartLabels, IEnumerable<double> chartValues, IEnumerable<double> originalValues)
    {
        labels.Clear();
        values.Clear();
        rawValues.Clear();
        labels.AddRange(chartLabels);
        values.AddRange(chartValues);
        rawValues.AddRange(originalValues);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.Clear(BackColor);

        Rectangle content = new(18, 14, Math.Max(1, Width - 36), Math.Max(1, Height - 28));
        using Font titleFont = new("Segoe UI Semibold", 11F);
        using Brush titleBrush = new SolidBrush(ForeColor);
        e.Graphics.DrawString(Title, titleFont, titleBrush, content.Left, content.Top);

        Rectangle chartArea = new(content.Left, content.Top + 30, content.Width, Math.Max(1, content.Height - 36));
        if (values.Count == 0 || values.All(value => value <= 0))
        {
            using Font emptyFont = new("Segoe UI", 9F);
            using Brush emptyBrush = new SolidBrush(Color.Gray);
            StringFormat format = new() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            e.Graphics.DrawString("No data for this period", emptyFont, emptyBrush, chartArea, format);
            return;
        }

        if (ChartType == StatisticsChartType.Pie)
        {
            DrawPieChart(e.Graphics, chartArea);
        }
        else
        {
            DrawBarChart(e.Graphics, chartArea);
        }
    }

    private void DrawBarChart(Graphics graphics, Rectangle area)
    {
        double maxValue = values.Max();
        int leftMargin = 42;
        int bottomMargin = 44;
        Rectangle plot = new(area.Left + leftMargin, area.Top + 8, Math.Max(1, area.Width - leftMargin - 8), Math.Max(1, area.Height - bottomMargin - 8));

        using Pen gridPen = new(Color.FromArgb(225, 230, 238));
        using Pen axisPen = new(Color.FromArgb(155, 165, 180));
        using Font axisFont = new("Segoe UI", 8F);
        using Brush axisBrush = new SolidBrush(Color.FromArgb(90, 100, 115));
        graphics.DrawLine(axisPen, plot.Left, plot.Bottom, plot.Right, plot.Bottom);
        graphics.DrawLine(axisPen, plot.Left, plot.Top, plot.Left, plot.Bottom);

        for (int line = 0; line <= 4; line++)
        {
            float y = plot.Bottom - plot.Height * line / 4F;
            graphics.DrawLine(gridPen, plot.Left, y, plot.Right, y);
            string valueText = FormatValue(maxValue * line / 4D);
            SizeF textSize = graphics.MeasureString(valueText, axisFont);
            graphics.DrawString(valueText, axisFont, axisBrush, plot.Left - textSize.Width - 6, y - textSize.Height / 2);
        }

        int count = values.Count;
        float slotWidth = plot.Width / (float)count;
        for (int index = 0; index < count; index++)
        {
            float barHeight = (float)(values[index] / maxValue * plot.Height);
            float barWidth = Math.Max(8F, slotWidth * 0.62F);
            float x = plot.Left + index * slotWidth + (slotWidth - barWidth) / 2F;
            float y = plot.Bottom - barHeight;
            using Brush barBrush = new SolidBrush(GetPaletteColor(index));
            graphics.FillRectangle(barBrush, x, y, barWidth, barHeight);

            string label = Shorten(labels.ElementAtOrDefault(index) ?? string.Empty, 12);
            StringFormat labelFormat = new() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Near };
            graphics.DrawString(label, axisFont, axisBrush, new RectangleF(x - 12, plot.Bottom + 6, barWidth + 24, bottomMargin - 4), labelFormat);
        }
    }

    private void DrawPieChart(Graphics graphics, Rectangle area)
    {
        double total = values.Where(value => value > 0).Sum();
        int diameter = Math.Min(area.Height - 12, Math.Min(area.Width / 2, 220));
        Rectangle pie = new(area.Left + 8, area.Top + (area.Height - diameter) / 2, diameter, diameter);
        float startAngle = 0F;

        for (int index = 0; index < values.Count; index++)
        {
            if (values[index] <= 0)
            {
                continue;
            }

            float sweepAngle = (float)(values[index] / total * 360D);
            using Brush sliceBrush = new SolidBrush(GetPaletteColor(index));
            graphics.FillPie(sliceBrush, pie, startAngle, sweepAngle);
            startAngle += sweepAngle;
        }

        using Font legendFont = new("Segoe UI", 8.5F);
        using Brush legendBrush = new SolidBrush(ForeColor);
        int legendX = pie.Right + 20;
        int legendY = area.Top + 10;
        int legendWidth = Math.Max(90, area.Right - legendX);
        for (int index = 0; index < labels.Count; index++)
        {
            if (index >= values.Count || values[index] <= 0)
            {
                continue;
            }

            using Brush itemBrush = new SolidBrush(GetPaletteColor(index));
            graphics.FillRectangle(itemBrush, legendX, legendY + 3, 10, 10);
            double originalValue = rawValues.ElementAtOrDefault(index);
            string legend = $"{Shorten(labels[index], 16)}  {originalValue:N0}";
            graphics.DrawString(legend, legendFont, legendBrush, new RectangleF(legendX + 16, legendY, legendWidth - 16, 22));
            legendY += 24;
            if (legendY > area.Bottom - 22)
            {
                break;
            }
        }
    }

    private static Color GetPaletteColor(int index)
    {
        Color[] palette =
        [
            Color.FromArgb(37, 99, 235),
            Color.FromArgb(16, 185, 129),
            Color.FromArgb(245, 158, 11),
            Color.FromArgb(239, 68, 68),
            Color.FromArgb(139, 92, 246),
            Color.FromArgb(14, 165, 233),
            Color.FromArgb(236, 72, 153)
        ];

        return palette[index % palette.Length];
    }

    private static string FormatValue(double value)
        => value >= 1_000_000 ? $"{value / 1_000_000:N1}M" : value >= 1_000 ? $"{value / 1_000:N1}K" : value.ToString("N0");

    private static string Shorten(string text, int maxLength)
        => text.Length <= maxLength ? text : $"{text[..Math.Max(1, maxLength - 1)]}…";
}
