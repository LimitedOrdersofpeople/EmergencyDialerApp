using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace WindowsInternal.ComposableShell.Experiences.Calling.EmergencyDialerApp
{
    public sealed partial class KeypadButton : Button
    {
        public static readonly DependencyProperty PrimaryContentProperty = DependencyProperty.Register(
            nameof(PrimaryContent), typeof(string), typeof(KeypadButton), new PropertyMetadata(string.Empty));
        public static readonly DependencyProperty SecondaryContentProperty = DependencyProperty.Register(
            nameof(SecondaryContent), typeof(string), typeof(KeypadButton), new PropertyMetadata(string.Empty));

        public string PrimaryContent { get => (string)GetValue(PrimaryContentProperty); set => SetValue(PrimaryContentProperty, value); }
        public string SecondaryContent { get => (string)GetValue(SecondaryContentProperty); set => SetValue(SecondaryContentProperty, value); }

        public KeypadButton() => InitializeComponent();
    }
}
