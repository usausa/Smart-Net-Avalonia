namespace Smart.Avalonia.Interactivity;

using global::Avalonia.Controls;
using global::Avalonia.Threading;
using global::Avalonia.Xaml.Interactivity;

using Smart.Mvvm.Messaging;

[Collection(nameof(FocusThread))]
public sealed class RequestTriggerTests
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
            var request = new EventRequest<int>();
            var action = Attach(control, new EventRequestTrigger { Request = request });
            Show(control);

            // Act
            request.Request(5);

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
            var request = new EventRequest<int>();
            var action = Attach(control, new EventRequestTrigger { Request = request });

            // Act
            request.Request(5);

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
            var request = new EventRequest<int>();
            var action = Attach(control, new EventRequestTrigger { Request = request });
            request.Request(1);
            var window = Show(control);
            SetContent(window, null);

            // Act
            request.Request(2);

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
            var request = new EventRequest<int>();
            var trigger = new EventRequestTrigger { Request = request };
            var action = Attach(control, trigger);
            Show(control);

            // Act
            request.Request(1);
            Interaction.GetBehaviors(control).Remove(trigger);
            request.Request(2);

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
            var request = new EventRequest<int>();
            var action = Attach(control, new EventRequestTrigger { Request = request });
            var window = Show(control);
            var windowAction = Attach(window, new EventRequestTrigger { Request = request });

            // Act
            request.Request(1);
            window.Close();
            Dispatcher.UIThread.RunJobs();
            request.Request(2);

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
            var request = new EventRequest<int>();
            var action = Attach(control, new EventRequestTrigger { Request = request });
            var window = Show(control);
            SetContent(window, null);
            SetContent(window, control);

            // Act
            request.Request(5);

            // Assert
            Assert.Equal([5], action.Parameters);
        });
    }

    [Fact]
    public void FollowsRequestChanged()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var control = new Border();
            var old = new EventRequest<int>();
            var current = new EventRequest<int>();
            var trigger = new EventRequestTrigger { Request = old };
            var action = Attach(control, trigger);
            Show(control);

            // Act
            trigger.Request = current;
            old.Request(1);
            current.Request(2);

            // Assert
            Assert.Equal([2], action.Parameters);
        });
    }

    [Fact]
    public void CancelRequestTriggerPassesEventArgs()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var control = new Border();
            var request = new CancelRequest();
            Attach(control, new CancelRequestTrigger { Request = request });
            Show(control);

            // Act
            var cancel = request.IsCancel();

            // Assert
            Assert.True(cancel);
        });
    }

    [Fact]
    public void ResolveRequestTriggerPassesEventArgs()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var control = new Border();
            var request = new ResolveRequest<string>();
            Attach(control, new ResolveRequestTrigger { Request = request });
            Show(control);

            // Act
            var result = request.Resolve();

            // Assert
            Assert.Equal("resolved", result);
        });
    }
}
