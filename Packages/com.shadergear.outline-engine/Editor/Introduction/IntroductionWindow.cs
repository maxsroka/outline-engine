using UnityEngine;
using UnityEditor;
using UnityEngine.UIElements;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements.Experimental;
using System.Reflection;
using UnityEngine.Rendering;

public class IntroductionWindow : EditorWindow
{
    [SerializeField] VisualTreeAsset visualTreeAsset;

    [MenuItem("Window/Rendering/Outline Engine/Introduction")]
    public static void ShowEditorWindow()
    {
        var window = GetWindow<IntroductionWindow>();
        window.minSize = new Vector2(250, 400);
        window.maxSize = new Vector2(400, 400);
        window.titleContent = new GUIContent("Welcome to Outline Engine");
    }

    public void CreateGUI()
    {
        var root = rootVisualElement;

        var tree = visualTreeAsset.Instantiate();
        root.Add(tree);

        root.RegisterCallback<PointerDownLinkTagEvent>(ev =>
        {
            switch (ev.linkID)
            {
                case "renderer-asset":
                    SelectRendererAsset();
                    break;
            }
        });

        root.RegisterCallback<PointerOverLinkTagEvent>(ev =>
        {
            (ev.target as Label).AddToClassList("hover");
        });

        root.RegisterCallback<PointerOutLinkTagEvent>(ev =>
        {
            (ev.target as Label).RemoveFromClassList("hover");
        });
    }

    void SelectRendererAsset()
    {
        var renderPipeline = (UniversalRenderPipelineAsset)GraphicsSettings.currentRenderPipeline;
        if (!renderPipeline)
        {
            Debug.LogWarning("(Outline Engine Introduction) Cannot select the current renderer asset, because there is no render pipeline asset set.");
            return;
        }

        var index = GetDefaultRendererIndex(renderPipeline);
        var renderer = renderPipeline.rendererDataList[index];
        if (!renderer)
        {
            Debug.LogWarning("(Outline Engine Introduction) Cannot select the current renderer asset, because there is no renderer assigned in the render pipeline asset.");
            return;
        }

        AssetDatabase.OpenAsset(renderer);
        EditorGUIUtility.PingObject(renderer);
    }

    static int GetDefaultRendererIndex(UniversalRenderPipelineAsset renderPipeline)
    {
        var field = typeof(UniversalRenderPipelineAsset).GetField("m_DefaultRendererIndex", BindingFlags.NonPublic | BindingFlags.Instance);
        if (field == null) return 0;

        var value = (int)field.GetValue(renderPipeline);
        return value;
    }
}