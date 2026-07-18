Shader "Custom/IceFrozenEffect" {
	Properties {
		_MainTex ("Sprite Texture", 2D) = "white" {}
		_Color ("Tint Color", Vector) = (0.7,0.9,1,0.85)
		_IceColor ("Ice Color", Vector) = (0.55,0.8,1,0.7)
		[Header(Frost Effect)] [Space(5)] _FrostAmount ("Frost Amount", Range(0, 1)) = 0.5
		_FrostScale ("Frost Scale", Range(1, 20)) = 8
		_FrostSpeed ("Frost Speed", Range(0, 3)) = 0.5
		[Header(Gloss Shine)] [Space(5)] _GlossIntensity ("Gloss Intensity", Range(0, 2)) = 0.8
		_GlossPower ("Gloss Power", Range(1, 20)) = 6
		_SparkleSpeed ("Sparkle Speed", Range(0, 8)) = 3
		_SparkleIntensity ("Sparkle Intensity", Range(0, 1)) = 0.5
		[Header(Rim Light)] [Space(5)] _RimColor ("Rim Color", Vector) = (0.8,0.95,1,1)
		_RimPower ("Rim Power", Range(1, 10)) = 3
		_RimIntensity ("Rim Intensity", Range(0, 2)) = 1.2
		[Header(Ice Layers)] [Space(5)] _Layer1Intensity ("Layer 1 Intensity", Range(0, 1)) = 0.3
		_Layer2Intensity ("Layer 2 Intensity", Range(0, 1)) = 0.2
		_LayerSpeed ("Layer Speed", Range(0, 2)) = 0.3
		[Header(Refraction)] [Space(5)] _RefractionAmount ("Refraction Amount", Range(0, 0.1)) = 0.02
		[Header(Hit Flash)] [Space(5)] _Brightness ("Brightness", Range(1, 4)) = 1
	}
	//DummyShaderTextExporter
	SubShader{
		Tags { "RenderType"="Opaque" }
		LOD 200

		Pass
		{
			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			float4x4 unity_ObjectToWorld;
			float4x4 unity_MatrixVP;
			float4 _MainTex_ST;

			struct Vertex_Stage_Input
			{
				float4 pos : POSITION;
				float2 uv : TEXCOORD0;
			};

			struct Vertex_Stage_Output
			{
				float2 uv : TEXCOORD0;
				float4 pos : SV_POSITION;
			};

			Vertex_Stage_Output vert(Vertex_Stage_Input input)
			{
				Vertex_Stage_Output output;
				output.uv = (input.uv.xy * _MainTex_ST.xy) + _MainTex_ST.zw;
				output.pos = mul(unity_MatrixVP, mul(unity_ObjectToWorld, input.pos));
				return output;
			}

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;
			float4 _Color;

			struct Fragment_Stage_Input
			{
				float2 uv : TEXCOORD0;
			};

			float4 frag(Fragment_Stage_Input input) : SV_TARGET
			{
				return _MainTex.Sample(sampler_MainTex, input.uv.xy) * _Color;
			}

			ENDHLSL
		}
	}
}