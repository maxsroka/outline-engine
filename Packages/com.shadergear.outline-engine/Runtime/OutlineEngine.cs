using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("SHADERGEAR.OutlineEngine.Tests")]

namespace SHADERGEAR.OutlineEngine
{
    public class OutlineEngine : ScriptableRendererFeature
    {
        MaskPass maskPass;
        JumpPass jumpPass;
        OutlinePass outlinePass;

        public override void Create()
        {
            maskPass = new(RenderPassEvent.BeforeRenderingPostProcessing, 1 << LayerMask.NameToLayer("Default"), CompareFunction.LessEqual);
            jumpPass = new(RenderPassEvent.BeforeRenderingPostProcessing, 1);
            outlinePass = new(RenderPassEvent.BeforeRenderingPostProcessing, 1, Color.white);
        }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            renderer.EnqueuePass(maskPass);
            renderer.EnqueuePass(jumpPass);
            renderer.EnqueuePass(outlinePass);
        }

        protected override void Dispose(bool disposing)
        {
            maskPass.Dispose();
            jumpPass.Dispose();
            outlinePass.Dispose();
        }
    }
}