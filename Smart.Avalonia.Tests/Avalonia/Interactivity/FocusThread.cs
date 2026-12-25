namespace Smart.Avalonia.Interactivity;

using global::Avalonia;
using global::Avalonia.Headless;
using global::Avalonia.Themes.Fluent;

[CollectionDefinition(nameof(FocusThread), DisableParallelization = true)]
public sealed class FocusThread
{
    private static readonly Lazy<HeadlessUnitTestSession> Session = new(static () => HeadlessUnitTestSession.StartNew(typeof(TestApplication)));

    internal static void Run(Action action) =>
        Session.Value.Dispatch(action, CancellationToken.None).GetAwaiter().GetResult();

    public sealed class TestApplication : Application
    {
        public override void Initialize() => Styles.Add(new FluentTheme());
    }
}
