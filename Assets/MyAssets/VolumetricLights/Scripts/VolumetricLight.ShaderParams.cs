using UnityEngine;

namespace VolumetricLights {

    public partial class VolumetricLight : MonoBehaviour {

        static class ShaderParams {
            public static readonly int RayMarchSettings = Shader.PropertyToID("_RayMarchSettings");
            public static readonly int RayMarchMaxSteps = Shader.PropertyToID("_RayMarchMaxSteps");
            public static readonly int Density = Shader.PropertyToID("_Density");
            public static readonly int FallOff = Shader.PropertyToID("_FallOff");
            public static readonly int RangeFallOff = Shader.PropertyToID("_DistanceFallOff");
            public static readonly int Penumbra = Shader.PropertyToID("_Border");
            public static readonly int DirectLightData = Shader.PropertyToID("_DirectLightData");
            public static readonly int NoiseFinalMultiplier = Shader.PropertyToID("_NoiseFinalMultiplier");
            public static readonly int NoiseScale = Shader.PropertyToID("_NoiseScale");
            public static readonly int NoiseStrength = Shader.PropertyToID("_NoiseStrength");
            public static readonly int NoiseTex = Shader.PropertyToID("_NoiseTex");
            public static readonly int BlendDest = Shader.PropertyToID("_BlendDest");
            public static readonly int BlendSrc = Shader.PropertyToID("_BlendSrc");
            public static readonly int BlendOp = Shader.PropertyToID("_BlendOp");
            public static readonly int FlipDepthTexture = Shader.PropertyToID("_FlipDepthTexture");
            public static readonly int AreaExtents = Shader.PropertyToID("_AreaExtents");
            public static readonly int BoundsExtents = Shader.PropertyToID("_BoundsExtents");
            public static readonly int BoundsCenter = Shader.PropertyToID("_BoundsCenter");
            public static readonly int MeshBoundsExtents = Shader.PropertyToID("_MeshBoundsExtents");
            public static readonly int MeshBoundsCenter = Shader.PropertyToID("_MeshBoundsCenter");
            public static readonly int ExtraGeoData = Shader.PropertyToID("_ExtraGeoData");
            public static readonly int ConeAxis = Shader.PropertyToID("_ConeAxis");
            public static readonly int ConeTipData = Shader.PropertyToID("_ConeTipData");
            public static readonly int WorldToLocalMatrix = Shader.PropertyToID("_WorldToLocal");
            public static readonly int ToLightDir = Shader.PropertyToID("_ToLightDir");
            public static readonly int WindDirection = Shader.PropertyToID("_WindDirection");
            public static readonly int LightColor = Shader.PropertyToID("_LightColor");
            public static readonly int ParticleLightColor = Shader.PropertyToID("_ParticleLightColor");
            public static readonly int ParticleDistanceAtten = Shader.PropertyToID("_ParticleDistanceAtten");
            public static readonly int CookieTexture = Shader.PropertyToID("_Cookie2D");
            public static readonly int CookieTexture_ScaleAndSpeed = Shader.PropertyToID("_Cookie2D_SS");
            public static readonly int CookieTexture_Offset = Shader.PropertyToID("_Cookie2D_Offset");
            public static readonly int BlueNoiseTexture = Shader.PropertyToID("_BlueNoise");
            public static readonly int ShadowTexture = Shader.PropertyToID("_ShadowTexture");
            public static readonly int ShadowCubemap = Shader.PropertyToID("_ShadowCubemap");
            public static readonly int ShadowIntensity = Shader.PropertyToID("_ShadowIntensity");
            public static readonly int ShadowColor = Shader.PropertyToID("_ShadowColor");
            public static readonly int TranslucencyTexture = Shader.PropertyToID("_TranslucencyTexture");
            public static readonly int ShadowMatrix = Shader.PropertyToID("_ShadowMatrix");
            public static readonly int LightPos = Shader.PropertyToID("_LightPos");
            public static readonly int InvVPMatrix = Shader.PropertyToID("_I_VP_Matrix");
            public static readonly int NearClipDistance = Shader.PropertyToID("_NearClipDistance");

            // shader keywords
            public const string SKW_NOISE = "VL_NOISE";
            public const string SKW_BLUENOISE = "VL_BLUENOISE";
            public const string SKW_SPOT = "VL_SPOT";
            public const string SKW_SPOT_COOKIE = "VL_SPOT_COOKIE";
            public const string SKW_POINT = "VL_POINT";
            public const string SKW_AREA_RECT = "VL_AREA_RECT";
            public const string SKW_AREA_DISC = "VL_AREA_DISC";
            public const string SKW_SHADOWS = "VL_SHADOWS";
            public const string SKW_SHADOWS_TRANSLUCENCY = "VL_SHADOWS_TRANSLUCENCY";
            public const string SKW_SHADOWS_CUBEMAP = "VL_SHADOWS_CUBEMAP";
            public const string SKW_CAST_DIRECT_LIGHT_ADDITIVE = "VL_CAST_DIRECT_LIGHT_ADDITIVE";
            public const string SKW_CAST_DIRECT_LIGHT_BLEND = "VL_CAST_DIRECT_LIGHT_BLEND";
            public const string SKW_PHYSICAL_ATTEN = "VL_PHYSICAL_ATTEN";
            public const string SKW_CUSTOM_BOUNDS = "VL_CUSTOM_BOUNDS";
        }
    }
}
