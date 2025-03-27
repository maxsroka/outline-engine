using UnityEngine;
using UnityEngine.Rendering.Universal;
using System.Runtime.CompilerServices;
using System;

[assembly: InternalsVisibleTo("SHADERGEAR.OutlineEngine.Tests")]
[assembly: InternalsVisibleTo("SHADERGEAR.OutlineEngine.Editor")]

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
        
        [SerializeField, Min(1)]
        int width = 1;

        [field: SerializeField]
        [field: ColorUsage(showAlpha: true, hdr: true)]
        public Color Color { get; set; } = Color.white;

        [field: SerializeField]
        [field: Range(0f, 1f)]
        public float Softness { get; set; } = 0.05f;
        
        [field: SerializeField]
        public RenderingLayerMask Layers { get; set; } = RenderingLayerMask.defaultRenderingLayerMask;

        [field: SerializeField]
        public RenderingEvent Event { get; set; } = RenderingEvent.RenderBeforePostProcessing;
        
        [field: SerializeField]
        public RenderingOcclusion Occlusion { get; set; } = RenderingOcclusion.RenderEverything;

        [field: SerializeField]
        public RenderingLayerMask OcclusionLayers { get; set; } = ~0;

        internal bool UsesOcclusionPass => Occlusion == RenderingOcclusion.RenderNotOccluded || Occlusion == RenderingOcclusion.RenderOccluded;

        ClearPass clearPass;
        OcclusionPass occlusionPass;
        MaskPass maskPass;
        JumpPass jumpPass;
        OutlinePass outlinePass;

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
            var renderPassEvent = GetRenderPassEvent(Event);

            clearPass = new(renderPassEvent);

            if (UsesOcclusionPass)
            {
                OcclusionLayers &= ~Layers;
                occlusionPass = new(renderPassEvent, OcclusionLayers);
            }
            
            maskPass = new(renderPassEvent, Layers, Occlusion);
            jumpPass = new(renderPassEvent, Width);
            outlinePass = new(renderPassEvent, Width, Color, Occlusion, Softness);
        }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            if (!UsesCameraType(renderingData.cameraData.cameraType)) return;

            renderer.EnqueuePass(clearPass);

            if (UsesOcclusionPass)
            {
                renderer.EnqueuePass(occlusionPass);
            }

            renderer.EnqueuePass(maskPass);
            renderer.EnqueuePass(jumpPass);
            renderer.EnqueuePass(outlinePass);
        }

        protected override void Dispose(bool disposing)
        {
            if (UsesOcclusionPass)
            {
                occlusionPass.Dispose();
            }
            
            maskPass.Dispose();
            jumpPass.Dispose();
            outlinePass.Dispose();
        }
    }
}