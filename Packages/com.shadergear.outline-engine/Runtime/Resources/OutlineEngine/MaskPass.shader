Shader "Hidden/SHADERGEAR/OutlineEngine/MaskPass"
{
    HLSLINCLUDE
    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

    struct Attributes
    {
        float4 positionOS : POSITION;
    };
    
    struct Varyings
    {
        float4 positionCS : SV_POSITION;
    };
    
    Varyings vert(Attributes IN)
    {
        Varyings OUT;
        OUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz);
        return OUT;
    }
    
    float4 frag(Varyings IN) : SV_Target
    {
        float2 uv = IN.positionCS.xy / _ScreenParams.xy;
        return float4(uv, 0, 0);
    }
    ENDHLSL

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        
        Pass 
        {
            Name "RenderEverything"
            ZTest Always
            
            Stencil
            {
                Ref 1
                Comp Always
                Pass Replace
            }
            
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            ENDHLSL
        }
        
        Pass 
        { 
            Name "RenderNotOccluded"
            ZTest LEqual
            
            Stencil
            {
                Ref 1
                Comp Always
                Pass Replace
            }
            
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            ENDHLSL
        }
        
        Pass 
        { 
            Name "RenderOccluded"
            ZTest Greater

            Stencil
            {
                Ref 0
                Comp Always
                Pass Replace
            }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            ENDHLSL
        }
    }

}