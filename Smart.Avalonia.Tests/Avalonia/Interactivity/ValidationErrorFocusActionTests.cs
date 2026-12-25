namespace Smart.Avalonia.Interactivity;

using System.ComponentModel;

using global::Avalonia.Controls;
using global::Avalonia.Controls.Primitives;
using global::Avalonia.Controls.Templates;
using global::Avalonia.Threading;

[Collection(nameof(FocusThread))]
public sealed class ValidationErrorFocusActionTests
{
    private static void Show(Control content)
    {
        var window = new Window { Content = content };
        window.Show();
        window.UpdateLayout();
    }

    private static T MarkInvalid<T>(T control)
        where T : Control
    {
        DataValidationErrors.SetErrors(control, ["error"]);
        return control;
    }

    [Fact]
    public void FocusesFirstInvalidControl()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var expected = MarkInvalid(new TextBox());
            var panel = new StackPanel { Children = { new TextBox(), expected, MarkInvalid(new TextBox()) } };
            Show(panel);
            var action = new ValidationErrorFocusAction();
            var args = new CancelEventArgs();

            // Act
            var result = action.Execute(panel, args);

            // Assert
            Assert.True((bool)result);
            Assert.True(expected.IsFocused);
            Assert.True(args.Cancel);
        });
    }

    [Fact]
    public void SkipsControlsNotFocusable()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var disabled = new StackPanel { IsEnabled = false, Children = { MarkInvalid(new TextBox()) } };
            var hidden = new StackPanel { IsVisible = false, Children = { MarkInvalid(new TextBox()) } };
            var textBlock = MarkInvalid(new TextBlock());
            var expected = MarkInvalid(new TextBox());
            var panel = new StackPanel { Children = { disabled, hidden, textBlock, expected } };
            Show(panel);
            var action = new ValidationErrorFocusAction();

            // Act
            action.Execute(panel, null);

            // Assert
            Assert.True(expected.IsFocused);
        });
    }

    [Fact]
    public void FocusesControlInsideTemplate()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var expected = MarkInvalid(new TextBox());
            var control = new ContentControl { Template = new FuncControlTemplate<ContentControl>((_, _) => expected) };
            var panel = new StackPanel { Children = { control, MarkInvalid(new TextBox()) } };
            Show(panel);
            var action = new ValidationErrorFocusAction();

            // Act
            action.Execute(panel, null);

            // Assert
            Assert.True(expected.IsFocused);
        });
    }

    [Fact]
    public void FocusesControlInsidePopup()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var expected = MarkInvalid(new TextBox());
            var popup = new Popup { Child = expected };
            var panel = new StackPanel { Children = { popup } };
            Show(panel);
            popup.IsOpen = true;
            var action = new ValidationErrorFocusAction();

            // Act
            action.Execute(panel, null);

            // Assert
            Assert.True(expected.IsFocused);
        });
    }

    [Fact]
    public void FocusesFirstItemOfListBoxWithoutSelection()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var listBox = MarkInvalid(new ListBox { Items = { 1, 2, 3 } });
            var panel = new StackPanel { Children = { listBox, MarkInvalid(new TextBox()) } };
            Show(panel);
            var action = new ValidationErrorFocusAction();

            // Act
            action.Execute(panel, null);

            // Assert
            Assert.True(listBox.ContainerFromIndex(0)!.IsFocused);
        });
    }

    [Fact]
    public void FocusesSelectedItemOfListBox()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var listBox = MarkInvalid(new ListBox { Items = { 1, 2, 3 }, SelectedIndex = 1 });
            var panel = new StackPanel { Children = { listBox } };
            Show(panel);
            var action = new ValidationErrorFocusAction();

            // Act
            action.Execute(panel, null);

            // Assert
            Assert.True(listBox.ContainerFromIndex(1)!.IsFocused);
            Assert.Equal(1, listBox.SelectedIndex);
        });
    }

    [Fact]
    public void FocusesControlEnabledAfterExecute()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var expected = MarkInvalid(new TextBox());
            var panel = new StackPanel { IsEnabled = false, Children = { new TextBox(), expected, MarkInvalid(new TextBox()) } };
            Show(panel);
            var action = new ValidationErrorFocusAction();
            var args = new CancelEventArgs();

            // Act
            var result = action.Execute(panel, args);
            panel.IsEnabled = true;
            Dispatcher.UIThread.RunJobs();

            // Assert
            Assert.True((bool)result);
            Assert.True(expected.IsFocused);
            Assert.True(args.Cancel);
        });
    }

    [Fact]
    public void IgnoresControlCorrectedAfterExecute()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var corrected = MarkInvalid(new TextBox());
            var expected = MarkInvalid(new TextBox());
            var panel = new StackPanel { IsEnabled = false, Children = { corrected, expected } };
            Show(panel);
            var action = new ValidationErrorFocusAction();

            // Act
            action.Execute(panel, null);
            DataValidationErrors.ClearErrors(corrected);
            panel.IsEnabled = true;
            Dispatcher.UIThread.RunJobs();

            // Assert
            Assert.True(expected.IsFocused);
        });
    }

    [Fact]
    public void KeepsFocusMovedAfterExecute()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var other = new TextBox();
            var panel = new StackPanel { Children = { MarkInvalid(new TextBox()), other } };
            Show(panel);
            var action = new ValidationErrorFocusAction();

            // Act
            action.Execute(panel, null);
            other.Focus();
            Dispatcher.UIThread.RunJobs();

            // Assert
            Assert.True(other.IsFocused);
        });
    }

    [Fact]
    public void CancelsForControlInsideUnselectedTab()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var tabControl = new TabControl { Items = { new TabItem(), new TabItem { Content = MarkInvalid(new TextBox()) } }, SelectedIndex = 0 };
            Show(tabControl);
            var action = new ValidationErrorFocusAction();
            var args = new CancelEventArgs();

            // Act
            var result = action.Execute(tabControl, args);

            // Assert
            Assert.True((bool)result);
            Assert.True(args.Cancel);
        });
    }

    [Fact]
    public void ReturnsFalseWhenNoErrors()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var textBox = new TextBox();
            var panel = new StackPanel { Children = { textBox } };
            Show(panel);
            var action = new ValidationErrorFocusAction();
            var args = new CancelEventArgs();

            // Act
            var result = action.Execute(panel, args);

            // Assert
            Assert.False((bool)result);
            Assert.False(textBox.IsFocused);
            Assert.False(args.Cancel);
        });
    }

    [Fact]
    public void SearchesControlsWithoutAllocation()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var panel = new StackPanel();
            for (var i = 0; i < 100; i++)
            {
                panel.Children.Add(new TextBox());
            }

            Show(panel);
            var action = new ValidationErrorFocusAction();
            for (var i = 0; i < 10; i++)
            {
                action.Execute(panel, null);
            }

            // Act
            var before = GC.GetAllocatedBytesForCurrentThread();
            action.Execute(panel, null);
            var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

            // Assert
            Assert.InRange(allocated, 0, 99);
        });
    }

    [Fact]
    public void ReturnsFalseWhenIsNotEnabled()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var textBox = MarkInvalid(new TextBox());
            var panel = new StackPanel { Children = { textBox } };
            Show(panel);
            var action = new ValidationErrorFocusAction { IsEnabled = false };

            // Act
            var result = action.Execute(panel, null);

            // Assert
            Assert.False((bool)result);
            Assert.False(textBox.IsFocused);
        });
    }

    [Fact]
    public void ReturnsFalseWhenSenderIsNotVisual()
    {
        // Arrange
        var action = new ValidationErrorFocusAction();

        // Act
        var result = action.Execute(new object(), null);

        // Assert
        Assert.False((bool)result);
    }
}
