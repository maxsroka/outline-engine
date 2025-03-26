using UnityEngine;
using UnityEditor;

namespace SHADERGEAR.OutlineEngine.Editor
{
    [CustomEditor(typeof(OutlineEngine))]
    public class OutlineEditor : UnityEditor.Editor
    {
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
            DrawField("width");
            DrawProperty("Color");
            DrawProperty("Layers");
            DrawProperty("Occlusion");

            var occlusion = (RenderingOcclusion)GetProperty("Occlusion").enumValueIndex;
            if (occlusion == RenderingOcclusion.RenderNotOccluded || occlusion == RenderingOcclusion.RenderOccluded)
            {
                DrawProperty("OcclusionLayers");
            }

            DrawProperty("Event");
        }
    }
}