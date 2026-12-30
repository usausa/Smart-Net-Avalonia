namespace Smart.Avalonia.Data;

using System.Globalization;

using global::Avalonia;
using global::Avalonia.Data;
using global::Avalonia.Media;

public sealed class ColorBlendConverterTests
{
    private static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

    [Fact]
    public void ConvertBlendColorAtZeroRatio()
    {
        // Arrange
        // Ratio=0: result should be same as input color
        var converter = new ColorBlendConverter
        {
            Color = Color.FromRgb(255, 255, 255),
            Ratio = 0d
        };
        var input = Color.FromRgb(100, 150, 200);

        // Act
        var result = converter.Convert(input, typeof(Color), null, Culture);

        // Assert
        var blended = Assert.IsType<Color>(result);
        Assert.Equal(input, blended);
    }

    [Fact]
    public void ConvertBlendColorAtOneRatio()
    {
        // Arrange
        // Ratio=1: result should be same as Color property
        var target = Color.FromRgb(255, 0, 128);
        var converter = new ColorBlendConverter
        {
            Color = target,
            Ratio = 1d
        };
        var input = Color.FromRgb(10, 20, 30);

        // Act
        var result = converter.Convert(input, typeof(Color), null, Culture);

        // Assert
        var blended = Assert.IsType<Color>(result);
        Assert.Equal(target.R, blended.R);
        Assert.Equal(target.G, blended.G);
        Assert.Equal(target.B, blended.B);
    }

    [Theory]
    [InlineData(0d, 100, 200)]
    [InlineData(0.5d, 150, 150)]
    [InlineData(1d, 200, 100)]
    public void ConvertBlendIncludesAlpha(double ratio, byte alpha, byte red)
    {
        // Arrange
        var converter = new ColorBlendConverter { Color = Color.FromArgb(200, 100, 0, 0), Ratio = ratio };

        // Act
        var result = converter.Convert(Color.FromArgb(100, 200, 0, 0), typeof(Color), null, Culture);

        // Assert
        Assert.Equal(Color.FromArgb(alpha, red, 0, 0), result);
    }

    [Fact]
    public void ConvertNonColorReturnsUnsetValue()
    {
        // Arrange
        var converter = new ColorBlendConverter
        {
            Color = Color.FromRgb(255, 255, 255),
            Ratio = 0.5d
        };

        // Act
        var result = converter.Convert("not a color", typeof(Color), null, Culture);

        // Assert
        Assert.Equal(AvaloniaProperty.UnsetValue, result);
    }

    [Fact]
    public void ConvertBackReturnsDoNothing()
    {
        // Arrange
        var converter = new ColorBlendConverter
        {
            Color = Color.FromRgb(255, 255, 255),
            Ratio = 0.5d
        };

        // Act
        var result = converter.ConvertBack(Color.FromRgb(128, 128, 128), typeof(Color), null, Culture);

        // Assert
        Assert.Equal(BindingOperations.DoNothing, result);
    }

    [Fact]
    public void RatioOutOfRangeThrows()
    {
        // Arrange
        var converter = new ColorBlendConverter();

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => converter.Ratio = 1.5d);
        Assert.Throws<ArgumentOutOfRangeException>(() => converter.Ratio = -0.1d);
    }
}
