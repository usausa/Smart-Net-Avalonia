namespace Smart.Avalonia.Interactivity;

using System.ComponentModel;

using global::Avalonia;
using global::Avalonia.Controls;
using global::Avalonia.Input;
using global::Avalonia.LogicalTree;
using global::Avalonia.VisualTree;
using global::Avalonia.Xaml.Interactivity;

public sealed class ValidationErrorFocusAction : StyledElementAction
{
    public override object Execute(object? sender, object? parameter)
    {
        if (!IsEnabled)
        {
            return false;
        }

        if (sender is not Visual root)
        {
            return false;
        }

        var focused = FocusError(root, out var hasErrors);
        if (!hasErrors)
        {
            return false;
        }

        if (!focused)
        {
            root.Dispatcher.Post(() => FocusError(root, out _));
        }

        if (parameter is CancelEventArgs args)
        {
            args.Cancel = true;
        }

        return true;
    }

    private static bool FocusError(Visual root, out bool hasErrors)
    {
        hasErrors = false;
        var target = FindTarget(root, static x => x.GetVisualChildren(), ref hasErrors) ??
                     FindTarget<ILogical>(root, static x => x.LogicalChildren, ref hasErrors);
        target?.Focus();
        return target is not null;
    }

    private static IInputElement? FindTarget<T>(T parent, Func<T, IEnumerable<T>> getChildren, ref bool hasErrors)
    {
        foreach (var child in getChildren(parent))
        {
            if ((child is Control control) && DataValidationErrors.GetHasErrors(control))
            {
                hasErrors = true;
                if (FindFocusable(control) is { } target)
                {
                    return target;
                }
            }

            if (FindTarget(child, getChildren, ref hasErrors) is { } descendant)
            {
                return descendant;
            }
        }

        return null;
    }

    private static IInputElement? FindFocusable(Control control)
    {
        if (control is not { IsEffectivelyEnabled: true, IsEffectivelyVisible: true })
        {
            return null;
        }

        if (control.Focusable)
        {
            return control;
        }

        return KeyboardNavigation.GetTabOnceActiveElement(control) ?? FocusManager.FindFirstFocusableElement(control);
    }
}
