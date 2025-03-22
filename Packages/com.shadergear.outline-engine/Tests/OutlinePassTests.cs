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
            new OutlinePass(RenderPassEvent.BeforeRenderingPostProcessing, 8, Color.white, RenderingOcclusion.RenderOccluded);
        }

        [Test]
        public void DisposingDoesNotThrow()
        {
            var outlinePass = new OutlinePass(RenderPassEvent.BeforeRenderingPostProcessing, 8, Color.white, RenderingOcclusion.RenderOccluded);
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