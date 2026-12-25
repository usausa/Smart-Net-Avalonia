namespace Smart.Avalonia;

using global::Avalonia.Controls;

public sealed class VisualExtensionsTests
{
    //------------------------------------------------------------
    // Descendant
    //------------------------------------------------------------

    [Fact]
    public void FindDescendantsWithStateReturnsMatchingInDepthFirstOrder()
    {
        // Arrange
        var (root, inner, _, shallow) = Build();

        // Act
        var descendants = root.FindDescendants<Control, int>(5, static (x, s) => x.Name!.Length >= s).ToList();

        // Assert
        Assert.Equal([inner, shallow], descendants);
    }

    [Fact]
    public void FindDescendantsWithStateContinuesWhenFoundIsRemoved()
    {
        // Arrange
        var (root, inner, deep, shallow) = Build();
        var found = new List<TextBlock>();

        // Act
        inner.Children.Add(new TextBlock());
        foreach (var text in root.FindDescendants<TextBlock, int>(0, static (_, _) => true))
        {
            found.Add(text);
            ((Panel)text.Parent!).Children.Remove(text);
        }

        // Assert
        Assert.Equal(3, found.Count);
        Assert.Same(deep, found[0]);
        Assert.Same(shallow, found[2]);
        Assert.Empty(inner.Children);
        Assert.Equal([inner], root.Children);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(9999)]
    public void FindDescendantsWithStateReleasesChildren(int count)
    {
        // Arrange
        var inner = new StackPanel();
        var root = new StackPanel { Children = { inner } };
        for (var i = 0; i < 1000; i++)
        {
            inner.Children.Add(new TextBlock());
            root.Children.Add(new TextBlock());
        }

        // Act
        _ = root.FindDescendants<TextBlock, int>(0, static (_, _) => true).Take(count).ToList();
        var before = GC.GetAllocatedBytesForCurrentThread();
        inner.Children.RemoveAt(999);
        root.Children.RemoveAt(1000);
        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

        // Assert
        Assert.InRange(allocated, 0, 4999);
    }

    [Fact]
    public void FindDescendantsWithStateSearchesWithoutAllocation()
    {
        // Arrange
        var panel = new StackPanel();
        for (var i = 0; i < 100; i++)
        {
            panel.Children.Add(new TextBlock());
        }

        // Act
        var all = MeasureAllocation(() => _ = panel.FindDescendants<TextBlock, int>(0, static (_, _) => false).FirstOrDefault());
        var first = MeasureAllocation(() => _ = panel.FindDescendant<TextBlock, int>(0, static (_, _) => false));

        // Assert
        Assert.InRange(all, 0, 999);
        Assert.InRange(first, 0, 99);
    }

    private static long MeasureAllocation(Action action)
    {
        for (var i = 0; i < 10; i++)
        {
            action();
        }

        var before = GC.GetAllocatedBytesForCurrentThread();
        action();
        return GC.GetAllocatedBytesForCurrentThread() - before;
    }

    [Fact]
    public void FindDescendantWithStateReturnsFirstMatch()
    {
        // Arrange
        var (root, _, deep, shallow) = Build();

        // Act & Assert
        Assert.Same(deep, root.FindDescendant<TextBlock, int>(4, static (x, s) => x.Name!.Length == s));
        Assert.Same(shallow, root.FindDescendant<TextBlock, int>(7, static (x, s) => x.Name!.Length == s));
        Assert.Null(root.FindDescendant<TextBlock, string>("none", static (x, s) => x.Name == s));
    }

    [Fact]
    public void FindDescendantOrSelfWithStateChecksSelf()
    {
        // Arrange
        var (root, inner, _, _) = Build();

        // Act & Assert
        Assert.Same(root, root.FindDescendantOrSelf<StackPanel, string>("root", static (x, s) => x.Name == s));
        Assert.Same(inner, root.FindDescendantOrSelf<StackPanel, string>("inner", static (x, s) => x.Name == s));
    }

    //------------------------------------------------------------
    // Ascendant
    //------------------------------------------------------------

    [Fact]
    public void FindAscendantWithStateSkipsNotMatching()
    {
        // Arrange
        var (root, _, deep, _) = Build();

        // Act & Assert
        Assert.Same(root, deep.FindAscendant<StackPanel, string>("root", static (x, s) => x.Name == s));
        Assert.Null(deep.FindAscendant<StackPanel, string>("none", static (x, s) => x.Name == s));
    }

    [Fact]
    public void FindAscendantOrSelfWithStateChecksSelf()
    {
        // Arrange
        var (root, inner, _, _) = Build();

        // Act & Assert
        Assert.Same(inner, inner.FindAscendantOrSelf<StackPanel, string>("inner", static (x, s) => x.Name == s));
        Assert.Same(root, inner.FindAscendantOrSelf<StackPanel, string>("root", static (x, s) => x.Name == s));
    }

    private static (StackPanel Root, StackPanel Inner, TextBlock Deep, TextBlock Shallow) Build()
    {
        var deep = new TextBlock { Name = "deep" };
        var shallow = new TextBlock { Name = "shallow" };
        var inner = new StackPanel { Name = "inner", Children = { deep } };
        var root = new StackPanel { Name = "root", Children = { inner, shallow } };
        return (root, inner, deep, shallow);
    }
}
