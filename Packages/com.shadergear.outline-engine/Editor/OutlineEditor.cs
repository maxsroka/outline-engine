using UnityEngine;
using UnityEditor;

namespace SHADERGEAR.OutlineEngine.Editor
{
    [CustomEditor(typeof(OutlineEngine))]
    public class OutlineEditor : UnityEditor.Editor
    {
        bool occlusionFoldout;
        bool textureFoldout;
        
        static string GetBackingField(string propertyName) => $"<{propertyName}>k__BackingField";

        SerializedProperty GetField(string fieldName)
        {
            return serializedObject.FindProperty(fieldName);
        }

        SerializedProperty GetProperty(string propertyName)
        {
            return GetField(GetBackingField(propertyName));
        }

        void DrawField(string fieldName)
        {
            EditorGUILayout.PropertyField(GetField(fieldName));
        }

        void DrawProperty(string propertyName)
        {
            EditorGUILayout.PropertyField(GetProperty(propertyName));
        }

        public override void OnInspectorGUI()
        {
            var engine = target as OutlineEngine;

            EditorGUILayout.Separator();
            DrawField("width");
            DrawProperty("Color");
            DrawProperty("Layers");
            DrawProperty("Softness");
            DrawProperty("Event");

            occlusionFoldout = EditorGUILayout.Foldout(occlusionFoldout, "Occlusion");
            if (occlusionFoldout)
            {
                DrawProperty("Occlusion");

                EditorGUI.BeginDisabledGroup(!engine.UsesOcclusionPass);

                DrawProperty("OcclusionLayers");

                EditorGUI.EndDisabledGroup();
            }
            
            textureFoldout = EditorGUILayout.Foldout(textureFoldout, "Texture");
            if (textureFoldout)
            {
                DrawProperty("TextureSource");
                
                EditorGUI.BeginDisabledGroup(engine.TextureSource == null);
                
                DrawProperty("TextureScale");
                DrawProperty("TextureOffset");
                DrawProperty("TextureRotation");
                DrawProperty("TextureAnimationSpeed");
                DrawProperty("TextureAnimationDirection");
                
                EditorGUI.EndDisabledGroup();
            }
        }
    }
}