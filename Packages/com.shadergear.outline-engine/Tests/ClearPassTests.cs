using UnityEngine;
using UnityEngine.Rendering.Universal;
using NUnit.Framework;

namespace SHADERGEAR.OutlineEngine.Tests
{
    public class ClearPassTests
    {
        [Test]
        public void CreatingDoesNotThrow()
        {
            new ClearPass(RenderPassEvent.AfterRenderingPostProcessing);
        }
    }
}