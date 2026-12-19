using HealthTrackerL00184357.Models;

namespace HealthTrackerL00184357.Drawables;

public class BarChartDrawable : IDrawable
{
    private static readonly Color LabelColor = Color.FromArgb("#52665B");
    private static readonly Color AxisColor = Color.FromArgb("#E0E7E3");

    public IReadOnlyList<ChartPoint> Data { get; set; } = [];

    public Color BarColor { get; set; } = Color.FromArgb("#1B6B50");

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        canvas.FontColor = LabelColor;
        canvas.FontSize = 11;

        if (Data.Count == 0 || Data.All(p => p.Value <= 0))
        {
            canvas.DrawString(
                "No data recorded in the last 7 days",
                dirtyRect.X, dirtyRect.Y, dirtyRect.Width, dirtyRect.Height,
                HorizontalAlignment.Center, VerticalAlignment.Center);
            return;
        }

        const float topPadding = 18f;
        const float labelHeight = 18f;

        float chartHeight = dirtyRect.Height - topPadding - labelHeight;
        float slotWidth = dirtyRect.Width / Data.Count;
        float barWidth = slotWidth * 0.55f;
        double max = Data.Max(p => p.Value);
        float baseline = topPadding + chartHeight;

        canvas.StrokeColor = AxisColor;
        canvas.StrokeSize = 1;
        canvas.DrawLine(0, baseline, dirtyRect.Width, baseline);

        for (int i = 0; i < Data.Count; i++)
        {
            ChartPoint point = Data[i];
            float barHeight = (float)(point.Value / max) * chartHeight;
            float x = (i * slotWidth) + ((slotWidth - barWidth) / 2);
            float y = baseline - barHeight;

            if (point.Value > 0)
            {
                canvas.FillColor = BarColor;
                canvas.FillRoundedRectangle(x, y, barWidth, Math.Max(barHeight, 2f), 4);

                canvas.FontSize = 10;
                canvas.DrawString(
                    FormatValue(point.Value),
                    i * slotWidth, y - 16, slotWidth, 14,
                    HorizontalAlignment.Center, VerticalAlignment.Bottom);
            }

            canvas.FontSize = 11;
            canvas.DrawString(
                point.Label,
                i * slotWidth, baseline + 2, slotWidth, labelHeight,
                HorizontalAlignment.Center, VerticalAlignment.Top);
        }
    }

    private static string FormatValue(double value) =>
        value >= 10000 ? $"{value / 1000:0.#}k" : value.ToString("N0");
}