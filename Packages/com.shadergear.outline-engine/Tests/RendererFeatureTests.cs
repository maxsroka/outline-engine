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
        public void ValidateWidth()
        {
            var outlineEngine = OutlineEngine.CreateInstance<OutlineEngine>();
            outlineEngine.Outline.Width = 0;
            outlineEngine.Outline.ValidateWidth();

            Assert.AreEqual(1, outlineEngine.Outline.Width);
        }

        [Test]
        public void OccludersCantCollideWithTargets()
        {
            var outlineEngine = OutlineEngine.CreateInstance<OutlineEngine>();
            outlineEngine.Rendering.Occlusion = RenderingOcclusion.RenderNotOccluded;
            outlineEngine.Rendering.Targets = 0b1001;
            outlineEngine.Rendering.Occluders = 0b1011;
            outlineEngine.Create();

            Assert.AreEqual(0b0010, outlineEngine.Rendering.Occluders.value);
        }
    }
}