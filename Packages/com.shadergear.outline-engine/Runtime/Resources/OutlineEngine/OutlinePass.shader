Shader "Hidden/SHADERGEAR/OutlineEngine/OutlinePass"
{
    Properties
    {
        _Width("Width", Integer) = 1
        [HDR] _Color("Color", Color) = (1, 1, 1, 1)
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        ZWrite Off
        Cull Off
        Blend SrcAlpha OneMinusSrcAlpha

        Stencil
        {
            Ref 1
            Comp NotEqual
        }
        
        Pass
        {   
            HLSLPROGRAM
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            #pragma vertex Vert
            #pragma fragment frag

            SAMPLER(sampler_BlitTexture);

            CBUFFER_START(UnityPerMaterial)
            int _Width;
            half4 _Color;
            CBUFFER_END

            half4 frag(Varyings IN) : SV_Target
            {
                float2 uv = IN.texcoord;
                float2 pixel = IN.positionCS.xy;

                float2 rg = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_BlitTexture, uv).rg;
                rg *= _ScreenParams.xy;

                float dist = distance(pixel, rg);
                return step(dist, _Width + 0.05) * _Color;
            }
            ENDHLSL
        }
    }
}