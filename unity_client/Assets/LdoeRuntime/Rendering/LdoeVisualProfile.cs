using System;
using UnityEngine;

namespace Ldoe.Runtime.Rendering
{
    public enum LdoeVisualPreset
    {
        Classic = 0,
        Enhanced = 1,
    }

    /// <summary>
    /// Global runtime controller for LDOE visual upgrade features (Contact Shadows,
    /// Micro Cavity AO, Height Fog, ACES Filmic Tonemapping, Split-Toning, CAS Sharpening).
    /// Supports instant runtime switching between Classic and Enhanced for A/B comparison.
    /// </summary>
    public static class LdoeVisualProfile
    {
        private const string PrefKey = "LDOE_VISUAL_PRESET";
        private const string GrassDensityPrefKey = "LDOE_GRASS_DENSITY";
        private const string ProceduralPlayerPrefKey = "LDOE_PROC_PLAYER";
        private const string CombatPhysicsPrefKey = "LDOE_COMBAT_PHYSICS";

        private static LdoeVisualPreset _preset = LdoeVisualPreset.Enhanced;
        private static int _grassDensityLevel = 3; // 0=Off, 1=Low(35%), 2=Med(65%), 3=High(100%)
        private static bool _proceduralPlayerEnabled = true;
        private static bool _combatPhysicsEnabled = true;
        private static bool _initialized;

        public static event Action SettingsChanged;

        public static bool Enabled
        {
            get
            {
                EnsureInit();
                return _preset == LdoeVisualPreset.Enhanced;
            }
        }

        public static LdoeVisualPreset CurrentPreset
        {
            get
            {
                EnsureInit();
                return _preset;
            }
        }

        public static int GrassDensityLevel
        {
            get
            {
                EnsureInit();
                return _grassDensityLevel;
            }
        }

        public static float GrassDensityScale
        {
            get
            {
                EnsureInit();
                switch (_grassDensityLevel)
                {
                    case 0: return 0f;
                    case 1: return 0.35f;
                    case 2: return 0.65f;
                    default: return 1.0f;
                }
            }
        }

        public static bool GrassEnabled
        {
            get
            {
                EnsureInit();
                return _grassDensityLevel > 0;
            }
            set => SetGrassDensityLevel(value ? (_grassDensityLevel > 0 ? _grassDensityLevel : 3) : 0);
        }

        public static bool ProceduralPlayerEnabled
        {
            get
            {
                EnsureInit();
                return _proceduralPlayerEnabled;
            }
        }

        public static bool CombatPhysicsEnabled
        {
            get
            {
                EnsureInit();
                return _combatPhysicsEnabled;
            }
        }

        // Tunable parameters (crisp native-res defaults — preserves authentic brightness, zero soapy look)
        public static float ContactShadowIntensity = 0.28f;
        public static float ContactShadowLength = 0.45f;
        public static float CavityAoIntensity = 0.14f;
        public static float HeightFogDensity = 0.0055f;
        public static float HeightFogStartDist = 24.0f;
        public static float HeightFogHeightFalloff = 0.28f;
        public static Color OutdoorFogColor = new Color(0.60f, 0.66f, 0.67f, 1.0f);
        public static Color BunkerFogColor = new Color(0.16f, 0.19f, 0.23f, 1.0f);
        public static float AcesExposure = 1.0f;
        public static float ContrastBoost = 1.05f;
        public static float SaturationBoost = 1.06f;
        public static float VignetteIntensity = 0.09f;
        public static float SharpenStrength = 0.22f;
        public static float RimBoostStrength = 0.0f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _initialized = false;
            _preset = LdoeVisualPreset.Enhanced;
            _grassDensityLevel = 3;
            _proceduralPlayerEnabled = true;
            _combatPhysicsEnabled = true;
            SettingsChanged = null;
        }

        private static void EnsureInit()
        {
            if (_initialized) return;
            _initialized = true;

            _grassDensityLevel = Mathf.Clamp(PlayerPrefs.GetInt(GrassDensityPrefKey, 3), 0, 3);
            _proceduralPlayerEnabled = PlayerPrefs.GetInt(ProceduralPlayerPrefKey, 1) != 0;
            _combatPhysicsEnabled = PlayerPrefs.GetInt(CombatPhysicsPrefKey, 1) != 0;

            string env = Environment.GetEnvironmentVariable("LDOE_VISUAL_MODE");
            if (!string.IsNullOrWhiteSpace(env))
            {
                SetPreset(string.Equals(env.Trim(), "classic", StringComparison.OrdinalIgnoreCase)
                    ? LdoeVisualPreset.Classic
                    : LdoeVisualPreset.Enhanced, savePref: false);
                return;
            }

            if (PlayerPrefs.HasKey(PrefKey))
            {
                _preset = (LdoeVisualPreset)Mathf.Clamp(PlayerPrefs.GetInt(PrefKey, 1), 0, 1);
            }
            ApplyShaderGlobals();
        }

        public static void SetPreset(LdoeVisualPreset preset, bool savePref = true)
        {
            EnsureInit();
            _preset = preset;
            if (savePref)
            {
                PlayerPrefs.SetInt(PrefKey, (int)preset);
                PlayerPrefs.Save();
            }
            ApplyShaderGlobals();
            SettingsChanged?.Invoke();
        }

        public static void SetGrassDensityLevel(int level, bool savePref = true)
        {
            EnsureInit();
            _grassDensityLevel = Mathf.Clamp(level, 0, 3);
            if (savePref)
            {
                PlayerPrefs.SetInt(GrassDensityPrefKey, _grassDensityLevel);
                PlayerPrefs.Save();
            }
            SettingsChanged?.Invoke();
        }

        public static void SetProceduralPlayerEnabled(bool enabled, bool savePref = true)
        {
            EnsureInit();
            _proceduralPlayerEnabled = enabled;
            if (savePref)
            {
                PlayerPrefs.SetInt(ProceduralPlayerPrefKey, enabled ? 1 : 0);
                PlayerPrefs.Save();
            }
            SettingsChanged?.Invoke();
        }

        public static void SetCombatPhysicsEnabled(bool enabled, bool savePref = true)
        {
            EnsureInit();
            _combatPhysicsEnabled = enabled;
            if (savePref)
            {
                PlayerPrefs.SetInt(CombatPhysicsPrefKey, enabled ? 1 : 0);
                PlayerPrefs.Save();
            }
            SettingsChanged?.Invoke();
        }

        public static void Toggle()
        {
            SetPreset(CurrentPreset == LdoeVisualPreset.Enhanced ? LdoeVisualPreset.Classic : LdoeVisualPreset.Enhanced);
        }

        public static void ApplyShaderGlobals()
        {
            Shader.SetGlobalFloat("_LdoeEnhancedEnabled", _preset == LdoeVisualPreset.Enhanced ? 1.0f : 0.0f);
            Shader.SetGlobalFloat("_LdoeRimBoost", _preset == LdoeVisualPreset.Enhanced ? RimBoostStrength : 0.0f);
        }
    }
}
