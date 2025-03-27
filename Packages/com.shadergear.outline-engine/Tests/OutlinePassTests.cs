using UnityEngine;
using UnityEngine.Rendering.Universal;
using NUnit.Framework;

namespace SHADERGEAR.OutlineEngine.Tests
{
    public class OutlinePassTests
    {
        [Test]
        public void CreatingDoesNotThrow()
        {
            new OutlinePass(RenderPassEvent.BeforeRenderingPostProcessing, 8, Color.white, RenderingOcclusion.RenderOccluded, 0.5f);
        }

        [Test]
        public void DisposingDoesNotThrow()
        {
            var outlinePass = new OutlinePass(RenderPassEvent.BeforeRenderingPostProcessing, 8, Color.white, RenderingOcclusion.RenderOccluded, 0.5f);
            outlinePass.Dispose();
        }

        [Test]
        public void ShaderExists()
        {
            var shader = Resources.Load<Shader>("OutlineEngine/OutlinePass");
            Assert.NotNull(shader);
        }
    }
}