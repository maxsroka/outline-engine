using UnityEngine;
using System;
using UnityEngine.Serialization;

namespace SHADERGEAR.OutlineEngine
{
    /// <summary>
    /// Contains all settings found in the outline tab.
    /// </summary>
    [Serializable]
    public class OutlineSettings
    {
        internal delegate void OutlineSettingChangedDelegate();

        /// <summary>
        /// Whether to render the outline using a color, a texture or not at all.
        /// </summary>
        [field: SerializeField]
        [field: Tooltip("Whether to render the outline using a color, a texture or not at all.")]
        public OutlineStyle Style { get; set; } = OutlineStyle.Color;

        [SerializeField]
        [Min(1)]
        [Tooltip("The outline's width in pixels.")]
        [FormerlySerializedAs("<Width>k__BackingField")]
        int width = 1;

        internal event OutlineSettingChangedDelegate WidthChanged;
        
        /// <summary>
        /// The outline's width in pixels.
        /// </summary>
        public int Width
        {
            get
            {
                return width;
            }
            set
            {
                width = Mathf.Max(1, value);
                WidthChanged?.Invoke();
            }
        }

        [SerializeField]
        [ColorUsage(showAlpha: true, hdr: true)]
        [Tooltip("The outline's color.")]
        [FormerlySerializedAs("<Color>k__BackingField")]
        Color color = Color.white;

        internal event OutlineSettingChangedDelegate ColorChanged;

        /// <summary>
        /// The outline's color.
        /// </summary>
        public Color Color
        {
            get
            {
                return color;
            }
            set
            {
                color = value;
                ColorChanged?.Invoke();
            }
        }

        internal event OutlineSettingChangedDelegate SoftnessChanged;

        [SerializeField]
        [Range(0f, 1f)]
        [Tooltip("The outline's softness.")]
        [FormerlySerializedAs("<Softness>k__BackingField")]
        float softness = 0.05f;

        /// <summary>
        /// The outline's softness.
        /// </summary>
        public float Softness
        {
            get
            {
                return softness;
            }
            set
            {
                softness = Mathf.Clamp01(value);
                SoftnessChanged?.Invoke();
            }
        }

        /// <summary>
        /// The outline's texture.
        /// </summary>
        [field: SerializeField]
        [field: Tooltip("The outline's texture.")]
        public Texture2D TextureSource { get; set; } = null;

        /// <summary>
        /// The scale of the outline's texture.
        /// </summary>
        [field: SerializeField]
        [field: Tooltip("The scale of the outline's texture.")]
        public Vector2 TextureScale { get; set; } = Vector2.one;

        /// <summary>
        /// The offset of the outline's texture.
        /// </summary>
        [field: SerializeField]
        [field: Tooltip("The offset of the outline's texture.")]
        public Vector2 TextureOffset { get; set; } = Vector2.zero;

        /// <summary>
        /// The rotation of the outline's texture.
        /// </summary>
        [field: SerializeField]
        [field: Tooltip("The rotation of the outline's texture.")]
        public float TextureRotation { get; set; } = 0f;

        /// <summary>
        /// The speed of the outline's texture animation.
        /// </summary>
        [field: SerializeField]
        [field: Tooltip("The speed of the outline's texture animation.")]
        public float TextureAnimationSpeed { get; set; } = 0f;

        /// <summary>
        /// The direction of the outline's texture animation in degrees.
        /// </summary>
        [field: SerializeField]
        [field: Tooltip("The direction of the outline's texture animation in degrees.")]
        public float TextureAnimationDirection { get; set; } = 0f;
    }
}