using UnityEngine;
using UnityEngine.Rendering.Universal;
using System.Runtime.CompilerServices;
using System;

[assembly: InternalsVisibleTo("SHADERGEAR.OutlineEngine.Tests")]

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

        bool UsesOcclusionPass => Rendering.Occlusion == RenderingOcclusion.RenderNotOccluded || Rendering.Occlusion == RenderingOcclusion.RenderOccluded;
        bool UsesOutlinePass => Outline.Style != OutlineStyle.None;
        bool UsesOverlayPass => Overlay.Style != OverlayStyle.None;

        ClearPass clearPass;
        OcclusionPass occlusionPass;
        MaskPass maskPass;
        JumpPass jumpPass;
        OutlinePass outlinePass;
        OverlayPass overlayPass;

        static RenderPassEvent GetRenderPassEvent(RenderingEvent renderingEvent)
        {
            return renderingEvent switch
            {
                RenderingEvent.RenderBeforePostProcessing => RenderPassEvent.AfterRenderingTransparents,
                RenderingEvent.RenderAfterPostProcessing => RenderPassEvent.AfterRenderingPostProcessing,
                _ => throw new ArgumentOutOfRangeException(nameof(renderingEvent))
            };
        }

        static bool UsesCameraType(CameraType cameraType)
        {
            return !cameraType.HasFlag(CameraType.Preview) && !cameraType.HasFlag(CameraType.Reflection);
        }

        public override void Create()
        {
            if (!UsesOutlinePass && !UsesOverlayPass) return;

            var renderPassEvent = GetRenderPassEvent(Rendering.Event);

            clearPass = new(renderPassEvent);

            if (UsesOcclusionPass)
            {
                Rendering.Occluders &= ~Rendering.Targets;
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