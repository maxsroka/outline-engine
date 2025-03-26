using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System.Runtime.CompilerServices;
using System;

[assembly: InternalsVisibleTo("SHADERGEAR.OutlineEngine.Tests")]

namespace SHADERGEAR.OutlineEngine
{
    public class OutlineEngine : ScriptableRendererFeature
    {
        public int Width 
        {
            get
            {
                return width;
            }   
            set 
            {
                width = Mathf.Max(1, value);
            } 
        }
        
        [Header("Style")]
        [SerializeField, Min(1)]
        int width = 1;

        [field: SerializeField]
        [field: ColorUsage(showAlpha: true, hdr: true)]
        public Color Color { get; set; } = Color.white;

        [field: Header("Rendering")]
        [field: SerializeField]
        public RenderingLayerMask Layers { get; set; } = RenderingLayerMask.defaultRenderingLayerMask;

        [field: SerializeField]
        public RenderingOcclusion Occlusion { get; set; } = RenderingOcclusion.RenderEverything;

        [field: SerializeField]
        public RenderingLayerMask OcclusionLayers { get; set; } = ~0;

        [field: SerializeField]
        public RenderingEvent Event { get; set; } = RenderingEvent.RenderBeforePostProcessing;

        MaskPass maskPass;
        JumpPass jumpPass;
        OutlinePass outlinePass;
        OcclusionPass occlusionPass;

        static RenderPassEvent GetRenderPassEvent(RenderingEvent renderingEvent)
        {
            return renderingEvent switch
            {
                RenderingEvent.RenderBeforePostProcessing => RenderPassEvent.AfterRenderingTransparents,
                RenderingEvent.RenderAfterPostProcessing => RenderPassEvent.AfterRenderingPostProcessing,
                _ => throw new ArgumentOutOfRangeException(nameof(renderingEvent))
            };
        }

        static bool IsValidCameraType(CameraType cameraType)
        {
            return !cameraType.HasFlag(CameraType.Preview) && !cameraType.HasFlag(CameraType.Reflection);
        }

        public static bool RequiresOcclusionPass(RenderingOcclusion occlusion)
        {
            return occlusion == RenderingOcclusion.RenderNotOccluded || occlusion == RenderingOcclusion.RenderOccluded;
        }

        public override void Create()
        {
            var renderPassEvent = GetRenderPassEvent(Event);

            if (RequiresOcclusionPass(Occlusion))
            {
                OcclusionLayers &= ~Layers;
                occlusionPass = new(renderPassEvent, OcclusionLayers);
            }
            
            maskPass = new(renderPassEvent, Layers, Occlusion);
            jumpPass = new(renderPassEvent, Width);
            outlinePass = new(renderPassEvent, Width, Color, Occlusion);
        }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            if (!IsValidCameraType(renderingData.cameraData.cameraType)) return;

            if (RequiresOcclusionPass(Occlusion))
            {
                renderer.EnqueuePass(occlusionPass);
            }

            renderer.EnqueuePass(maskPass);
            renderer.EnqueuePass(jumpPass);
            renderer.EnqueuePass(outlinePass);
        }

        protected override void Dispose(bool disposing)
        {
            if (RequiresOcclusionPass(Occlusion))
            {
                occlusionPass.Dispose();
            }
            
            maskPass.Dispose();
            jumpPass.Dispose();
            outlinePass.Dispose();
        }
    }
}