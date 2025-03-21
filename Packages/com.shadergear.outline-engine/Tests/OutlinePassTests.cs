using NUnit.Framework;
using UnityEngine;
using SHADERGEAR.OutlineEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering;

public class OutlinePassTests
{
    [Test]
    public void CreatingDoesNotThrow()
    {
        new OutlinePass(RenderPassEvent.BeforeRenderingPostProcessing, 8, Color.white);
    }

    [Test]
    public void DisposingDoesNotThrow()
    {
        var outlinePass = new OutlinePass(RenderPassEvent.BeforeRenderingPostProcessing, 8, Color.white);
        outlinePass.Dispose();
    }

    [Test]
    public void ShaderExists()
    {
        var shader = Resources.Load<Shader>("OutlineEngine/OutlinePass");
        Assert.NotNull(shader);
    }
}
