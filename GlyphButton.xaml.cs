using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Media;

namespace WindowsInternal.ComposableShell.Experiences.Calling.EmergencyDialerApp
{
    public sealed partial class GlyphButton : Button
    {
        public static readonly DependencyProperty GlyphProperty = DependencyProperty.Register(
            nameof(Glyph), typeof(string), typeof(GlyphButton), new PropertyMetadata(string.Empty));
        public static readonly DependencyProperty GlyphFontSizeProperty = DependencyProperty.Register(
            nameof(GlyphFontSize), typeof(double), typeof(GlyphButton), new PropertyMetadata(18d));
        public static readonly DependencyProperty GlyphFontFamilyProperty = DependencyProperty.Register(
            nameof(GlyphFontFamily), typeof(FontFamily), typeof(GlyphButton), new PropertyMetadata(new FontFamily("Segoe MDL2 Assets")));
        public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
            nameof(Title), typeof(string), typeof(GlyphButton), new PropertyMetadata(string.Empty));
        public static readonly DependencyProperty TitleFontSizeProperty = DependencyProperty.Register(
            nameof(TitleFontSize), typeof(double), typeof(GlyphButton), new PropertyMetadata(12d));

        public string Glyph { get => (string)GetValue(GlyphProperty); set => SetValue(GlyphProperty, value); }
        public double GlyphFontSize { get => (double)GetValue(GlyphFontSizeProperty); set => SetValue(GlyphFontSizeProperty, value); }
        public FontFamily GlyphFontFamily { get => (FontFamily)GetValue(GlyphFontFamilyProperty); set => SetValue(GlyphFontFamilyProperty, value); }
        public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
        public double TitleFontSize { get => (double)GetValue(TitleFontSizeProperty); set => SetValue(TitleFontSizeProperty, value); }

        public GlyphButton() => InitializeComponent();
    }
}
