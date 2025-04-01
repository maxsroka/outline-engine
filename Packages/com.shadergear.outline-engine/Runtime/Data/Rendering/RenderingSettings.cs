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