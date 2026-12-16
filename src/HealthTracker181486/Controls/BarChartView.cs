namespace HealthTracker181486.Controls
{
    /// <summary>A GraphicsView whose bar chart data can be set with XAML bindings.</summary>
    public class BarChartView : GraphicsView
    {
        readonly BarChartDrawable _drawable = new();

        public BarChartView()
        {
            Drawable = _drawable;
        }

        public static readonly BindableProperty ValuesProperty = BindableProperty.Create(
            nameof(Values), typeof(float[]), typeof(BarChartView), Array.Empty<float>(),
            propertyChanged: (view, _, value) => ((BarChartView)view).Redraw(d => d.Values = (float[]?)value ?? Array.Empty<float>()));

        public static readonly BindableProperty BarLabelsProperty = BindableProperty.Create(
            nameof(BarLabels), typeof(string[]), typeof(BarChartView), null,
            propertyChanged: (view, _, value) => ((BarChartView)view).Redraw(d => d.BarLabels = (string[]?)value));

        public static readonly BindableProperty BarColorProperty = BindableProperty.Create(
            nameof(BarColor), typeof(Color), typeof(BarChartView), Color.FromArgb("#44D211"),
            propertyChanged: (view, _, value) => ((BarChartView)view).Redraw(d => d.BarColor = (Color)value));

        public static readonly BindableProperty HourAxisProperty = BindableProperty.Create(
            nameof(HourAxis), typeof(bool), typeof(BarChartView), false,
            propertyChanged: (view, _, value) => ((BarChartView)view).Redraw(d => d.HourAxis = (bool)value));

        public static readonly BindableProperty HighlightIndexProperty = BindableProperty.Create(
            nameof(HighlightIndex), typeof(int), typeof(BarChartView), -1,
            propertyChanged: (view, _, value) => ((BarChartView)view).Redraw(d => d.HighlightIndex = (int)value));

        public float[] Values { get => (float[])GetValue(ValuesProperty); set => SetValue(ValuesProperty, value); }
        public string[]? BarLabels { get => (string[]?)GetValue(BarLabelsProperty); set => SetValue(BarLabelsProperty, value); }
        public Color BarColor { get => (Color)GetValue(BarColorProperty); set => SetValue(BarColorProperty, value); }
        public bool HourAxis { get => (bool)GetValue(HourAxisProperty); set => SetValue(HourAxisProperty, value); }
        public int HighlightIndex { get => (int)GetValue(HighlightIndexProperty); set => SetValue(HighlightIndexProperty, value); }

        void Redraw(Action<BarChartDrawable> change)
        {
            change(_drawable);
            Invalidate();   // ask MAUI to call Draw again
        }
    }
}