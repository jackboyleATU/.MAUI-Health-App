namespace HealthTracker181486.Controls
{
    /// <summary>Line chart with a gradient fill and a dashed average line. Values of 0 or less are gaps.</summary>
    public class LineChartDrawable : IDrawable
    {
        public float[] Values { get; set; } = Array.Empty<float>();
        public string[] Labels { get; set; } = Array.Empty<string>();
        public Color LineColor { get; set; } = Color.FromArgb("#44D211");

        static readonly Color Grey = Color.FromArgb("#B5B3B8");
        static readonly Color GridColor = Color.FromArgb("#3A3A3C");

        public void Draw(ICanvas canvas, RectF area)
        {
            const float left = 44, right = 12, top = 12, labelSpace = 28;
            float bottom = area.Height - labelSpace;
            float width = area.Width - left - right;

            canvas.FontColor = Grey;
            canvas.FontSize = 12;

            var present = Values.Where(v => v > 0).ToArray();
            if (present.Length == 0)
            {
                canvas.DrawString("No data for this period", 0, 0, area.Width, area.Height,
                    HorizontalAlignment.Center, VerticalAlignment.Center);
                return;
            }

            // Scale to the data, not from zero, so small changes (e.g. heart rate) are visible
            float min = present.Min(), max = present.Max();
            float pad = Math.Max(1, (max - min) * 0.15f);
            min = Math.Max(0, min - pad);
            max += pad;

            float X(int i) => left + (Values.Length == 1 ? width / 2 : width * i / (Values.Length - 1));
            float Y(float v) => bottom - (v - min) / (max - min) * (bottom - top);

            // Horizontal grid lines with value labels
            canvas.StrokeColor = GridColor;
            canvas.StrokeSize = 1;
            for (int g = 0; g <= 2; g++)
            {
                float value = min + (max - min) * g / 2;
                float y = Y(value);
                canvas.DrawLine(left, y, area.Width - right, y);
                canvas.DrawString(Short(value), 0, y - 8, left - 6, 16,
                    HorizontalAlignment.Right, VerticalAlignment.Center);
            }

            // Split into runs of consecutive values, so missing days leave a gap
            var runs = new List<List<PointF>>();
            List<PointF>? run = null;
            for (int i = 0; i < Values.Length; i++)
            {
                if (Values[i] <= 0) { run = null; continue; }
                if (run is null) runs.Add(run = new List<PointF>());
                run.Add(new PointF(X(i), Y(Values[i])));
            }

            // Gradient fill under each run
            var fill = new LinearGradientPaint
            {
                StartColor = LineColor.WithAlpha(0.35f),
                EndColor = LineColor.WithAlpha(0f),
                StartPoint = new Point(0, 0),
                EndPoint = new Point(0, 1)
            };
            canvas.SetFillPaint(fill, new RectF(left, top, width, bottom - top));
            foreach (var points in runs.Where(r => r.Count > 1))
            {
                var area_ = new PathF(points[0].X, bottom);
                foreach (var p in points) area_.LineTo(p);
                area_.LineTo(points[^1].X, bottom);
                area_.Close();
                canvas.FillPath(area_);
            }

            // Dashed average line
            float avgY = Y(present.Average());
            canvas.StrokeColor = Grey;
            canvas.StrokeSize = 1.5f;
            canvas.StrokeDashPattern = new float[] { 4, 4 };
            canvas.DrawLine(left, avgY, area.Width - right, avgY);
            canvas.StrokeDashPattern = null;

            // The line itself
            canvas.StrokeColor = LineColor;
            canvas.StrokeSize = 3;
            canvas.StrokeLineJoin = LineJoin.Round;
            canvas.StrokeLineCap = LineCap.Round;
            foreach (var points in runs)
            {
                if (points.Count == 1) { canvas.FillColor = LineColor; canvas.FillCircle(points[0], 3); continue; }
                var line = new PathF(points[0]);
                foreach (var p in points.Skip(1)) line.LineTo(p);
                canvas.DrawPath(line);
            }

            // Highlight the latest value
            int last = Array.FindLastIndex(Values, v => v > 0);
            canvas.FillColor = Colors.White;
            canvas.FillCircle(X(last), Y(Values[last]), 5);
            canvas.FillColor = LineColor;
            canvas.FillCircle(X(last), Y(Values[last]), 3);

            // X labels, thinned out so they never overlap
            int step = Math.Max(1, (int)Math.Ceiling(Labels.Length / 8.0));
            for (int i = 0; i < Labels.Length && i < Values.Length; i += step)
                canvas.DrawString(Labels[i], X(i) - 20, bottom + 8, 40, 16,
                    HorizontalAlignment.Center, VerticalAlignment.Top);
        }

        static string Short(float v) => v >= 1000 ? $"{v / 1000:0.#}k" : $"{v:0.#}";
    }
}