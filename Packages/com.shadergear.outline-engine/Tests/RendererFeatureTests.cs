using NUnit.Framework;

namespace SHADERGEAR.OutlineEngine.Tests
{
    public class RendererFeatureTests
    {
        [Test]
        public void CreatingInstanceDoesNotThrow()
        {
            OutlineEngine.CreateInstance<OutlineEngine>();
        }

        [Test]
        public void CreatingResourcesDoesNotThrow()
        {
            var outlineEngine = OutlineEngine.CreateInstance<OutlineEngine>();
            outlineEngine.Create();
        }

        [Test]
        public void DisposingResourcesDoesNotThrow()
        {
            var outlineEngine = OutlineEngine.CreateInstance<OutlineEngine>();
            outlineEngine.Create();
            outlineEngine.Dispose();
        }

        [Test]
        public void DestroyingInstanceDoesNotThrow()
        {
            var outlineEngine = OutlineEngine.CreateInstance<OutlineEngine>();
            OutlineEngine.DestroyImmediate(outlineEngine);
        }

        [Test]
        public void CannotSetWidthBelow1()
        {
            var outlineEngine = OutlineEngine.CreateInstance<OutlineEngine>();
            outlineEngine.Width = 0;

            Assert.AreEqual(outlineEngine.Width, 1);
        }
    }
}