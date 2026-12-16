namespace HealthTracker181486.Controls
{
    /// <summary>A GraphicsView whose line chart data can be set with XAML bindings.</summary>
    public class LineChartView : GraphicsView
    {
        readonly LineChartDrawable _drawable = new();

        public LineChartView()
        {
            Drawable = _drawable;
        }

        public static readonly BindableProperty ValuesProperty = BindableProperty.Create(
            nameof(Values), typeof(float[]), typeof(LineChartView), Array.Empty<float>(),
            propertyChanged: (view, _, value) => ((LineChartView)view).Redraw(d => d.Values = (float[]?)value ?? Array.Empty<float>()));

        public static readonly BindableProperty LabelsProperty = BindableProperty.Create(
            nameof(Labels), typeof(string[]), typeof(LineChartView), Array.Empty<string>(),
            propertyChanged: (view, _, value) => ((LineChartView)view).Redraw(d => d.Labels = (string[]?)value ?? Array.Empty<string>()));

        public static readonly BindableProperty LineColorProperty = BindableProperty.Create(
            nameof(LineColor), typeof(Color), typeof(LineChartView), Color.FromArgb("#44D211"),
            propertyChanged: (view, _, value) => ((LineChartView)view).Redraw(d => d.LineColor = (Color?)value ?? Color.FromArgb("#44D211")));

        public float[] Values { get => (float[])GetValue(ValuesProperty); set => SetValue(ValuesProperty, value); }
        public string[] Labels { get => (string[])GetValue(LabelsProperty); set => SetValue(LabelsProperty, value); }
        public Color LineColor { get => (Color)GetValue(LineColorProperty); set => SetValue(LineColorProperty, value); }

        void Redraw(Action<LineChartDrawable> change)
        {
            change(_drawable);
            Invalidate();   // ask MAUI to call Draw again
        }
    }
}