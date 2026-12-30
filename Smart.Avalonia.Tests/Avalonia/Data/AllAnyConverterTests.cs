namespace Smart.Avalonia.Data;

using System.Globalization;

using global::Avalonia;

public sealed class AllAnyConverterTests
{
    private static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

    // ---------------------------------------------------------------------------
    // AllConverter
    // ---------------------------------------------------------------------------

    [Fact]
    public void AllConverterAllTrueReturnsTrue()
    {
        // Arrange
        var converter = new AllConverter();

        // Act
        var result = converter.Convert([true, true, true], typeof(bool), null, Culture);

        // Assert
        Assert.Equal(true, result);
    }

    [Fact]
    public void AllConverterAnyFalseReturnsFalse()
    {
        // Arrange
        var converter = new AllConverter();

        // Act
        var result = converter.Convert([true, false, true], typeof(bool), null, Culture);

        // Assert
        Assert.Equal(false, result);
    }

    [Fact]
    public void AllConverterFirstOrLastFalseReturnsFalse()
    {
        // Arrange
        var converter = new AllConverter();

        // Act & Assert
        Assert.Equal(false, converter.Convert([false, true, true], typeof(bool), null, Culture));
        Assert.Equal(false, converter.Convert([true, true, false], typeof(bool), null, Culture));
    }

    [Fact]
    public void AllConverterInvertAllTrueReturnsFalse()
    {
        // Arrange
        var converter = new AllConverter { Invert = true };

        // Act
        var result = converter.Convert([true, true], typeof(bool), null, Culture);

        // Assert
        Assert.Equal(false, result);
    }

    [Fact]
    public void AllConverterEmptyReturnsTrue()
    {
        // Arrange
        var converter = new AllConverter();

        // Act
        var result = converter.Convert([], typeof(bool), null, Culture);

        // Assert
        Assert.Equal(true, result);
    }

    [Theory]
    [InlineData(1, true)]
    [InlineData(0, false)]
    [InlineData(0.5, true)]
    [InlineData("true", true)]
    [InlineData("False", false)]
    [InlineData(DayOfWeek.Monday, true)]
    [InlineData(null, false)]
    public void AllConverterConvertsValueToBoolean(object? value, bool expected)
    {
        // Arrange
        var converter = new AllConverter();

        // Act
        var result = converter.Convert([true, value], typeof(bool), null, Culture);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void AllConverterInvalidValueReturnsUnsetValue()
    {
        // Arrange
        var converter = new AllConverter();

        // Act & Assert
        foreach (var value in new[] { "abc", string.Empty, 'A', DateTime.Today, DBNull.Value, new object() })
        {
            Assert.Equal(AvaloniaProperty.UnsetValue, converter.Convert([true, value], typeof(bool), null, Culture));
            Assert.Equal(false, converter.Convert([false, value], typeof(bool), null, Culture));
        }
    }

    [Fact]
    public void AllConverterUnsetValueReturnsUnsetValue()
    {
        // Arrange
        var converter = new AllConverter();

        // Act
        var result = converter.Convert([true, AvaloniaProperty.UnsetValue], typeof(bool), null, Culture);

        // Assert
        Assert.Equal(AvaloniaProperty.UnsetValue, result);
    }

    [Fact]
    public void AllConverterConvertsWithoutAllocation()
    {
        // Arrange
        var converter = new AllConverter();
        object?[] values = [true, true, true];
        converter.Convert(values, typeof(bool), null, Culture);

        // Act
        var before = GC.GetAllocatedBytesForCurrentThread();
        for (var i = 0; i < 100; i++)
        {
            converter.Convert(values, typeof(bool), null, Culture);
        }

        // Assert
        Assert.InRange(GC.GetAllocatedBytesForCurrentThread() - before, 0, 99);
    }

    // ---------------------------------------------------------------------------
    // AnyConverter
    // ---------------------------------------------------------------------------

    [Fact]
    public void AnyConverterAnyTrueReturnsTrue()
    {
        // Arrange
        var converter = new AnyConverter();

        // Act
        var result = converter.Convert([false, true, false], typeof(bool), null, Culture);

        // Assert
        Assert.Equal(true, result);
    }

    [Fact]
    public void AnyConverterFirstOrLastTrueReturnsTrue()
    {
        // Arrange
        var converter = new AnyConverter();

        // Act & Assert
        Assert.Equal(true, converter.Convert([true, false, false], typeof(bool), null, Culture));
        Assert.Equal(true, converter.Convert([false, false, true], typeof(bool), null, Culture));
    }

    [Fact]
    public void AnyConverterAllFalseReturnsFalse()
    {
        // Arrange
        var converter = new AnyConverter();

        // Act
        var result = converter.Convert([false, false, false], typeof(bool), null, Culture);

        // Assert
        Assert.Equal(false, result);
    }

    [Fact]
    public void AnyConverterInvertAnyTrueReturnsFalse()
    {
        // Arrange
        var converter = new AnyConverter { Invert = true };

        // Act
        var result = converter.Convert([false, true], typeof(bool), null, Culture);

        // Assert
        Assert.Equal(false, result);
    }

    [Fact]
    public void AnyConverterEmptyReturnsFalse()
    {
        // Arrange
        var converter = new AnyConverter();

        // Act
        var result = converter.Convert([], typeof(bool), null, Culture);

        // Assert
        Assert.Equal(false, result);
    }

    [Theory]
    [InlineData(1, true)]
    [InlineData(0, false)]
    [InlineData(0.5, true)]
    [InlineData("true", true)]
    [InlineData("False", false)]
    [InlineData(DayOfWeek.Monday, true)]
    [InlineData(null, false)]
    public void AnyConverterConvertsValueToBoolean(object? value, bool expected)
    {
        // Arrange
        var converter = new AnyConverter();

        // Act
        var result = converter.Convert([false, value], typeof(bool), null, Culture);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void AnyConverterInvalidValueReturnsUnsetValue()
    {
        // Arrange
        var converter = new AnyConverter();

        // Act & Assert
        foreach (var value in new[] { "abc", string.Empty, 'A', DateTime.Today, DBNull.Value, new object() })
        {
            Assert.Equal(AvaloniaProperty.UnsetValue, converter.Convert([false, value], typeof(bool), null, Culture));
            Assert.Equal(true, converter.Convert([true, value], typeof(bool), null, Culture));
        }
    }

    [Fact]
    public void AnyConverterUnsetValueReturnsUnsetValue()
    {
        // Arrange
        var converter = new AnyConverter();

        // Act
        var result = converter.Convert([false, AvaloniaProperty.UnsetValue], typeof(bool), null, Culture);

        // Assert
        Assert.Equal(AvaloniaProperty.UnsetValue, result);
    }

    [Fact]
    public void AnyConverterConvertsWithoutAllocation()
    {
        // Arrange
        var converter = new AnyConverter();
        object?[] values = [false, false, false];
        converter.Convert(values, typeof(bool), null, Culture);

        // Act
        var before = GC.GetAllocatedBytesForCurrentThread();
        for (var i = 0; i < 100; i++)
        {
            converter.Convert(values, typeof(bool), null, Culture);
        }

        // Assert
        Assert.InRange(GC.GetAllocatedBytesForCurrentThread() - before, 0, 99);
    }
}
