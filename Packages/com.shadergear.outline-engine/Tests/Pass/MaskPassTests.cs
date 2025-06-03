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
            new MaskPass(RenderPassEvent.BeforeRenderingPostProcessing, 1 << LayerMask.NameToLayer("Default"), RenderingOcclusion.RenderEverything, false, null, 0f, CutoutChannel.Alpha);
        }

        [Test]
        public void DisposingDoesNotThrow()
        {
            var maskPass = new MaskPass(RenderPassEvent.BeforeRenderingPostProcessing, 1 << LayerMask.NameToLayer("Default"), RenderingOcclusion.RenderEverything, false, null, 0f, CutoutChannel.Alpha);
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