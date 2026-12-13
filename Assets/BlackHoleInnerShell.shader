Shader "BH-VR/Black Hole Inner Shell"
{
    Properties
    {
        [MainColor] _BaseColor("BH Color", Color) = (0.08, 0.08, 0.09, 1)
        _GridTint("Grid Tint", Color) = (0.30, 0.68, 0.39, 1)
        _GridOpacity("Grid Opacity", Range(0, 1)) = 0.6
        _GridLineWidth("Grid Line Width", Range(0.005, 0.15)) = 0.025
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }

        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Front
            ZWrite Off
            ZTest LEqual
            Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex ShellVertex
            #pragma fragment ShellFragment
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half4 _GridTint;
                half _GridOpacity;
                float _GridLineWidth;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionOS : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings ShellVertex(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.positionOS = input.positionOS.xyz;
                if (output.positionCS.w > 0.0)
                {
                    float farDepth = UNITY_RAW_FAR_CLIP_VALUE * output.positionCS.w;
                    #if UNITY_REVERSED_Z
                        output.positionCS.z = max(output.positionCS.z, farDepth);
                    #else
                        output.positionCS.z = min(output.positionCS.z, farDepth);
                    #endif
                }
                return output;
            }

            float GridLine(float distanceToLine)
            {
                float antialiasWidth = clamp(fwidth(distanceToLine), 0.001, 0.08);
                return 1.0 - smoothstep(_GridLineWidth, _GridLineWidth + antialiasWidth, distanceToLine);
            }

            half4 ShellFragment(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float3 direction = normalize(input.positionOS);
                float horizontalRadius = length(direction.xz);
                float latitude = atan2(direction.y, horizontalRadius);
                float longitude = horizontalRadius > 0.000001 ? atan2(direction.z, direction.x) : 0.0;
                float parallels = GridLine(abs(sin(6.0 * latitude)));
                float meridians = GridLine(abs(sin(6.0 * longitude)) * horizontalRadius)
                    * smoothstep(0.03, 0.12, horizontalRadius);
                half opacity = saturate(max(parallels, meridians) * _GridOpacity);
                half3 tint = lerp(_GridTint.rgb, _BaseColor.rgb, 0.10h);
                return half4(tint, opacity);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
