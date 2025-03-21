using NUnit.Framework;
using SHADERGEAR.OutlineEngine;

public class OutlineDataTests
{
    [Test]
    public void CreatingDoesNotThrow()
    {
        new OutlineData();
    }

    [Test]
    public void ResettingDoesNotThrow()
    {
        var outlineData = new OutlineData();
        outlineData.Reset();
    }
}
