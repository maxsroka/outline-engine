using NUnit.Framework;
using UnityEngine;
using SHADERGEAR.OutlineEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering;

public class MaskPassTests
{
    [Test]
    public void CreatingDoesNotThrow()
    {
        var maskPass = new MaskPass(RenderPassEvent.BeforeRenderingPostProcessing, 1 << LayerMask.NameToLayer("Default"), CompareFunction.LessEqual);
    }

    [Test]
    public void DisposingDoesNotThrow()
    {
        var maskPass = new MaskPass(RenderPassEvent.BeforeRenderingPostProcessing, 1 << LayerMask.NameToLayer("Default"), CompareFunction.LessEqual);
        maskPass.Dispose();
    }

    [Test]
    public void ShaderExists()
    {
        var shader = Resources.Load<Shader>("OutlineEngine/MaskPass");

        Assert.NotNull(shader);
    }
}
