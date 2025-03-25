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

            Assert.AreEqual(1, outlineEngine.Width);
        }

        [Test]
        public void OcclusionLayersCantCollideWithLayers()
        {
            var outlineEngine = OutlineEngine.CreateInstance<OutlineEngine>();
            outlineEngine.Occlusion = RenderingOcclusion.RenderNotOccluded;
            outlineEngine.Layers = 0b1001;
            outlineEngine.OcclusionLayers = 0b1011;
            outlineEngine.Create();

            Assert.AreEqual(0b0010, outlineEngine.OcclusionLayers.value);
        }
    }
}