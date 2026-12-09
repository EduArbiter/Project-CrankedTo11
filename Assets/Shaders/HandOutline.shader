Shader "Custom/HandOutline"
{
    Properties
    {
        [HDR] _OutlineColor ("Outline Color", Color) = (1,1,0,1)
        _OutlineWidth ("Outline Width", Range(0, 0.1)) = 0.02
        [Toggle] _OutlineEnabled ("Outline Enabled", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Opaque"
            "Queue" = "Geometry+1"
        }

        Pass
        {
            Cull Front
            ZWrite On
            ZTest LEqual

            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _OutlineColor;
                float _OutlineWidth;
                float _OutlineEnabled;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;

                float3 position = input.positionOS.xyz;

                position += normalize(input.normalOS) * _OutlineWidth;

                output.positionCS = TransformObjectToHClip(position);

                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                // if clip is negative = dicard, if positive = render
                clip(_OutlineEnabled - 0.5);
                return _OutlineColor;
            }

            ENDHLSL
        }
    }
}