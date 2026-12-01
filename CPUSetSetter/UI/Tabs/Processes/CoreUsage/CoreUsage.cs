using CommunityToolkit.Mvvm.ComponentModel;
using System.Windows.Media;


namespace CPUSetSetter.UI.Tabs.Processes.CoreUsage
{
    /// <summary>
    /// Represents the utility and parking state of a single logical processor.
    /// </summary>
    public partial class CoreUsage : ObservableObject
    {
        private static readonly SolidColorBrush NormalBrush = CreateFrozenBrush(0, 173, 218);

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(BarBrush))]
        private double _utility;

        [ObservableProperty]
        private bool _isParked;

        public string Name { get; }

        public Brush BarBrush
        {
            get
            {
                if (Utility <= 0.6)
                    return NormalBrush;

                double t = Math.Clamp((Utility - 0.6) / 0.4, 0.0, 1.0);
                byte r = (byte)Math.Round(0 + (240 - 0) * t);
                byte g = (byte)Math.Round(173 + (48 - 173) * t);
                byte b = (byte)Math.Round(218 + (48 - 218) * t);
                return CreateFrozenBrush(r, g, b);
            }
        }

        public CoreUsage(string cpuName)
        {
            _utility = 0;
            _isParked = false;
            Name = cpuName;
        }

        private static SolidColorBrush CreateFrozenBrush(byte r, byte g, byte b)
        {
            SolidColorBrush brush = new(Color.FromRgb(r, g, b));
            brush.Freeze();
            return brush;
        }
    }
}
