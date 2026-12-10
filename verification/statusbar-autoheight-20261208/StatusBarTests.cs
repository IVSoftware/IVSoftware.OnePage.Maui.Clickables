using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Views;

[assembly: DoNotParallelize]

/// <summary>
/// Verifies status-bar sizing independently of clickable-stack row behavior.
/// </summary>
[TestClass]
public sealed class StatusBarTests
{
    [TestMethod]
    [DataRow(300d, 48d)]
    [DataRow(800d, 56d)]
    [DataRow(2000d, 72d)]
    public void ViewportFraction_SizesOneBarWithinBounds(double viewport, double expected)
    {
        var bar = new OPStatusBarImpl { AutoHeight = 0.07 };
        Assert.IsNull(bar.EffectiveHeight);
        bar.UpdateViewportHeight(viewport);
        Assert.AreEqual(expected, bar.EffectiveHeight!.Value, 0.0001);
        Assert.AreEqual(0.07, bar.AutoHeight);
    }

    [TestMethod]
    public void Null_ReleasesAutoSizing()
    {
        var bar = new OPStatusBarImpl { AutoHeight = 0.07 };
        bar.UpdateViewportHeight(800);
        bar.AutoHeight = null;
        Assert.IsNull(bar.EffectiveHeight);
    }

    [TestMethod]
    public void InvalidFractions_PreserveAcceptedValueWithoutNotifications()
    {
        var bar = new OPStatusBarImpl { AutoHeight = 0.07 };
        bar.UpdateViewportHeight(800);
        var changes = new List<string?>();
        bar.PropertyChanged += (_, e) => changes.Add(e.PropertyName);
        foreach (var value in new[] { 0d, -1d, double.NaN, double.PositiveInfinity, double.NegativeInfinity })
        {
            bar.AutoHeight = value;
            Assert.AreEqual(0.07, bar.AutoHeight);
            Assert.AreEqual(56d, bar.EffectiveHeight!.Value, 0.0001);
        }
        Assert.HasCount(0, changes);
    }

    [TestMethod]
    public void MissingViewport_DefersSizingUntilValidMeasurementReturns()
    {
        var bar = new OPStatusBarImpl { AutoHeight = 0.07 };
        foreach (var value in new[] { 0d, -1d, double.NaN, double.PositiveInfinity })
        {
            bar.UpdateViewportHeight(800);
            bar.UpdateViewportHeight(value);
            Assert.IsNull(bar.EffectiveHeight);
        }
        bar.UpdateViewportHeight(1000);
        Assert.AreEqual(70d, bar.EffectiveHeight!.Value, 0.0001);
    }

    [TestMethod]
    public void HeightChanges_NotifyProjectionWithoutRepeatingUnchangedResults()
    {
        var bar = new OPStatusBarImpl { AutoHeight = 0.07 };
        bar.UpdateViewportHeight(800);
        var changes = new List<string?>();
        bar.PropertyChanged += (_, e) => changes.Add(e.PropertyName);
        bar.AutoHeight = 0.08;
        CollectionAssert.AreEqual(new[] { "AutoHeight", "EffectiveHeight" }, changes);
        changes.Clear();
        bar.UpdateViewportHeight(900);
        CollectionAssert.AreEqual(new[] { "EffectiveHeight" }, changes);
        changes.Clear();
        bar.UpdateViewportHeight(1000); // Both measurements produce the same upper clamp.
        Assert.HasCount(0, changes);
    }
}
