using UnityEngine;
using UnityEngine.Rendering.Universal;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("SHADERGEAR.OutlineEngine.Tests")]
[assembly: InternalsVisibleTo("SHADERGEAR.OutlineEngine.Editor")]

namespace SHADERGEAR.OutlineEngine
{
    public class OutlineEngine : ScriptableRendererFeature
    {
        [field: SerializeField]
        public RenderingSettings Rendering { get; set; } = new();
        
        [field: SerializeField]
        public OutlineSettings Outline { get; set; } = new();
        
        [field: SerializeField]
        public OverlaySettings Overlay { get; set; } = new();

#if UNITY_EDITOR
        [field: SerializeField]
        internal int Tab { get; set; } = 0;
#endif

        ClearPass clearPass;
        OcclusionPass occlusionPass;
        MaskPass maskPass;
        JumpPass jumpPass;
        OutlinePass outlinePass;
        OverlayPass overlayPass;

        bool UsesOcclusionPass => Rendering.Occlusion != RenderingOcclusion.RenderEverything;
        bool UsesOutlinePass => Outline.Style != OutlineStyle.None;
        bool UsesOverlayPass => Overlay.Style != OverlayStyle.None;

        static bool UsesCameraType(CameraType cameraType)
        {
            return !cameraType.HasFlag(CameraType.Preview) && !cameraType.HasFlag(CameraType.Reflection);
        }

        public override void Create()
        {
            Rendering.Validate();
            Outline.Validate();
            Overlay.Validate();
            
            if (!UsesOutlinePass && !UsesOverlayPass) return;

            var renderPassEvent = Rendering.GetRenderPassEvent();

            clearPass = new(renderPassEvent);

            if (UsesOcclusionPass)
            {
                occlusionPass = new(renderPassEvent, Rendering.Occluders);
            }
            
            maskPass = new(renderPassEvent, Rendering.Targets, Rendering.Occlusion);

            if (UsesOutlinePass)
            {
                jumpPass = new(renderPassEvent, Outline.Width);
                outlinePass = new(renderPassEvent, Outline);
            }

            if (UsesOverlayPass)
            {
                overlayPass = new(renderPassEvent, Overlay);
            }
        }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            if (!UsesOutlinePass && !UsesOverlayPass) return;

            if (!UsesCameraType(renderingData.cameraData.cameraType)) return;

            renderer.EnqueuePass(clearPass);

            if (UsesOcclusionPass)
            {
                renderer.EnqueuePass(occlusionPass);
            }

            renderer.EnqueuePass(maskPass);

            if (UsesOutlinePass)
            {
                renderer.EnqueuePass(jumpPass);
                renderer.EnqueuePass(outlinePass);
            }

            if (UsesOverlayPass)
            {
                renderer.EnqueuePass(overlayPass);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (!UsesOutlinePass && !UsesOverlayPass) return;

            if (UsesOcclusionPass)
            {
                occlusionPass.Dispose();
            }
            
            maskPass.Dispose();

            if (UsesOutlinePass)
            {
                jumpPass.Dispose();
                outlinePass.Dispose();
            }

            if (UsesOverlayPass)
            {
                overlayPass.Dispose();
            }
        }
    }
}