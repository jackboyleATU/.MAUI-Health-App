namespace HealthTracker181486.Controls
{
    /// <summary>Rounded bar chart: 48 half-hour bars with an hour axis, or a few labelled bars.</summary>
    public class BarChartDrawable : IDrawable
    {
        public float[] Values { get; set; } = Array.Empty<float>();
        public string[]? BarLabels { get; set; }
        public bool HourAxis { get; set; }
        public int HighlightIndex { get; set; } = -1;
        public Color BarColor { get; set; } = Color.FromArgb("#44D211");

        public void Draw(ICanvas canvas, RectF area)
        {
            int count = Values.Length;
            if (count == 0) return;

            float axisSpace = HourAxis ? 30f : 36f;
            float left = 16, right = area.Width - 16;
            float baseline = area.Height - axisSpace;
            float plotWidth = right - left;
            float plotHeight = baseline - 10;

            float slot = plotWidth / count;
            float barWidth = HourAxis ? slot * 0.5f : Math.Min(24f, slot * 0.4f);
            float max = Math.Max(1, Values.Max());

            // Bars (a small value still shows as a dot)
            canvas.FillColor = BarColor;
            for (int i = 0; i < count; i++)
            {
                if (Values[i] <= 0) continue;
                float h = Math.Max(barWidth, Values[i] / max * plotHeight);
                float x = left + i * slot + (slot - barWidth) / 2;
                canvas.FillRoundedRectangle(x, baseline - h, barWidth, h, barWidth / 2);
            }

            // Axis
            canvas.StrokeColor = Color.FromArgb("#6B6B6B");
            canvas.StrokeSize = 2;
            canvas.DrawLine(left, baseline, right, baseline);

            if (Values.All(v => v <= 0))
            {
                canvas.FontColor = Color.FromArgb("#B5B3B8");
                canvas.FontSize = 16;
                canvas.DrawString("No data for this period", left, 0, plotWidth, baseline,
                    HorizontalAlignment.Center, VerticalAlignment.Center);
            }

            if (HourAxis)
            {
                canvas.FontColor = Color.FromArgb("#B5B3B8");
                canvas.FontSize = 14;
                string[] ticks = { "0", "6", "12", "18", "(h)" };
                for (int i = 0; i < ticks.Length; i++)
                {
                    float x = left + plotWidth * i / 4f;
                    canvas.DrawLine(x, baseline, x, baseline + 6);
                    canvas.DrawString(ticks[i], x - 20, baseline + 8, 40, 20,
                        HorizontalAlignment.Center, VerticalAlignment.Top);
                }
            }
            else if (BarLabels is not null)
            {
                canvas.FontSize = 16;
                for (int i = 0; i < Math.Min(count, BarLabels.Length); i++)
                {
                    float cx = left + slot * i + slot / 2;
                    canvas.FontColor = Color.FromArgb(i == HighlightIndex ? "#FF6B6B" : "#B5B3B8");
                    canvas.DrawString(BarLabels[i], cx - 20, baseline + 10, 40, 24,
                        HorizontalAlignment.Center, VerticalAlignment.Top);
                }
            }
        }
    }
}
