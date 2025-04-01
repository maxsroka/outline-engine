using UnityEngine;
using System;

namespace SHADERGEAR.OutlineEngine
{
    [Serializable]
    public class OverlaySettings
    {
        [field: SerializeField]
        public OverlayStyle Style { get; set; } = OverlayStyle.None;

        [field: SerializeField]
        [field: ColorUsage(showAlpha: true, hdr: true)]
        public Color Color { get; set; } = Color.white;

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

        public void Validate()
        {
            
        }
    }
}