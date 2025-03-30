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
            new OutlinePass(RenderPassEvent.BeforeRenderingPostProcessing, 8, Color.white, 0.5f, null, Vector2.one, Vector2.zero, 0f, 0f, 0f);
        }

        [Test]
        public void DisposingDoesNotThrow()
        {
            var outlinePass = new OutlinePass(RenderPassEvent.BeforeRenderingPostProcessing, 8, Color.white, 0.5f, null, Vector2.one, Vector2.zero, 0f, 0f, 0f);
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