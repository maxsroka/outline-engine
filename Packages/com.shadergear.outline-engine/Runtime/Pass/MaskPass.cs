using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Experimental.Rendering;
using System.Collections.Generic;

namespace SHADERGEAR.OutlineEngine
{
    internal class MaskPass : ScriptableRenderPass, IDisposable
    {
        Material[] materials;
        RenderingLayerMask renderingLayerMask;
        RenderingOcclusion occlusion;
        Texture2D cutoutTexture;
        RTHandle cutoutHandle;
        bool cutout;
        HashSet<OutlineRenderer> renderers;

        public MaskPass(RenderPassEvent renderPassEvent, RenderingLayerMask renderingLayerMask, RenderingOcclusion occlusion,
            bool cutout, Texture2D cutoutTexture, float cutoutThreshold, CutoutChannel cutoutChannel, HashSet<OutlineRenderer> renderers)
        {
            this.renderPassEvent = renderPassEvent;
            this.renderingLayerMask = renderingLayerMask;
            this.occlusion = occlusion;
            this.cutout = cutout;
            this.cutoutTexture = cutoutTexture;

            var shader = Resources.Load<Shader>("OutlineEngine/MaskPass");

            materials = new Material[renderers.Count];
            int id = 0;
            foreach (var renderer in renderers)
            {
                var material = CoreUtils.CreateEngineMaterial(shader);
                if (cutout && cutoutTexture != null)
                {
                    cutoutHandle = RTHandles.Alloc(cutoutTexture);
                    material.SetKeyword(new LocalKeyword(shader, "USE_CUTOUT"), true);
                    material.SetTexture("_CutoutTexture", cutoutTexture);
                    material.SetFloat("_CutoutThreshold", cutoutThreshold);
                    material.SetInteger("_CutoutChannel", (int)cutoutChannel);
                }

                renderer.Id = id;
                materials[id] = material;
                material.SetInteger("_RendererId", id);
                id += 1;
            }

            this.renderers = renderers;
        }

        public void Dispose()
        {
            foreach (var material in materials)
            {
                CoreUtils.Destroy(material);
            }

            cutoutHandle?.Release();
        }

        class PassData
        {
            public RendererListHandle rendererList;
            public Material[] materials;
            public HashSet<OutlineRenderer> renderers;
        }

        static readonly List<ShaderTagId> shaderTagIds = new()
        {
            new ShaderTagId("UniversalForward"),
            new ShaderTagId("UniversalForwardOnly"),
            new ShaderTagId("SRPDefaultUnlit"),
            new ShaderTagId("Universal2D")
        };

        public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
        {
            using (var builder = renderGraph.AddRasterRenderPass<PassData>("Mask (Outline Engine)", out var passData))
            {
                // get frame data
                var resourceData = frameData.Get<UniversalResourceData>();
                var cameraData = frameData.Get<UniversalCameraData>();
                var renderingData = frameData.Get<UniversalRenderingData>();
                var lightData = frameData.Get<UniversalLightData>();

                // create destination texture
                var textureDescription = renderGraph.GetTextureDesc(resourceData.activeColorTexture);
                textureDescription.name = "_OutlineEngineTextureA";
                textureDescription.format = SystemInfo.GetCompatibleFormat(GraphicsFormat.R16G16B16_SNorm, GraphicsFormatUsage.Render);
                textureDescription.clearColor = new Color(-1, -1, 0, 0);
                var textureA = renderGraph.CreateTexture(textureDescription);

                // create context data
                var outlineData = frameData.GetOrCreate<OutlineData>();
                outlineData.texture = textureA;

                passData.materials = materials;
                passData.renderers = renderers;

                // set up cutout
                if (cutout && cutoutTexture != null)
                {
                    var textureHandle = renderGraph.ImportTexture(cutoutHandle);
                    builder.UseTexture(textureHandle);
                }

                // set up render targets
                builder.SetRenderAttachment(textureA, 0);
                builder.SetRenderAttachmentDepth(resourceData.activeDepthTexture);

                // set up render function
                builder.SetRenderFunc<PassData>((passData, context) => ExecutePass(passData, context));
            }
        }

        static void ExecutePass(PassData passData, RasterGraphContext context)
        {
            foreach (var renderer in passData.renderers)
            {
                context.cmd.DrawRenderer(renderer.MeshRenderer, passData.materials[renderer.Id]);
            }
        }
    }
}
