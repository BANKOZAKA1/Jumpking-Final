Shader "JumpKing/PixelWorldTile"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _PatternTex ("Pixel Pattern", 2D) = "white" {}
        _TilesPerUnit ("Tiles Per World Unit", Float) = 0.5
        _TopEdgeColor ("Top Edge", Color) = (0.78, 0.42, 0.20, 1)
        _BottomEdgeColor ("Bottom Edge", Color) = (0.16, 0.055, 0.035, 1)
        _EdgeWorldSize ("Edge Size In World Units", Float) = 0.07
        [PerRendererData] _RendererColor ("Renderer Color", Color) = (1,1,1,1)
        [PerRendererData] _Flip ("Flip", Vector) = (1,1,1,1)
        [PerRendererData] _PlatformWorldSize ("Platform World Size", Vector) = (1,1,0,0)
        [PerRendererData] _PlatformWorldU ("Platform World U", Vector) = (1,0,0,0)
        [PerRendererData] _PlatformWorldV ("Platform World V", Vector) = (0,1,0,0)
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            Tags { "LightMode" = "SRPDefaultUnlit" }

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 spriteUV : TEXCOORD0;
                float2 patternUV : TEXCOORD1;
                float2 worldSize : TEXCOORD2;
                float2 worldUV : TEXCOORD3;
            };

            sampler2D _MainTex;
            sampler2D _PatternTex;
            float _TilesPerUnit;
            fixed4 _RendererColor;
            fixed4 _TopEdgeColor;
            fixed4 _BottomEdgeColor;
            float _EdgeWorldSize;
            float4 _PlatformWorldSize;
            float4 _PlatformWorldU;
            float4 _PlatformWorldV;

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.color = v.color * _RendererColor;
                o.spriteUV = v.uv;

                // SpriteRenderer batching can bake scale into geometry, so
                // unity_ObjectToWorld is not a reliable per-instance size.
                // PlatformTextureFit supplies exact renderer bounds and a
                // normalized world-oriented UV transform for every instance.
                float2 worldUV = float2(
                    dot(v.uv, _PlatformWorldU.xy)
                        + _PlatformWorldU.z,
                    dot(v.uv, _PlatformWorldV.xy)
                        + _PlatformWorldV.z);
                float2 worldSize = max(
                    _PlatformWorldSize.xy,
                    float2(0.0001, 0.0001));

                // Use whole tile counts so arbitrary hand-scaled platforms
                // always start and finish at a clean seam. Horizontal bricks
                // are two world units wide and one world unit tall.
                float2 tileCount = max(
                    floor(worldSize * float2(
                        _TilesPerUnit,
                        _TilesPerUnit * 2.0) + 0.5),
                    float2(1.0, 1.0));

                o.worldSize = worldSize;
                o.worldUV = worldUV;
                o.patternUV = worldUV * tileCount;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 sprite = tex2D(_MainTex, i.spriteUV);
                float edgeUV = min(_EdgeWorldSize / i.worldSize.y, 0.22);
                float horizontalAspect =
                    i.worldSize.x / max(i.worldSize.y, 0.0001);
                float verticalAspect =
                    i.worldSize.y / max(i.worldSize.x, 0.0001);

                fixed4 color;

                if (horizontalAspect >= 4.0)
                {
                    // Very thin floors read better as deliberate pixel beams
                    // than as a vertically crushed four-course brick wall.
                    color = fixed4(
                        0.34, 0.115, 0.070, 1.0) * i.color;

                    float joint = min(
                        frac(i.patternUV.x),
                        1.0 - frac(i.patternUV.x));
                    if (joint < 0.035)
                        color.rgb = _BottomEdgeColor.rgb;
                    else if (i.worldUV.y >= 1.0 - edgeUV)
                        color.rgb = _TopEdgeColor.rgb;
                    else if (i.worldUV.y <= edgeUV)
                        color.rgb = _BottomEdgeColor.rgb;
                    else
                        color.rgb *= 1.04;

                    float nailX = abs(
                        frac(i.patternUV.x) - 0.50);
                    float nailY = abs(i.worldUV.y - 0.52);
                    if (nailX < 0.025 && nailY < 0.075)
                        color.rgb = fixed3(0.76, 0.34, 0.15);
                }
                else if (verticalAspect >= 4.0)
                {
                    // Tall narrow pieces become upright masonry pillars with
                    // readable horizontal courses and consistent left/right
                    // edges, regardless of prefab rotation.
                    fixed4 pillar = tex2D(
                        _PatternTex,
                        float2(0.43, i.patternUV.y));
                    color = pillar * i.color;
                    color.rgb = lerp(
                        color.rgb,
                        fixed3(0.26, 0.075, 0.052),
                        0.22);

                    float sideEdge = min(
                        _EdgeWorldSize / i.worldSize.x,
                        0.22);
                    float joint = min(
                        frac(i.patternUV.y),
                        1.0 - frac(i.patternUV.y));
                    if (joint < 0.035)
                        color.rgb = _BottomEdgeColor.rgb;
                    else if (i.worldUV.x <= sideEdge)
                        color.rgb = _TopEdgeColor.rgb;
                    else if (i.worldUV.x >= 1.0 - sideEdge)
                        color.rgb = _BottomEdgeColor.rgb;
                }
                else
                {
                    fixed4 pattern = tex2D(
                        _PatternTex,
                        i.patternUV);
                    color = pattern * i.color;

                    if (i.worldUV.y >= 1.0 - edgeUV)
                        color.rgb = _TopEdgeColor.rgb;
                    else if (i.worldUV.y <= edgeUV)
                        color.rgb = _BottomEdgeColor.rgb;
                }

                color.a *= sprite.a;
                return color;
            }
            ENDCG
        }
    }
}
