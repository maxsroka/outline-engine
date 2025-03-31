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
        public OutlineEvent Event { get; set; } = OutlineEvent.OutlineBeforePostProcessing;
        
        [field: SerializeField]
        public OutlineOcclusion Occlusion { get; set; } = OutlineOcclusion.OutlineEverything;

        [field: SerializeField]
        public RenderingLayerMask OcclusionLayers { get; set; } = ~0;

        [field: SerializeField]
        public Texture2D TextureSource { get; set; } = null;

        [field: SerializeField]
        public Vector2 TextureScale { get; set; } = Vector2.one;

        [field: SerializeField]
        public Vector2 TextureOffset { get; set; } = Vector2.zero;

        [field: SerializeField]
        public float TextureRotation { get; set; } = 0f;

        [field: SerializeField]
        public float TextureAnimationSpeed { get; set; } = 0f;

        [field: SerializeField]
        public float TextureAnimationDirection { get; set; } = 0f;

        internal bool UsesOcclusionPass => Occlusion == OutlineOcclusion.OutlineNotOccluded || Occlusion == OutlineOcclusion.OutlineOccluded;

        ClearPass clearPass;
        OcclusionPass occlusionPass;
        MaskPass maskPass;
        JumpPass jumpPass;
        OutlinePass outlinePass;
        FillPass fillPass;

        static RenderPassEvent GetRenderPassEvent(OutlineEvent outlineEvent)
        {
            return outlineEvent switch
            {
                OutlineEvent.OutlineBeforePostProcessing => RenderPassEvent.AfterRenderingTransparents,
                OutlineEvent.OutlineAfterPostProcessing => RenderPassEvent.AfterRenderingPostProcessing,
                _ => throw new ArgumentOutOfRangeException(nameof(outlineEvent))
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
            outlinePass = new(renderPassEvent, Width, Color, Softness, TextureSource, TextureScale, 
                TextureOffset, TextureRotation, TextureAnimationSpeed, TextureAnimationDirection);

            fillPass = new(renderPassEvent, Color);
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
            renderer.EnqueuePass(fillPass);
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
            fillPass.Dispose();
        }
    }
}