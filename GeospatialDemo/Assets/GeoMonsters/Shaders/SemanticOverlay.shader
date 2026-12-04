// Colours the ARCore Scene Semantics label image (one byte per pixel = SemanticLabel) for a full-screen RawImage.
// The UVs go through the same display transform ARCore uses for the camera background,
// so the overlay lines up with the camera image in any screen orientation.
Shader "GeoMonsters/SemanticOverlay"
{
    Properties
    {
        _MainTex ("Labels (R8)", 2D) = "black" {}
        _Alpha ("Alpha", Range(0, 1)) = 0.55
        _FlipY ("Flip Y", Float) = 0
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Cull Off
        ZWrite Off
        ZTest Always
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4x4 _DisplayTransform;
            float _Alpha;
            float _FlipY;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            // Same order as Google.XR.ARCoreExtensions.SemanticLabel
            static const float4 LabelColors[12] =
            {
                float4(0, 0, 0, 0),             // Unlabeled
                float4(0.49, 0.78, 1.0, 1),     // Sky
                float4(1.0, 0.54, 0.24, 1),     // Building
                float4(0.24, 0.75, 0.29, 1),    // Tree
                float4(0.63, 0.63, 0.63, 1),    // Road
                float4(0.91, 0.82, 0.48, 1),    // Sidewalk
                float4(0.55, 0.35, 0.17, 1),    // Terrain
                float4(0.78, 0.49, 1.0, 1),     // Structure
                float4(1.0, 0.92, 0.23, 1),     // Object
                float4(1.0, 0.24, 0.24, 1),     // Vehicle
                float4(1.0, 0.44, 0.85, 1),     // Person
                float4(0.12, 0.36, 1.0, 1)      // Water
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                // Row-major on mobile, like ARCoreBackground.shader
                o.uv = mul(float4(v.uv.x, v.uv.y, 1.0, 0.0), _DisplayTransform).xy;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 uv = i.uv;
                if (_FlipY > 0.5) uv.y = 1.0 - uv.y;
                int label = clamp((int)round(tex2D(_MainTex, uv).r * 255.0), 0, 11);
                float4 color = LabelColors[label];
                color.a *= _Alpha;
                return color;
            }
            ENDCG
        }
    }
}
