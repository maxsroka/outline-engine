using UnityEngine;
using UnityEngine.Rendering;

public class AutoRP : MonoBehaviour
{
    [SerializeField] RenderPipelineAsset renderPipelineAsset;
    RenderPipelineAsset previousRenderpipelineAsset;

    void OnEnable()
    {
        previousRenderpipelineAsset = GraphicsSettings.defaultRenderPipeline;
        GraphicsSettings.defaultRenderPipeline = renderPipelineAsset;
    }

    void OnDisable()
    {
        GraphicsSettings.defaultRenderPipeline = previousRenderpipelineAsset;
    }
}
