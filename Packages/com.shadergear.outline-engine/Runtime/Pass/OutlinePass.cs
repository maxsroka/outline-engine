using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;
using System;

namespace SHADERGEAR.OutlineEngine
{
    internal class OutlinePass : ScriptableRenderPass, IDisposable
    {
        Material material;
        
        public OutlinePass(RenderPassEvent renderPassEvent, int width, Color color, float softness, 
            Texture2D textureSource, Vector2 textureScale, Vector2 textureOffset, float textureRotation, 
            float textureAnimationSpeed, float textureAnimationDirection)
        {
            this.renderPassEvent = renderPassEvent;

            var shader = Resources.Load<Shader>("OutlineEngine/OutlinePass");
            material = CoreUtils.CreateEngineMaterial(shader);
            material.SetInteger("_Width", width);
            material.SetColor("_Color", color);

            softness = width > 1 ? softness : 0;
            material.SetFloat("_Softness", softness);

            if (textureSource != null)
            {
                material.SetKeyword(new LocalKeyword(shader, "USE_TEXTURE"), true);
                material.SetTexture("_TextureSource", textureSource);
                material.SetTextureScale("_TextureSource", textureScale);
                material.SetTextureOffset("_TextureSource", textureOffset);
                material.SetFloat("_TextureRotation", textureRotation);
                material.SetFloat("_TextureAnimationSpeed", textureAnimationSpeed);
                material.SetFloat("_TextureAnimationDirection", textureAnimationDirection);
            }
        }

        public void Dispose()
        {
            CoreUtils.Destroy(material);
        }

        class PassData
        {
            public TextureHandle source;
            public Material material;
        }

        public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
        {
            using (var builder = renderGraph.AddRasterRenderPass<PassData>("Outline (Outline Engine)", out var passData))
            {
                // get source texture
                var outlineData = frameData.Get<OutlineData>();
                var source = outlineData.texture;

                // get destination texture
                var resourceData = frameData.Get<UniversalResourceData>();
                var destination = resourceData.activeColorTexture;

                // set up pass data
                passData.source = source;
                passData.material = material;

                // set up source texture
                builder.UseTexture(source);

                // set up depth texture (read-only)
                builder.SetRenderAttachmentDepth(resourceData.activeDepthTexture, AccessFlags.Read);
                
                // set up render target
                builder.SetRenderAttachment(destination, 0);                

                // set up render function
                builder.SetRenderFunc<PassData>((passData, context) => ExecutePass(passData, context));
            }
        }

        static void ExecutePass(PassData passData, RasterGraphContext context)
        {
            Blitter.BlitTexture(context.cmd, passData.source, new Vector4(1f, 1f, 0f, 0f), passData.material, 0);
        }
    }
}