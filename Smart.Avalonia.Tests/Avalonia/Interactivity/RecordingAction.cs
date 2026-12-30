namespace Smart.Avalonia.Interactivity;

using System.ComponentModel;

using global::Avalonia.Xaml.Interactivity;

using Smart.Mvvm.Messaging;

internal sealed class RecordingAction : StyledElementAction
{
    public List<object?> Parameters { get; } = [];

    public override object Execute(object? sender, object? parameter)
    {
        Parameters.Add(parameter);
        if (parameter is CancelEventArgs cancel)
        {
            cancel.Cancel = true;
        }
        else if (parameter is ResolveEventArgs resolve)
        {
            resolve.Result = "resolved";
        }

        return true;
    }
}
