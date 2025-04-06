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
            new OutlinePass(RenderPassEvent.BeforeRenderingPostProcessing, new OutlineSettings());
        }

        [Test]
        public void DisposingDoesNotThrow()
        {
            var outlinePass = new OutlinePass(RenderPassEvent.BeforeRenderingPostProcessing, new OutlineSettings());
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