using System;
using System.Collections.Generic;
using Client.Models.References;
using static LdoeCustom.Overrides.ReferenceDictHelpers;

namespace LdoeCustom.Overrides
{
    internal static class HomeAndPlayerOverrides
    {
        public static readonly HashSet<string> LegacyDefaultBoolFlags =
            new HashSet<string>(StringComparer.Ordinal);

        public static void ApplyPlayerInit(IDictionary<string, object> repositories)
        {
            HashSet<string> flagsToEnable = new HashSet<string>(StringComparer.Ordinal)
            {
                "trophy_road_tutorial_complete",
                "trophy_road_ch4_completed",
                "tutor_aircraft_done",
                "home_builder_requirement"
            };

            if (repositories.TryGetValue("bool_flags", out object bfRaw))
            {
                object bfMat = bfRaw;
                if (bfMat is ILazyRepositoryNode lazyBf)
                {
                    bfMat = lazyBf.Materialize();
                }
                if (bfMat is IDictionary<string, object> bfRoot
                    && bfRoot.TryGetValue("0", out object bf0Raw))
                {
                    if (bf0Raw is Func<IDictionary<string, object>> bf0Loader)
                    {
                        bf0Raw = bf0Loader();
                    }
                    if (bf0Raw is IDictionary<string, object> bf0
                        && bf0.TryGetValue("flags", out object flagsObj)
                        && flagsObj is IList<object> allFlags)
                    {
                        for (int i = 0; i < allFlags.Count; i++)
                        {
                            if (allFlags[i] is string flag
                                && flag.StartsWith("mstone_", StringComparison.Ordinal)
                                && flag != "mstone_ui_trophy_road_available"
                                && flag != "mstone_event_trophy_road_available"
                                && !flag.Contains("settlement")
                                && !flag.Contains("expedition")
                                && !flag.Contains("mercenary"))
                            {
                                flagsToEnable.Add(flag);
                            }
                        }
                    }
                }
            }

            LegacyDefaultBoolFlags.Clear();
            LdoeCustom.Hooks.LegacyOverridesHook.LegacyDefaultBoolFlags.Clear();
            foreach (string flag in flagsToEnable)
            {
                LegacyDefaultBoolFlags.Add(flag);
                LdoeCustom.Hooks.LegacyOverridesHook.LegacyDefaultBoolFlags.Add(flag);
            }

            Dictionary<string, object> playerRoot = MaterializeSection(repositories, "player");
            if (playerRoot == null || !playerRoot.TryGetValue("player", out object pObj)
                || !(pObj is Dictionary<string, object> playerDict))
            {
                return;
            }

            playerDict["foundation_tutorial_completed"] = true;

            List<object> playerFlags =
                playerDict.TryGetValue("bool_flags", out object existingFlagsObj) && existingFlagsObj is List<object> existingList
                    ? existingList
                    : new List<object>();
            HashSet<string> existingSet = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < playerFlags.Count; i++)
            {
                if (playerFlags[i] is string s)
                {
                    existingSet.Add(s);
                }
            }
            foreach (string flag in flagsToEnable)
            {
                if (existingSet.Add(flag))
                {
                    playerFlags.Add(flag);
                }
            }
            playerDict["bool_flags"] = playerFlags;
        }

        public static void ApplyHomeLocation(IDictionary<string, object> repositories)
        {
            if (!repositories.TryGetValue("locations", out object locRootRaw) || locRootRaw == null)
            {
                return;
            }
            if (locRootRaw is ILazyRepositoryNode lazyLoc)
            {
                locRootRaw = lazyLoc.Materialize();
                repositories["locations"] = locRootRaw;
            }
            if (!(locRootRaw is IDictionary<string, object> locDict)
                || !locDict.TryGetValue("home", out object homeRaw)
                || homeRaw == null)
            {
                return;
            }

            if (!(CloneValue(homeRaw) is Dictionary<string, object> home))
            {
                return;
            }

            home["buildings"] = MakeDict(
                "foundaments", new List<object>(),
                "walls", new List<object>(),
                "furnitures", new List<object>());

            home["creation_reward"] = MakeDict("type", "empty");
            home["location_objects"] = new Dictionary<string, object>();
            home["avatars"] = new Dictionary<string, object>();

            home["unique_avatars"] = MakeDict(
                "weak_zombie", new List<object>
                {
                    MakeDict("position", new List<object> { -25.16, 0.0, -12.85 }, "rotation", new List<object> { 0.0, -115.0, 0.0 }),
                    MakeDict("position", new List<object> { -6.16, 0.0, -1.03 }, "rotation", new List<object> { 0.0, -114.0, 0.0 }),
                    MakeDict("position", new List<object> { 8.5, 0.0, -14.2 }, "rotation", new List<object> { 0.0, 45.0, 0.0 })
                },
                "deer", new List<object>
                {
                    MakeDict("position", new List<object> { -8.63, 0.0, -11.59 }, "rotation", new List<object> { 0.0, -59.0, 0.0 }),
                    MakeDict("position", new List<object> { 6.2, 0.0, 9.4 }, "rotation", new List<object> { 0.0, 120.0, 0.0 })
                });

            home["resource_objects"] = MakeDict(
                "pine_tree", MakeDict("type", "single", "amount", 25L),
                "iron", MakeDict("type", "single", "amount", 6L),
                "rock", MakeDict("type", "single", "amount", 8L),
                "tree_item", MakeDict("type", "single", "amount", 20L),
                "rock_item", MakeDict("type", "single", "amount", 20L),
                "fiber", MakeDict("type", "single", "amount", 20L),
                "berry", MakeDict("type", "single", "amount", 8L));

            if (home.TryGetValue("events", out object eventsObj) && eventsObj is Dictionary<string, object> eventsDict)
            {
                List<string> removeEv = new List<string>();
                foreach (string ek in eventsDict.Keys)
                {
                    if (ek.StartsWith("tutor_", StringComparison.Ordinal)
                        || ek.IndexOf("trophy_road", StringComparison.OrdinalIgnoreCase) >= 0
                        || ek.StartsWith("act_1_", StringComparison.Ordinal)
                        || ek.StartsWith("act_2_", StringComparison.Ordinal)
                        || ek.StartsWith("pack_ads_", StringComparison.Ordinal)
                        || ek == "shop_coupon_show_dialog"
                        || ek == "healer"
                        || ek == "nomad_mercenary_tutorial")
                    {
                        removeEv.Add(ek);
                    }
                }
                for (int i = 0; i < removeEv.Count; i++)
                {
                    eventsDict.Remove(removeEv[i]);
                }
            }

            locDict["home"] = home;
        }
    }
}
