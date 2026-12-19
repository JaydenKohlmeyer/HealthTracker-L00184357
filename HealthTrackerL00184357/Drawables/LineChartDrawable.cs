using HealthTrackerL00184357.Models;

namespace HealthTrackerL00184357.Drawables;

public class LineChartDrawable : IDrawable
{
    private static readonly Color LabelColor = Color.FromArgb("#52665B");
    private static readonly Color AxisColor = Color.FromArgb("#E0E7E3");

    public IReadOnlyList<ChartPoint> Data { get; set; } = [];

    public Color LineColor { get; set; } = Color.FromArgb("#1B6B50");

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        canvas.FontColor = LabelColor;
        canvas.FontSize = 11;

        if (Data.Count < 2)
        {
            canvas.DrawString(
                "Record at least two weights to see a trend",
                dirtyRect.X, dirtyRect.Y, dirtyRect.Width, dirtyRect.Height,
                HorizontalAlignment.Center, VerticalAlignment.Center);
            return;
        }

        const float sidePadding = 26f;
        const float topPadding = 26f;
        const float bottomPadding = 22f;

        float width = dirtyRect.Width - (2 * sidePadding);
        float height = dirtyRect.Height - topPadding - bottomPadding;

        double min = Data.Min(p => p.Value);
        double max = Data.Max(p => p.Value);
        double margin = max - min < 0.001 ? 1 : (max - min) * 0.2;
        double low = min - margin;
        double high = max + margin;

        float XFor(int i) => sidePadding + (i * width / (Data.Count - 1));
        float YFor(double v) => topPadding + (float)((high - v) / (high - low) * height);

        canvas.StrokeColor = AxisColor;
        canvas.StrokeSize = 1;
        canvas.DrawLine(0, topPadding + height, dirtyRect.Width, topPadding + height);

        var path = new PathF();
        path.MoveTo(XFor(0), YFor(Data[0].Value));
        for (int i = 1; i < Data.Count; i++)
        {
            path.LineTo(XFor(i), YFor(Data[i].Value));
        }

        canvas.StrokeColor = LineColor;
        canvas.StrokeSize = 3;
        canvas.StrokeLineJoin = LineJoin.Round;
        canvas.DrawPath(path);

        bool labelEveryPoint = Data.Count <= 7;

        for (int i = 0; i < Data.Count; i++)
        {
            float x = XFor(i);
            float y = YFor(Data[i].Value);

            canvas.FillColor = LineColor;
            canvas.FillCircle(x, y, 4);

            bool isEnd = i == 0 || i == Data.Count - 1;

            if (labelEveryPoint || isEnd)
            {
                canvas.FontSize = 10;
                canvas.DrawString(
                    $"{Data[i].Value:0.#}",
                    x - 25, y - 20, 50, 14,
                    HorizontalAlignment.Center, VerticalAlignment.Bottom);

                canvas.FontSize = 11;
                canvas.DrawString(
                    Data[i].Label,
                    x - 25, topPadding + height + 4, 50, 16,
                    HorizontalAlignment.Center, VerticalAlignment.Top);
            }
        }
    }
}