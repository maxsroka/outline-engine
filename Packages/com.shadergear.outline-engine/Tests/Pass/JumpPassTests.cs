using UnityEngine;
using UnityEngine.Rendering.Universal;
using NUnit.Framework;

namespace SHADERGEAR.OutlineEngine.Tests
{
    public class JumpPassTests
    {
        [Test]
        public void CreatingDoesNotThrow()
        {
            new JumpPass(RenderPassEvent.BeforeRenderingPostProcessing, 3);
        }

        [Test]
        public void DisposingDoesNotThrow()
        {
            var jumpPass = new JumpPass(RenderPassEvent.BeforeRenderingPostProcessing, 3);
            jumpPass.Dispose();
        }

        [Test]
        public void ShaderExists()
        {
            var shader = Resources.Load<Shader>("OutlineEngine/JumpPass");
            Assert.NotNull(shader);
        }
    }
}