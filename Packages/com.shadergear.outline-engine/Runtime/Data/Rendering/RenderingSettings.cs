using UnityEngine;
using System;
using UnityEngine.Rendering.Universal;

namespace SHADERGEAR.OutlineEngine
{
    [Serializable]
    public class RenderingSettings
    {
        [field: SerializeField]
        public RenderingLayerMask Targets { get; set; } = RenderingLayerMask.defaultRenderingLayerMask;

        [field: SerializeField]
        public RenderingEvent Event { get; set; } = RenderingEvent.RenderBeforePostProcessing;
        
        [field: SerializeField]
        public RenderingOcclusion Occlusion { get; set; } = RenderingOcclusion.RenderEverything;

        [field: SerializeField]
        public RenderingLayerMask Occluders { get; set; } = ~0;

        [field: SerializeField]
        public bool Cutout { get; set; } = false;

        [field: SerializeField]
        public Texture2D CutoutTexture { get; set;  } = null;

        [field: SerializeField]
        [field: Range(0f, 1f)]
        public float CutoutThreshold { get; set; } = 0.001f;

        [field: SerializeField]
        public CutoutChannel CutoutChannel { get; set; } = CutoutChannel.Alpha;

        public RenderPassEvent GetRenderPassEvent()
        {
            return Event switch
            {
                RenderingEvent.RenderBeforePostProcessing => RenderPassEvent.AfterRenderingTransparents,
                RenderingEvent.RenderAfterPostProcessing => RenderPassEvent.AfterRenderingPostProcessing,
                _ => throw new ArgumentOutOfRangeException(nameof(Event))
            };
        }

        public void Validate()
        {
            ValidateOccluders();
        }

        void ValidateOccluders()
        {
            Occluders &= ~Targets;
            Occluders &= RenderingLayerMask.GetDefinedRenderingLayersCombinedMaskValue();
        }
    }
}