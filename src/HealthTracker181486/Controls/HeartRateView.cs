namespace HealthTracker181486.Controls
{
    /// <summary>Bindable heart rate range chart. Tap or drag to move the reading bubble.</summary>
    public class HeartRateChartView : GraphicsView
    {
        readonly HeartRateDrawable _drawable = new();

        public HeartRateChartView()
        {
            Drawable = _drawable;
            StartInteraction += OnTouch;
            DragInteraction += OnTouch;
        }

        public static readonly BindableProperty MinProperty = BindableProperty.Create(
            nameof(Min), typeof(float[]), typeof(HeartRateChartView), new float[48],
            propertyChanged: (view, _, value) => ((HeartRateChartView)view).SetData(min: (float[])value));

        public static readonly BindableProperty MaxProperty = BindableProperty.Create(
            nameof(Max), typeof(float[]), typeof(HeartRateChartView), new float[48],
            propertyChanged: (view, _, value) => ((HeartRateChartView)view).SetData(max: (float[])value));

        public float[] Min { get => (float[])GetValue(MinProperty); set => SetValue(MinProperty, value); }
        public float[] Max { get => (float[])GetValue(MaxProperty); set => SetValue(MaxProperty, value); }

        void SetData(float[]? min = null, float[]? max = null)
        {
            if (min is not null) _drawable.Min = min;
            if (max is not null) _drawable.Max = max;

            // Start with the bubble on the most recent slot that has readings
            _drawable.SelectedSlot = Array.FindLastIndex(_drawable.Max, v => v > 0);
            Invalidate();
        }

        void OnTouch(object? sender, TouchEventArgs e)
        {
            int slot = _drawable.SlotFromX(e.Touches[0].X, (float)Width);
            if (_drawable.Max[slot] <= 0) return;   // ignore empty slots
            _drawable.SelectedSlot = slot;
            Invalidate();
        }
    }
}