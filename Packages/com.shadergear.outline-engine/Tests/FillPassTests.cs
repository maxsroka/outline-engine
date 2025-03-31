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
            new FillPass(RenderPassEvent.BeforeRenderingPostProcessing, Color.white);
        }

        [Test]
        public void DisposingDoesNotThrow()
        {
            var jumpPass = new FillPass(RenderPassEvent.BeforeRenderingPostProcessing, Color.white);
            jumpPass.Dispose();
        }

        [Test]
        public void ShaderExists()
        {
            var shader = Resources.Load<Shader>("OutlineEngine/FillPass");
            Assert.NotNull(shader);
        }
    }
}