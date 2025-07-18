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
        internal delegate void OutlineChanged();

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

        internal event OutlineChanged WidthChanged;
        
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

        internal event OutlineChanged ColorChanged;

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

        internal event OutlineChanged SoftnessChanged;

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

        internal event OutlineChanged TextureChanged;

        [SerializeField]
        [Tooltip("The outline's texture.")]
        [FormerlySerializedAs("<TextureSource>k__BackingField")]
        Texture2D textureSource = null;

        /// <summary>
        /// The outline's texture.
        /// </summary>
        public Texture2D TextureSource
        {
            get
            {
                return textureSource;
            }
            set
            {
                textureSource = value;
                TextureChanged?.Invoke();
            }
        }

        [SerializeField]
        [Tooltip("The scale of the outline's texture.")]
        [FormerlySerializedAs("<TextureScale>k__BackingField")]
        Vector2 textureScale = Vector2.one;

        /// <summary>
        /// The scale of the outline's texture.
        /// </summary>
        public Vector2 TextureScale
        {
            get
            {
                return textureScale;
            }
            set
            {
                textureScale = value;
                TextureChanged?.Invoke();
            }
        }

        [SerializeField]
        [Tooltip("The offset of the outline's texture.")]
        [FormerlySerializedAs("<TextureOffset>k__BackingField")]
        Vector2 textureOffset = Vector2.zero;

        /// <summary>
        /// The offset of the outline's texture.
        /// </summary>
        public Vector2 TextureOffset
        {
            get
            {
                return textureOffset;
            }
            set
            {
                textureOffset = value;
                TextureChanged?.Invoke();
            }
        }

        [SerializeField]
        [Tooltip("The rotation of the outline's texture.")]
        [FormerlySerializedAs("<TextureRotation>k__BackingField")]
        float textureRotation = 0f;

        /// <summary>
        /// The rotation of the outline's texture.
        /// </summary>
        public float TextureRotation
        {
            get
            {
                return textureRotation;
            }
            set
            {
                textureRotation = value;
                TextureChanged?.Invoke();
            }
        }

        [SerializeField]
        [Tooltip("The speed of the outline's texture animation.")]
        [FormerlySerializedAs("<TextureAnimationSpeed>k__BackingField")]
        float textureAnimationSpeed = 0f;

        /// <summary>
        /// The speed of the outline's texture animation.
        /// </summary>
        public float TextureAnimationSpeed
        {
            get
            {
                return textureAnimationSpeed;
            }
            set
            {
                textureAnimationSpeed = value;
                TextureChanged?.Invoke();
            }
        }

        [SerializeField]
        [Tooltip("The direction of the outline's texture animation in degrees.")]
        [FormerlySerializedAs("<TextureAnimationDirection>k__BackingField")]
        float textureAnimationDirection = 0f;

        /// <summary>
        /// The direction of the outline's texture animation in degrees.
        /// </summary>
        public float TextureAnimationDirection
        {
            get
            {
                return textureAnimationDirection;
            }
            set
            {
                textureAnimationDirection = value;
                TextureChanged?.Invoke();
            }
        }
    }
}