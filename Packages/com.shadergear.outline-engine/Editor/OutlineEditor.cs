using UnityEngine;
using UnityEditor;
using System;

namespace SHADERGEAR.OutlineEngine.Editor
{
    [CustomEditor(typeof(OutlineEngine))]
    public class OutlineEditor : UnityEditor.Editor
    {
        [SerializeField] Texture2D outlineIcon, overlayIcon;

        int tab;
        
        static string GetBackingField(string propertyName) => $"<{propertyName}>k__BackingField";

        void DrawProperty(string parentPropertyName, string childPropertyName, GUIContent content = null)
        {
            var parent = serializedObject.FindProperty(GetBackingField(parentPropertyName)); 
            var child = parent.FindPropertyRelative(GetBackingField(childPropertyName)); 

            EditorGUILayout.PropertyField(child, content);
        }

        public override void OnInspectorGUI()
        {
            DrawToolbar();

            switch(tab)
            {
                case 0:
                    DrawRenderingTab();
                    break;
                
                case 1:
                    DrawOutlineTab();
                    break;

                case 2:
                    DrawOverlayTab();
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(tab));
            }
        }

        void DrawToolbar()
        {
            var renderingIcon = EditorGUIUtility.IconContent("d_SceneViewCamera").image;

            var tabs = new GUIContent[]
            {
                new GUIContent("Rendering", renderingIcon),
                new GUIContent("Outline", outlineIcon),
                new GUIContent("Overlay", overlayIcon)
            };

            tab = GUILayout.Toolbar(tab, tabs);
            EditorGUILayout.Separator();
        }

        void DrawRenderingTab()
        {
            var engine = target as OutlineEngine;

            DrawProperty(nameof(engine.Rendering), nameof(engine.Rendering.Targets));

            DrawProperty(nameof(engine.Rendering), nameof(engine.Rendering.Occlusion));
            if (engine.Rendering.Occlusion != RenderingOcclusion.RenderEverything)
            {
                DrawProperty(nameof(engine.Rendering), nameof(engine.Rendering.Occluders));
            }
            
            DrawProperty(nameof(engine.Rendering), nameof(engine.Rendering.Event));
        }

        void DrawOutlineTab()
        {
            var engine = target as OutlineEngine;
            var style = engine.Outline.Style;

            DrawProperty(nameof(engine.Outline), nameof(engine.Outline.Style));

            switch(style)
            {
                case OutlineStyle.None:
                    break;

                case OutlineStyle.Color:
                    DrawProperty(nameof(engine.Outline), nameof(engine.Outline.Width));
                    DrawProperty(nameof(engine.Outline), nameof(engine.Outline.Color));
                    DrawProperty(nameof(engine.Outline), nameof(engine.Outline.Softness));
                    break;

                case OutlineStyle.Texture:
                    DrawProperty(nameof(engine.Outline), nameof(engine.Outline.Width));
                    DrawProperty(nameof(engine.Outline), nameof(engine.Outline.Color));
                    DrawProperty(nameof(engine.Outline), nameof(engine.Outline.Softness));

                    EditorGUILayout.LabelField("Texture", EditorStyles.boldLabel);
                    DrawProperty(nameof(engine.Outline), nameof(engine.Outline.TextureSource), new("Source"));
                    DrawProperty(nameof(engine.Outline), nameof(engine.Outline.TextureScale), new("Scale"));
                    DrawProperty(nameof(engine.Outline), nameof(engine.Outline.TextureOffset), new("Offset"));
                    DrawProperty(nameof(engine.Outline), nameof(engine.Outline.TextureRotation), new("Rotation"));
                    EditorGUILayout.LabelField("Animation", EditorStyles.boldLabel);
                    DrawProperty(nameof(engine.Outline), nameof(engine.Outline.TextureAnimationSpeed), new("Speed"));
                    DrawProperty(nameof(engine.Outline), nameof(engine.Outline.TextureAnimationDirection), new("Direction"));
                    break;
            }
        }

        void DrawOverlayTab()
        {
            var engine = target as OutlineEngine;
            var style = engine.Overlay.Style;

            DrawProperty(nameof(engine.Overlay), nameof(engine.Overlay.Style));

            switch(style)
            {
                case OverlayStyle.None:
                    break;

                case OverlayStyle.Color:
                    DrawProperty(nameof(engine.Overlay), nameof(engine.Overlay.Color));
                    break;

                case OverlayStyle.Texture:
                    DrawProperty(nameof(engine.Overlay), nameof(engine.Overlay.Color));

                    EditorGUILayout.LabelField("Texture", EditorStyles.boldLabel);
                    DrawProperty(nameof(engine.Overlay), nameof(engine.Overlay.TextureSource), new("Source"));
                    DrawProperty(nameof(engine.Overlay), nameof(engine.Overlay.TextureScale), new("Scale"));
                    DrawProperty(nameof(engine.Overlay), nameof(engine.Overlay.TextureOffset), new("Offset"));
                    DrawProperty(nameof(engine.Overlay), nameof(engine.Overlay.TextureRotation), new("Rotation"));
                    EditorGUILayout.LabelField("Animation", EditorStyles.boldLabel);
                    DrawProperty(nameof(engine.Overlay), nameof(engine.Overlay.TextureAnimationSpeed), new("Speed"));
                    DrawProperty(nameof(engine.Overlay), nameof(engine.Overlay.TextureAnimationDirection), new("Direction"));
                    break;
            }
        }
    }
}