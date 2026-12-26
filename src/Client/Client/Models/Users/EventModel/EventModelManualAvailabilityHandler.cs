// PORTED_CLASS: Client.Models.Users.EventModel.EventModelManualAvailabilityHandler
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using UnityEngine.Pool;

namespace Client.Models.Users.EventModel
{
    public static class EventModelManualAvailabilityHandler
    {
        private const string ResetModePrefKeyPrefix = "EventModelsDebugger.ResetMode.";
        private const string ManualModePrefKeyPrefix = "EventModelsDebugger.ManualMode.";
        private const string ManualValuePrefKeyPrefix = "EventModelsDebugger.ManualValue.";
        private const string NoResetModelsPrefKey = "EventModelsDebugger.NoResetModels";
        private const string NoResetModelsSeparator = ";";
        private static readonly Dictionary<string, (AvailabilityMode, bool)> States;
        private static readonly Dictionary<string, AvailabilityResetMode> ResetModes;

        // PORTED_RVA: 0x4a23368
        // PORTED_RVA: 0x4a23458
        public static event Action<string> Changed;

        // PORTED_RVA: 0x4a243c4
        static EventModelManualAvailabilityHandler()
        {
            States = new Dictionary<string, (AvailabilityMode, bool)>();
            ResetModes = new Dictionary<string, AvailabilityResetMode>();
        }

        // PORTED_RVA: 0x4a23548
        public static (AvailabilityMode, bool) Get(string modelId)
        {
            if (States.TryGetValue(modelId, out (AvailabilityMode, bool) state))
            {
                return state;
            }
            if (GetResetMode(modelId) == AvailabilityResetMode.NoReset && TryLoadState(modelId, out (AvailabilityMode, bool) loadedState))
            {
                States[modelId] = loadedState;
                return loadedState;
            }
            return default;
        }

        // PORTED_RVA: 0x4a23660
        public static AvailabilityResetMode GetResetMode(string modelId)
        {
            if (ResetModes.TryGetValue(modelId, out AvailabilityResetMode resetMode))
            {
                return resetMode;
            }
            AvailabilityResetMode loadedMode = LoadResetMode(modelId);
            ResetModes[modelId] = loadedMode;
            return loadedMode;
        }

        // PORTED_RVA: 0x4a237bc
        public static bool Check(string modelId, IAvailabilityObserver availabilityObserver)
        {
            return Check(modelId, availabilityObserver.Check);
        }

        // PORTED_RVA: 0x4a238c0
        public static bool Check(string modelId, Func<bool> providerAvailable)
        {
            (AvailabilityMode mode, bool manual) = Get(modelId);
            return mode switch
            {
                AvailabilityMode.ManualOnly => manual,
                AvailabilityMode.ProviderAndManual => manual && providerAvailable(),
                _ => providerAvailable(),
            };
        }

        // PORTED_RVA: 0x4a23968
        public static void SetMode(string modelId, AvailabilityMode mode)
        {
            (_, bool manual) = Get(modelId);
            SetState(modelId, (mode, manual));
        }

        // PORTED_RVA: 0x4a23af0
        public static void SetManual(string modelId, bool manual)
        {
            (AvailabilityMode mode, _) = Get(modelId);
            SetState(modelId, (mode, manual));
        }

        // PORTED_RVA: 0x4a23b8c
        public static void SetResetMode(string modelId, AvailabilityResetMode resetMode)
        {
            ResetModes[modelId] = resetMode;
            UpdateNoResetModelIds(modelId, resetMode == AvailabilityResetMode.NoReset);
            if (resetMode == AvailabilityResetMode.NoReset)
            {
                SaveState(modelId, Get(modelId));
            }
            else
            {
                DeleteState(modelId);
            }
            SaveResetMode(modelId, resetMode);
        }

        // PORTED_RVA: 0x4a23e18
        public static IReadOnlyList<string> GetNoResetModelIds()
        {
            return Array.Empty<string>();
        }

        // PORTED_RVA: 0x4a23eac
        public static void ResetAllToSessionStart()
        {
            using (ListPool<string>.Get(out List<string> keys))
            {
                keys.AddRange(States.Keys);
                foreach (string key in keys)
                {
                    if (GetResetMode(key) == AvailabilityResetMode.SessionStart)
                    {
                        States.Remove(key);
                        Changed?.Invoke(key);
                    }
                }
            }
        }

        // PORTED_RVA: 0x4a24180
        private static void ResetOnEnterPlay()
        {
            using (ListPool<string>.Get(out List<string> keys))
            {
                keys.AddRange(States.Keys);
                foreach (string key in keys)
                {
                    if (GetResetMode(key) == AvailabilityResetMode.SessionStart)
                    {
                        States.Remove(key);
                    }
                }
            }
        }

        // PORTED_RVA: 0x4a23a04
        private static void SetState(string modelId, (AvailabilityMode, bool) state)
        {
            States[modelId] = state;
            if (GetResetMode(modelId) == AvailabilityResetMode.NoReset)
            {
                SaveState(modelId, state);
            }
            Changed?.Invoke(modelId);
        }

        // PORTED_RVA: 0x4a237b4
        private static AvailabilityResetMode LoadResetMode(string modelId)
        {
            return AvailabilityResetMode.SessionStart;
        }

        // PORTED_RVA: 0x4a23c74
        private static void UpdateNoResetModelIds(string modelId, bool noReset)
        {
            using (HashSetPool<string>.Get(out HashSet<string> ids))
            {
                foreach (string existingId in GetNoResetModelIds())
                {
                    ids.Add(existingId);
                }
                if (noReset)
                {
                    ids.Add(modelId);
                }
                else
                {
                    ids.Remove(modelId);
                }
            }
        }

        // PORTED_RVA: 0x4a23c70
        private static void SaveResetMode(string modelId, AvailabilityResetMode resetMode)
        {
        }

        // PORTED_RVA: 0x4a23e10
        private static void SaveState(string modelId, (AvailabilityMode, bool) state)
        {
        }

        // PORTED_RVA: 0x4a23748
        private static bool TryLoadState(string modelId, out (AvailabilityMode, bool) state)
        {
            state = default;
            return false;
        }

        // PORTED_RVA: 0x4a23e14
        private static void DeleteState(string modelId)
        {
        }
    }
}
