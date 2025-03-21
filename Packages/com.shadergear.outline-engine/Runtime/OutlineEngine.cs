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
        public RenderingLayerMask OcclusionLayers { get; set; } = 0;

        [field: SerializeField]
        public RenderingEvent Event { get; set; } = RenderingEvent.RenderBeforePostProcessing;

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

        static CompareFunction GetCompareFunction(RenderingOcclusion renderingOcclusion)
        {
            return renderingOcclusion switch
            {
                RenderingOcclusion.RenderEverything => CompareFunction.Always,
                RenderingOcclusion.RenderNotOccluded => CompareFunction.LessEqual,
                RenderingOcclusion.RenderOccluded => CompareFunction.Greater,
                _ => throw new ArgumentOutOfRangeException(nameof(renderingOcclusion))
            };
        }

        static bool IsValidCameraType(CameraType cameraType)
        {
            return !cameraType.HasFlag(CameraType.Preview) && !cameraType.HasFlag(CameraType.Reflection);
        }

        public override void Create()
        {
            var renderPassEvent = GetRenderPassEvent(Event);
            var compareFunction = GetCompareFunction(Occlusion);

            maskPass = new(renderPassEvent, Layers, compareFunction);
            jumpPass = new(renderPassEvent, Width);
            outlinePass = new(renderPassEvent, Width, Color);
        }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            if (!IsValidCameraType(renderingData.cameraData.cameraType)) return;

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