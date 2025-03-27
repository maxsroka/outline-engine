Shader "Hidden/SHADERGEAR/OutlineEngine/OutlinePass"
{
    HLSLINCLUDE
    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
    #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

    SAMPLER(sampler_BlitTexture);

    CBUFFER_START(UnityPerMaterial)
    int _Width;
    half4 _Color;
    float _Softness;
    CBUFFER_END

    half4 frag(Varyings IN) : SV_Target
    {
        float2 uv = IN.texcoord;
        float2 pixel = IN.positionCS.xy;

        float2 rg = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_BlitTexture, uv).rg;
        rg *= _ScreenParams.xy;

        float dist = distance(pixel, rg);

        half4 color = _Color;
        
        if (_Softness > 0)
        {
            color.a *= smoothstep(_Width,  (1 - _Softness) * _Width, dist);
        }

        color *= step(dist, _Width + 0.05);
        
        return color;
    }
    ENDHLSL
    Properties
    {
        _Width("Width", Integer) = 1
        [HDR] _Color("Color", Color) = (1, 1, 1, 1)
        _Softness("Softness", float) = 0.0
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        ZWrite Off
        Cull Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            Name "RenderEverything"

            Stencil
            {
                Ref 0
                Comp Equal
            }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment frag
            ENDHLSL
        }

        Pass
        {
            Name "RenderNotOccluded"

            Stencil
            {
                Ref 1
                Comp NotEqual
            }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment frag
            ENDHLSL
        }

        Pass
        {
            Name "RenderOccluded"

            Stencil
            {
                Ref 1
                Comp NotEqual
            }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment frag
            ENDHLSL
        }
    }
}