using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace WindowsInternal.ComposableShell.Experiences.Calling.EmergencyDialerApp
{
    public sealed partial class Keypad : UserControl
    {
        public static readonly DependencyProperty IsInDialerModeProperty = DependencyProperty.Register(
            nameof(IsInDialerMode), typeof(bool), typeof(Keypad), new PropertyMetadata(false));

        public bool IsInDialerMode
        {
            get => (bool)GetValue(IsInDialerModeProperty);
            set => SetValue(IsInDialerModeProperty, value);
        }

        public Keypad() => InitializeComponent();
    }
}
