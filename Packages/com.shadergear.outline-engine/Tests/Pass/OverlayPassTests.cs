using UnityEngine;
using UnityEngine.Rendering.Universal;
using NUnit.Framework;

namespace SHADERGEAR.OutlineEngine.Tests
{
    public class FillPassTests
    {
        [Test]
        public void CreatingDoesNotThrow()
        {
            new OverlayPass(RenderPassEvent.BeforeRenderingPostProcessing, new OverlaySettings());
        }

        [Test]
        public void DisposingDoesNotThrow()
        {
            var jumpPass = new OverlayPass(RenderPassEvent.BeforeRenderingPostProcessing, new OverlaySettings());
            jumpPass.Dispose();
        }

        [Test]
        public void ShaderExists()
        {
            var shader = Resources.Load<Shader>("OutlineEngine/OverlayPass");
            Assert.NotNull(shader);
        }
    }
}