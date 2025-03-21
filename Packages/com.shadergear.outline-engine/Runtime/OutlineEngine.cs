using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace SHADERGEAR.OutlineEngine
{
    public class OutlineEngine : ScriptableRendererFeature
    {
        public override void Create()
        {
            Debug.Log("create");
        }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            Debug.Log("add render passes");
        }

        protected override void Dispose(bool disposing)
        {
            Debug.Log("dispose");
        }
    }
}