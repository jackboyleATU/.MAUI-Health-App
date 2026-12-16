namespace HealthTracker181486.Controls
{
    /// <summary>A progress bar with fully rounded ends, drawn with MAUI Graphics.</summary>
    public class RoundedProgressBar : GraphicsView, IDrawable
    {
        public RoundedProgressBar()
        {
            Drawable = this;
            HeightRequest = 12;
        }

        public static readonly BindableProperty ProgressProperty = BindableProperty.Create(
            nameof(Progress), typeof(double), typeof(RoundedProgressBar), 0.0,
            propertyChanged: (view, _, _) => ((RoundedProgressBar)view).Invalidate());

        public static readonly BindableProperty ProgressColorProperty = BindableProperty.Create(
            nameof(ProgressColor), typeof(Color), typeof(RoundedProgressBar), Colors.LimeGreen,
            propertyChanged: (view, _, _) => ((RoundedProgressBar)view).Invalidate());

        public static readonly BindableProperty TrackColorProperty = BindableProperty.Create(
            nameof(TrackColor), typeof(Color), typeof(RoundedProgressBar), Color.FromArgb("#2A2A2C"),
            propertyChanged: (view, _, _) => ((RoundedProgressBar)view).Invalidate());

        /// <summary>0 to 1.</summary>
        public double Progress { get => (double)GetValue(ProgressProperty); set => SetValue(ProgressProperty, value); }
        public Color ProgressColor { get => (Color)GetValue(ProgressColorProperty); set => SetValue(ProgressColorProperty, value); }
        public Color TrackColor { get => (Color)GetValue(TrackColorProperty); set => SetValue(TrackColorProperty, value); }

        public void Draw(ICanvas canvas, RectF area)
        {
            float radius = area.Height / 2;

            // Background track
            canvas.FillColor = TrackColor;
            canvas.FillRoundedRectangle(area, radius);

            // Filled part; never narrower than a circle, so a small value still shows as a dot
            float fraction = (float)Math.Clamp(Progress, 0, 1);
            if (fraction <= 0) return;
            float width = Math.Max(area.Height, area.Width * fraction);

            canvas.FillColor = ProgressColor;
            canvas.FillRoundedRectangle(area.X, area.Y, width, area.Height, radius);
        }
    }
}