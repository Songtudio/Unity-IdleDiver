Shader "GameChangers/Swim Sprite" {
    Properties {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        [HideInInspector] _SwimBounds ("Bounds", Vector) = (0,0,1,1)
        [HideInInspector] _SwimMotion ("Motion", Vector) = (0,0,0,0)
    }

    SubShader {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "DisableBatching" = "True" }
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass {
            HLSLPROGRAM
            #pragma vertex SwimVertex
            #pragma fragment SwimFragment
            #pragma multi_compile_instancing
            #pragma multi_compile _ DEBUG_DISPLAY
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"

            struct Attributes {
                COMMON_2D_INPUTS
                half4 color : COLOR;
            };

            struct Varyings {
                COMMON_2D_OUTPUTS
                half4 color : COLOR;
            };

            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/2DCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _SwimBounds;
                float4 _SwimMotion;
            CBUFFER_END

            Varyings SwimVertex(Attributes input) {
                float2 location = (input.positionOS.xy - _SwimBounds.xy) / _SwimBounds.zw;
                float phase = _Time.y * _SwimMotion.x * TWO_PI + _SwimMotion.y;
                float2 offset;

                if (_SwimMotion.w > 0.5) {
                    // Weight the flippers separately and fade the kick out by the hips.
                    float left = smoothstep(0.15, 0.27, location.x) * (1 - smoothstep(0.42, 0.51, location.x));
                    float right = smoothstep(0.45, 0.56, location.x) * (1 - smoothstep(0.75, 0.84, location.x));
                    float feet = 1 - smoothstep(0.12, 0.30, location.y);
                    offset = float2(sin(phase), 0.48 * sin(phase + 0.6)) * (left - right) * feet;
                } else {
                    // The head leads while the wave travels toward the tail.
                    float tail = 1 - smoothstep(0.10, 0.75, location.x);
                    float wave = phase + location.x * 5;
                    offset = float2(0.18 * cos(2 * wave), sin(wave)) * tail;
                }

                input.positionOS.xy += offset * _SwimMotion.z * _SwimBounds.zw;
                SetUpSpriteInstanceProperties();
                input.positionOS = UnityFlipSprite(input.positionOS, unity_SpriteProps.xy);
                Varyings output = CommonUnlitVertex(input);
                output.color = input.color * unity_SpriteColor;
                return output;
            }

            half4 SwimFragment(Varyings input) : SV_Target {
                return CommonUnlitFragment(input, input.color);
            }
            ENDHLSL
        }
    }
}
