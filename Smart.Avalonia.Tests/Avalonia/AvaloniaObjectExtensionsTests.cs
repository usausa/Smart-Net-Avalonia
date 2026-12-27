namespace Smart.Avalonia;

using global::Avalonia.Controls;

public sealed class AvaloniaObjectExtensionsTests
{
    [Fact]
    public void NotifiesValueAndNull()
    {
        // Arrange
        var values = new List<string?>();
        var textBlock = new TextBlock();
        using var subscription = textBlock.PropertyChangedAsObservable(TextBlock.TextProperty).Subscribe(values.Add);

        // Act
        textBlock.Text = "text";
        textBlock.Text = null;
        textBlock.MaxLines = 1;

        // Assert
        Assert.Equal(["text", null], values);
    }

    [Fact]
    public void DoesNotNotifyAfterDisposed()
    {
        // Arrange
        var values = new List<int>();
        var textBlock = new TextBlock();
        var subscription = textBlock.PropertyChangedAsObservable(TextBlock.MaxLinesProperty).Subscribe(values.Add);
        textBlock.MaxLines = 1;

        // Act
        subscription.Dispose();
        textBlock.MaxLines = 2;

        // Assert
        Assert.Equal([1], values);
    }
}
