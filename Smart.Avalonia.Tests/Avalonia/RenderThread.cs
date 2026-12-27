namespace Smart.Avalonia;

using global::Avalonia;
using global::Avalonia.Headless;

[CollectionDefinition(nameof(RenderThread), DisableParallelization = true)]
public sealed class RenderThread
{
    private static readonly Lazy<HeadlessUnitTestSession> Session = new(static () => HeadlessUnitTestSession.StartNew(typeof(RenderThread)));

    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<Application>().UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false });

    internal static void Run(Action action) =>
        Session.Value.Dispatch(action, CancellationToken.None).GetAwaiter().GetResult();
}
