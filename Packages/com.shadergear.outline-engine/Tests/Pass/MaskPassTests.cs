using UnityEngine;
using UnityEngine.Rendering.Universal;
using NUnit.Framework;

namespace SHADERGEAR.OutlineEngine.Tests
{
    public class MaskPassTests
    {
        [Test]
        public void CreatingDoesNotThrow()
        {
            new MaskPass(RenderPassEvent.BeforeRenderingPostProcessing, 1 << LayerMask.NameToLayer("Default"), RenderingOcclusion.RenderEverything);
        }

        [Test]
        public void DisposingDoesNotThrow()
        {
            var maskPass = new MaskPass(RenderPassEvent.BeforeRenderingPostProcessing, 1 << LayerMask.NameToLayer("Default"), RenderingOcclusion.RenderEverything);
            maskPass.Dispose();
        }

        [Test]
        public void ShaderExists()
        {
            var shader = Resources.Load<Shader>("OutlineEngine/MaskPass");
            Assert.NotNull(shader);
        }
    }
}