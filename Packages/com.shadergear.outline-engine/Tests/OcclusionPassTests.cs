using NUnit.Framework;
using UnityEngine;
using SHADERGEAR.OutlineEngine;
using UnityEngine.Rendering.Universal;

public class OcclusionPassTests
{
    [Test]
    public void CreatingDoesNotThrow()
    {
        new OcclusionPass(RenderPassEvent.BeforeRenderingPostProcessing, 1 << LayerMask.NameToLayer("Default"));
    }

    [Test]
    public void DisposingDoesNotThrow()
    {
        var occlusionPass = new OcclusionPass(RenderPassEvent.BeforeRenderingPostProcessing, 1 << LayerMask.NameToLayer("Default"));
        occlusionPass.Dispose();
    }

    [Test]
    public void ShaderExists()
    {
        var shader = Resources.Load<Shader>("OutlineEngine/OcclusionPass");
        Assert.NotNull(shader);
    }
}
