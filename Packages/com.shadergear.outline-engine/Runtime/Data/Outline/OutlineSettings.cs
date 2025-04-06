using UnityEngine;
using System;

namespace SHADERGEAR.OutlineEngine
{
    [Serializable]
    public class OutlineSettings
    {
        [field: SerializeField]
        public OutlineStyle Style { get; set; } = OutlineStyle.Color;

        [field: SerializeField]
        [field: Min(1)]
        public int Width { get; set; } = 1;
        
        [field: SerializeField]
        [field: ColorUsage(showAlpha: true, hdr: true)]
        public Color Color { get; set; } = Color.white;

        [field: SerializeField]
        [field: Range(0f, 1f)]
        public float Softness { get; set; } = 0.05f;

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
            ValidateWidth();
            ValidateSoftness();
        }

        void ValidateWidth()
        {
            Width = Mathf.Max(1, Width);
        }

        void ValidateSoftness()
        {
            Softness = Mathf.Clamp01(Softness);
        }
    }
}