using UnityEngine;
using System;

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
    }
}