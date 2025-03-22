using NUnit.Framework;

namespace SHADERGEAR.OutlineEngine.Tests
{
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
}