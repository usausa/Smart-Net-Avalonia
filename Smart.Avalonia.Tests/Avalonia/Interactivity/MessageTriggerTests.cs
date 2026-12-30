namespace Smart.Avalonia.Interactivity;

using global::Avalonia.Controls;
using global::Avalonia.Threading;
using global::Avalonia.Xaml.Interactivity;

using Smart.Mvvm.Messaging;

[Collection(nameof(FocusThread))]
public sealed class MessageTriggerTests
{
    private static RecordingAction Attach(Control control, StyledElementTrigger<Control> trigger)
    {
        var action = new RecordingAction();
        trigger.Actions!.Add(action);
        Interaction.GetBehaviors(control).Add(trigger);
        return action;
    }

    private static Window Show(Control content)
    {
        var window = new Window { Content = content };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return window;
    }

    private static void SetContent(Window window, Control? content)
    {
        window.Content = content;
        Dispatcher.UIThread.RunJobs();
    }

    [Fact]
    public void ExecutesActionsWhileLoaded()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var control = new Border();
            var messenger = new Messenger();
            var action = Attach(control, new MessageTrigger { Messenger = messenger });
            Show(control);

            // Act
            messenger.Send(5);

            // Assert
            Assert.Equal([5], action.Parameters);
        });
    }

    [Fact]
    public void ExecutesActionsWhenAttachedAfterLoaded()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var control = new Border();
            Show(control);
            var messenger = new Messenger();
            var action = Attach(control, new MessageTrigger { Messenger = messenger });

            // Act
            messenger.Send(5);

            // Assert
            Assert.Equal([5], action.Parameters);
        });
    }

    [Fact]
    public void IgnoresWhileUnloaded()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var control = new Border();
            var messenger = new Messenger();
            var action = Attach(control, new MessageTrigger { Messenger = messenger });
            messenger.Send(1);
            var window = Show(control);
            SetContent(window, null);

            // Act
            messenger.Send(2);

            // Assert
            Assert.Empty(action.Parameters);
        });
    }

    [Fact]
    public void IgnoresAfterRemovedWhileLoaded()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var control = new Border();
            var messenger = new Messenger();
            var trigger = new MessageTrigger { Messenger = messenger };
            var action = Attach(control, trigger);
            Show(control);

            // Act
            messenger.Send(1);
            Interaction.GetBehaviors(control).Remove(trigger);
            messenger.Send(2);

            // Assert
            Assert.Equal([1], action.Parameters);
        });
    }

    [Fact]
    public void IgnoresAfterWindowClosed()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var control = new Border();
            var messenger = new Messenger();
            var action = Attach(control, new MessageTrigger { Messenger = messenger });
            var window = Show(control);
            var windowAction = Attach(window, new MessageTrigger { Messenger = messenger });

            // Act
            messenger.Send(1);
            window.Close();
            Dispatcher.UIThread.RunJobs();
            messenger.Send(2);

            // Assert
            Assert.Equal([1], action.Parameters);
            Assert.Equal([1], windowAction.Parameters);
        });
    }

    [Fact]
    public void ExecutesActionsOnceAfterReloaded()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var control = new Border();
            var messenger = new Messenger();
            var action = Attach(control, new MessageTrigger { Messenger = messenger });
            var window = Show(control);
            SetContent(window, null);
            SetContent(window, control);

            // Act
            messenger.Send(5);

            // Assert
            Assert.Equal([5], action.Parameters);
        });
    }

    [Fact]
    public void FollowsMessengerChanged()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var control = new Border();
            var old = new Messenger();
            var current = new Messenger();
            var trigger = new MessageTrigger { Messenger = old };
            var action = Attach(control, trigger);
            Show(control);

            // Act
            trigger.Messenger = current;
            old.Send(1);
            current.Send(2);

            // Assert
            Assert.Equal([2], action.Parameters);
        });
    }

    [Theory]
    [InlineData("A", 1)]
    [InlineData("a", 0)]
    [InlineData("B", 0)]
    public void FiltersByLabel(string label, int expected)
    {
        FocusThread.Run(() =>
        {
            // Arrange
            var control = new Border();
            var messenger = new Messenger();
            var action = Attach(control, new MessageTrigger { Messenger = messenger, Label = "A" });
            Show(control);

            // Act
            messenger.Send(label, 5);

            // Assert
            Assert.Equal(expected, action.Parameters.Count);
        });
    }

    [Fact]
    public void FiltersByAssignableMessageType()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var control = new Border();
            var messenger = new Messenger();
            var action = Attach(control, new MessageTrigger { Messenger = messenger, MessageType = typeof(IComparable) });
            Show(control);

            // Act
            messenger.Send(new object());
            messenger.Send(5);

            // Assert
            Assert.Equal([5], action.Parameters);
        });
    }

    [Fact]
    public void IgnoresWhenDisabled()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var control = new Border();
            var messenger = new Messenger();
            var action = Attach(control, new MessageTrigger { Messenger = messenger, IsEnabled = false });
            Show(control);

            // Act
            messenger.Send(5);

            // Assert
            Assert.Empty(action.Parameters);
        });
    }
}
