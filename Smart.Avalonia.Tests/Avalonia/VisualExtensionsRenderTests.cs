namespace Smart.Avalonia;

using System.Runtime.InteropServices;

using global::Avalonia;
using global::Avalonia.Controls;
using global::Avalonia.Controls.Shapes;
using global::Avalonia.Layout;
using global::Avalonia.Media;
using global::Avalonia.Media.Imaging;

[Collection(nameof(RenderThread))]
public sealed class VisualExtensionsRenderTests
{
    private static Border Build()
    {
        var border = new Border
        {
            Width = 20,
            Height = 10,
            Background = Brushes.Red,
            Child = new Rectangle
            {
                Width = 5,
                Height = 5,
                Fill = Brushes.Blue,
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Top
            }
        };
        border.Measure(Size.Infinity);
        border.Arrange(new Rect(30, 40, 20, 10));
        return border;
    }

    private static Color GetPixel(Bitmap bitmap, int x, int y)
    {
        var pixel = new int[1];
        var handle = GCHandle.Alloc(pixel, GCHandleType.Pinned);
        try
        {
            bitmap.CopyPixels(new PixelRect(x, y, 1, 1), handle.AddrOfPinnedObject(), sizeof(int), sizeof(int));
        }
        finally
        {
            handle.Free();
        }

        return Color.FromUInt32((uint)pixel[0]);
    }

    [Fact]
    public void RenderToBitmapDrawsChildren() =>
        RenderThread.Run(static () =>
        {
            // Arrange
            var border = Build();

            // Act
            using var bitmap = border.RenderToBitmap();

            // Assert
            Assert.Equal(new PixelSize(20, 10), bitmap.PixelSize);
            Assert.Equal(Colors.Blue, GetPixel(bitmap, 4, 4));
            Assert.Equal(Colors.Red, GetPixel(bitmap, 5, 5));
            Assert.Equal(Colors.Red, GetPixel(bitmap, 19, 9));
        });

    [Fact]
    public void RenderToBitmapAppliesScaleOnce() =>
        RenderThread.Run(static () =>
        {
            // Arrange
            var border = Build();

            // Act
            using var bitmap = border.RenderToBitmap(2d);

            // Assert
            Assert.Equal(new PixelSize(40, 20), bitmap.PixelSize);
            Assert.Equal(new Size(20, 10), bitmap.Size);
            Assert.Equal(Colors.Blue, GetPixel(bitmap, 9, 9));
            Assert.Equal(Colors.Red, GetPixel(bitmap, 10, 10));
            Assert.Equal(Colors.Red, GetPixel(bitmap, 39, 19));
        });
}
