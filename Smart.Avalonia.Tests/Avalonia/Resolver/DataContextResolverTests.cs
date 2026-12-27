namespace Smart.Avalonia.Resolver;

using System.Reflection;

using global::Avalonia.Controls;

using Smart.Avalonia.Interactivity;
using Smart.Mvvm.Resolver;

[Collection(nameof(FocusThread))]
public sealed class DataContextResolverTests : IDisposable
{
    private static readonly PropertyInfo DesignModeProperty = typeof(Design).GetProperty(nameof(Design.IsDesignMode))!;

    private readonly IServiceProvider original = ResolveProvider.Default.Provider;

    public void Dispose()
    {
        DesignModeProperty.SetValue(null, false);
        ResolveProvider.Default.Provider = original;
    }

    [Fact]
    public void SetsResolvedInstanceToDataContext()
    {
        // Arrange
        var viewModel = new ViewModel();
        ResolveProvider.Default.Provider = new StubProvider(viewModel);
        var control = new Border();

        // Act
        DataContextResolver.SetType(control, typeof(ViewModel));

        // Assert
        Assert.Same(viewModel, control.DataContext);
    }

    [Fact]
    public void ResolvesInDesignMode()
    {
        // Arrange
        var viewModel = new ViewModel();
        ResolveProvider.Default.Provider = new StubProvider(viewModel);
        DesignModeProperty.SetValue(null, true);
        var control = new Border();

        // Act
        DataContextResolver.SetType(control, typeof(ViewModel));

        // Assert
        Assert.Same(viewModel, control.DataContext);
    }

    private sealed class ViewModel;

    private sealed class StubProvider : IServiceProvider
    {
        private readonly object service;

        public StubProvider(object service)
        {
            this.service = service;
        }

        public object? GetService(Type serviceType) => service;
    }
}
