namespace Smart.Avalonia.Interactivity;

using global::Avalonia;
using global::Avalonia.Controls;
using global::Avalonia.Headless;
using global::Avalonia.Input;
using global::Avalonia.Layout;
using global::Avalonia.Media;
using global::Avalonia.Xaml.Interactivity;

using Smart.Avalonia.Input;

[Collection(nameof(FocusThread))]
public sealed class LongPressBehaviorPointerTests
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(5);

    private static readonly TimeSpan Wait = TimeSpan.FromMilliseconds(200);

    private static readonly Point Inside = new(20, 20);

    private static readonly Point Outside = new(150, 150);

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void DoesNotExecuteCommandWhenPointerMovedOutside(bool button)
    {
        FocusThread.Run(() =>
        {
            // Arrange
            var count = 0;
            var window = Show(button, new DelegateCommand(() => count++));
            window.MouseMove(Inside);
            window.MouseDown(Inside, MouseButton.Left);

            // Act
            window.MouseMove(Outside, RawInputModifiers.LeftMouseButton);
            var before = count;
            TestDispatcher.ProcessUntil(static () => false, Wait);
            window.MouseUp(Outside, MouseButton.Left);
            window.Close();

            // Assert
            Assert.Equal(before, count);
        });
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void DoesNotExecuteCommandWhenTouchMovedOutside(bool button)
    {
        FocusThread.Run(() =>
        {
            // Arrange
            var count = 0;
            var window = Show(button, new DelegateCommand(() => count++));
            using var touch = window.TouchBegin(Inside);

            // Act
            window.TouchMove(touch, Outside);
            var before = count;
            TestDispatcher.ProcessUntil(static () => false, Wait);
            window.TouchEnd(touch, Outside);
            window.Close();

            // Assert
            Assert.Equal(before, count);
        });
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ExecutesCommandWhenPointerMovedInside(bool button)
    {
        FocusThread.Run(() =>
        {
            // Arrange
            var count = 0;
            var window = Show(button, new DelegateCommand(() => count++));
            window.MouseMove(Inside);
            window.MouseDown(Inside, MouseButton.Left);

            // Act
            window.MouseMove(Inside + new Point(10, 10), RawInputModifiers.LeftMouseButton);
            TestDispatcher.ProcessUntil(() => count > 0, Timeout);
            window.MouseUp(Inside, MouseButton.Left);
            window.Close();

            // Assert
            Assert.Equal(1, count);
        });
    }

    private static Window Show(bool button, DelegateCommand command)
    {
        Control control = button ? new Button { Content = "Button" } : new Border { Background = Brushes.Red };
        control.Width = 50;
        control.Height = 50;
        control.HorizontalAlignment = HorizontalAlignment.Left;
        control.VerticalAlignment = VerticalAlignment.Top;
        Interaction.GetBehaviors(control).Add(new LongPressBehavior { Command = command, Duration = TimeSpan.FromMilliseconds(100) });
        var window = new Window { Width = 200, Height = 200, Content = control };
        window.Show();
        return window;
    }
}
