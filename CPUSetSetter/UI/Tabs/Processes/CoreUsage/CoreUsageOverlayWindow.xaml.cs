using System.ComponentModel;
using System.Windows;
using System.Windows.Input;


namespace CPUSetSetter.UI.Tabs.Processes.CoreUsage
{
    public partial class CoreUsageOverlayWindow : Window
    {
        private static CoreUsageOverlayWindow? _instance;

        public static bool IsOverlayVisible => _instance is not null && _instance.Visibility == Visibility.Visible;

        private CoreUsageOverlayWindow()
        {
            InitializeComponent();
        }

        public static void Toggle()
        {
            if (_instance is null)
            {
                _instance = new CoreUsageOverlayWindow();
            }

            if (_instance.Visibility == Visibility.Visible)
            {
                _instance.Hide();
            }
            else
            {
                _instance.Show();
                _instance.Activate();
            }
        }

        public static void CloseOverlay()
        {
            if (_instance is not null)
            {
                _instance.Hide();
            }
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            e.Cancel = true;
            Hide();
            base.OnClosing(e);
        }

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
            {
                DragMove();
            }
        }

        private void TopmostMenuItem_Click(object sender, RoutedEventArgs e)
        {
            Topmost = topmostMenuItem.IsChecked;
        }

        private void CloseMenuItem_Click(object sender, RoutedEventArgs e)
        {
            Hide();
        }
    }
}
