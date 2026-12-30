namespace Core.Manager.GameLoader.GameLoadSteps
{
    public class LoadReferencesStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        private global::Assets.Core.Sync.Controllers.ISyncReferencesLoader _syncReferencesLoader;

        public override string StepId => "load_references";
        public override string StepDescription => "Подгружаем справочники";

        public LoadReferencesStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override async void OnLoad()
        {
            global::Framework.Legacy.Core.Factories.IRegisterFactories factories = new global::Framework.Legacy.Core.Factories.Factories();
            global::Framework.Legacy.Core.Configs.IConfigs configs = new global::Framework.Legacy.Core.Configs.Configs(
                factories,
                new global::Framework.Legacy.Core.Config.IConfig[]
                {
                    new global::Framework.Legacy.Utility.Config.UtilityConfig(
                        new global::Framework.Legacy.Utility.SubConfig.ISubConfig[]
                        {
                            new global::Framework.Legacy.Utility.SubConfig.BaseUtilityConfig(),
                            new global::Assets.Core.Sync.Configs.UnityUtilityConfig()
                        }),
                    new global::Framework.Legacy.Ecs.Config.EcsConfig(
                        new global::Framework.Legacy.Ecs.SubConfig.ISubConfig[]
                        {
                            new global::Framework.Legacy.Ecs.SubConfig.BaseEcsConfig(),
                            new global::Models.SubConfig.GameEcsConfig(),
                            new global::Framework.Legacy.Resource.SubConfig.ResourceConfig()
                        }),
                    new global::Assets.Core.Sync.Configs.ClientConfig()
                });
            configs.Init();

            // DISABLED_SCOPE: offline mode loads authentic SyncReferences + Single References directly from bundled StreamingAssets/refs
            global::Framework.Legacy.Core.References.IReferences syncReferences = LoadBundledSyncReferences(factories);
            global::Framework.Legacy.Core.Either.IEither<string, global::System.ValueTuple<global::Client.Models.References.References, int>> clientResult =
                await LoadBundledClientReferences(syncReferences);

            if (clientResult.IsLeft)
            {
                string error = clientResult.AsLeft;
                global::UnityEngine.Debug.LogError("[" + StepId + "] Single references loading failed: " + error);
                _manager.ModalDialogsManager.ShowNotifyAndQuitDialogWithError(
                    global::SA_Extensions_String.GetFirst(error, 30).Replace("_", " "));
                return;
            }

            global::Client.Models.References.References references = clientResult.AsRight.Item1;
            references.WarmUp();
            _context.References = references;
            _manager.InputController.SetGamepadSettings(references.GamepadSettings);
            _manager.GraphicsQualityController.ApplyDefault(references.DefaultGraphicsQuality);
            _context.SyncGameManager = new global::Assets.Core.Sync.Controllers.SyncGameManager(
                _manager.RequestManager,
                _manager.References.ClanBadwords,
                _manager.Platform,
                _manager.ModalDialogsManager.SystemNotificationDialog,
                _context,
                factories,
                syncReferences,
                _manager.NetworkContext,
                _manager);
            CallCompleted();
        }

        private static global::Framework.Legacy.Core.References.IReferences LoadBundledSyncReferences(
            global::Framework.Legacy.Core.Factories.IRegisterFactories factories)
        {
            string syncPath = global::System.IO.Path.Combine(
                global::UnityEngine.Application.streamingAssetsPath,
                "refs",
                "f879ece59a14fb148ba68fd84ff6b6d8.bytes");
            if (!global::System.IO.File.Exists(syncPath))
            {
                global::UnityEngine.Debug.LogError("[LoadReferencesStep] Missing bundled SyncReferences: " + syncPath);
                return null;
            }

            byte[] decompressed;
            using (global::System.IO.FileStream fs = global::System.IO.File.OpenRead(syncPath))
            using (global::System.IO.Compression.GZipStream gz = new global::System.IO.Compression.GZipStream(fs, global::System.IO.Compression.CompressionMode.Decompress))
            using (global::System.IO.MemoryStream ms = new global::System.IO.MemoryStream())
            {
                gz.CopyTo(ms);
                decompressed = ms.ToArray();
            }

            global::Framework.Legacy.Core.Value.IValue decoded = new global::Framework.Legacy.Core.Decoder.MessagePackDecoder().Decode(decompressed);
            return new global::Models.References.ClientGameReferences(factories, decoded["references"], "1.55.2");
        }

        private async global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Framework.Legacy.Core.Either.IEither<string, global::System.ValueTuple<global::Client.Models.References.References, int>>> LoadBundledClientReferences(
            global::Framework.Legacy.Core.References.IReferences syncReferences)
        {
            string refsDir = global::System.IO.Path.Combine(global::UnityEngine.Application.streamingAssetsPath, "refs");
            string decPath = global::System.IO.Path.Combine(refsDir, "ba639bf1d655ab47edd76b26087c113e.refs.dec");
            string idxPath = global::System.IO.Path.Combine(refsDir, "ba639bf1d655ab47edd76b26087c113e.refs.idx");

            if (!global::Client.Models.References.ReferencesLoaders.Loaders.ChunkedReferencesDiskStoreLoader.TryBuildRepositoriesFromDiskStore(
                null,
                decPath,
                idxPath,
                out global::System.Collections.Generic.IDictionary<string, object> repositories,
                out bool _,
                out string error,
                "bundled streaming references"))
            {
                return new global::Framework.Legacy.Core.Either.Left<string, global::System.ValueTuple<global::Client.Models.References.References, int>>(error ?? "disk_store_load_failed");
            }

            ApplyLegacyModeOverrides(repositories);

            global::Client.Models.References.ReferencesAssetsContainer container =
                await global::Client.Models.References.ReferencesLoaders.Loaders.ReferencesHelper.LoadAssetsReferencesContainer();
            global::Client.Models.References.References references =
                await global::Client.Models.References.ReferencesLoaders.Loaders.ReferencesHelper.FillReferences(
                    new global::Client.Models.References.References(syncReferences),
                    _context,
                    repositories,
                    container);
            return new global::Framework.Legacy.Core.Either.Right<string, global::System.ValueTuple<global::Client.Models.References.References, int>>(
                new global::System.ValueTuple<global::Client.Models.References.References, int>(references, 0));
        }

        private static void ApplyLegacyModeOverrides(global::System.Collections.Generic.IDictionary<string, object> repositories)
        {
            PatchTrophyRoadAndTutorials(repositories);
            PatchLegacyPlayerInit(repositories);
            PatchLegacyHomeLocation(repositories);
            global::System.Collections.Generic.Dictionary<string, int> researchLevels = PatchLegacyBlueprints(repositories);
            PatchLegacyFurnitureViews(repositories, researchLevels);
            PatchLegacyGlobalMap(repositories);
            PatchAntiMonetizationAndTimers(repositories);
            PatchTier34ProgressionAndDrops(repositories);
            global::UnityEngine.Debug.Log("[LoadReferencesStep] Applied Classic Legacy + Non-P2W + Tier III-IV overrides (TrophyRoad/shop/daily-login/ads/Settlement softlocks removed, rebalanced collections/drops, 4x faster workbenches/travel, open global map).");
        }

        private static global::System.Collections.Generic.Dictionary<string, object> MaterializeSection(
            global::System.Collections.Generic.IDictionary<string, object> repositories,
            string key)
        {
            if (!repositories.TryGetValue(key, out object raw) || raw == null)
            {
                return null;
            }
            if (raw is global::Client.Models.References.ILazyRepositoryNode lazyNode)
            {
                raw = lazyNode.Materialize();
            }
            if (raw is global::System.Func<global::System.Collections.Generic.IDictionary<string, object>> loader)
            {
                raw = loader();
            }
            if (raw is global::System.Collections.Generic.IDictionary<string, object> src)
            {
                global::System.Collections.Generic.Dictionary<string, object> copy = CloneDict(src);
                repositories[key] = copy;
                return copy;
            }
            return null;
        }

        private static global::System.Collections.Generic.Dictionary<string, object> CloneDict(
            global::System.Collections.Generic.IDictionary<string, object> src)
        {
            global::System.Collections.Generic.Dictionary<string, object> dst =
                new global::System.Collections.Generic.Dictionary<string, object>(src.Count, global::System.StringComparer.Ordinal);
            foreach (global::System.Collections.Generic.KeyValuePair<string, object> kvp in src)
            {
                dst[kvp.Key] = CloneValue(kvp.Value);
            }
            return dst;
        }

        private static object CloneValue(object val)
        {
            if (val == null)
            {
                return null;
            }
            if (val is global::Client.Models.References.ILazyRepositoryNode lazy)
            {
                val = lazy.Materialize();
            }
            if (val is global::System.Func<global::System.Collections.Generic.IDictionary<string, object>> loader)
            {
                val = loader();
            }
            if (val is global::System.Collections.Generic.IDictionary<string, object> dict)
            {
                return CloneDict(dict);
            }
            if (val is global::System.Collections.Generic.IList<object> list)
            {
                global::System.Collections.Generic.List<object> copy = new global::System.Collections.Generic.List<object>(list.Count);
                for (int i = 0; i < list.Count; i++)
                {
                    copy.Add(CloneValue(list[i]));
                }
                return copy;
            }
            return val;
        }

        private static global::System.Collections.Generic.Dictionary<string, object> MakeDict(params object[] pairs)
        {
            global::System.Collections.Generic.Dictionary<string, object> d =
                new global::System.Collections.Generic.Dictionary<string, object>(pairs.Length / 2, global::System.StringComparer.Ordinal);
            for (int i = 0; i + 1 < pairs.Length; i += 2)
            {
                d[(string)pairs[i]] = pairs[i + 1];
            }
            return d;
        }

        private static void PatchTrophyRoadAndTutorials(global::System.Collections.Generic.IDictionary<string, object> repositories)
        {
            global::System.Collections.Generic.Dictionary<string, object> chains = MaterializeSection(repositories, "trophy_road_chains");
            if (chains != null)
            {
                foreach (object chainObj in chains.Values)
                {
                    if (chainObj is global::System.Collections.Generic.Dictionary<string, object> chainDict)
                    {
                        chainDict["chapters"] = new global::System.Collections.Generic.List<object>();
                    }
                }
            }

            global::System.Collections.Generic.Dictionary<string, object> tr = MaterializeSection(repositories, "trophy_road");
            if (tr != null)
            {
                tr["stay_home_requirement"] = MakeDict("type", "false");
            }

            global::System.Collections.Generic.Dictionary<string, object> tutorials = MaterializeSection(repositories, "tutorial_scenario");
            if (tutorials != null)
            {
                global::System.Collections.Generic.List<string> removeKeys = new global::System.Collections.Generic.List<string>();
                foreach (string k in tutorials.Keys)
                {
                    if (k.StartsWith("tutor_ch_", global::System.StringComparison.Ordinal)
                        || k.IndexOf("trophy_road", global::System.StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        removeKeys.Add(k);
                    }
                }
                for (int i = 0; i < removeKeys.Count; i++)
                {
                    tutorials.Remove(removeKeys[i]);
                }
            }
        }

        internal static readonly global::System.Collections.Generic.HashSet<string> LegacyDefaultBoolFlags =
            new global::System.Collections.Generic.HashSet<string>(global::System.StringComparer.Ordinal);

        private static void PatchLegacyPlayerInit(global::System.Collections.Generic.IDictionary<string, object> repositories)
        {
            global::System.Collections.Generic.HashSet<string> flagsToEnable = new global::System.Collections.Generic.HashSet<string>(global::System.StringComparer.Ordinal)
            {
                "trophy_road_tutorial_complete",
                "trophy_road_ch4_completed",
                "tutor_aircraft_done",
                "home_builder_requirement"
            };

            if (repositories.TryGetValue("bool_flags", out object bfRaw))
            {
                object bfMat = bfRaw;
                if (bfMat is global::Client.Models.References.ILazyRepositoryNode lazyBf)
                {
                    bfMat = lazyBf.Materialize();
                }
                if (bfMat is global::System.Collections.Generic.IDictionary<string, object> bfRoot
                    && bfRoot.TryGetValue("0", out object bf0Raw))
                {
                    if (bf0Raw is global::System.Func<global::System.Collections.Generic.IDictionary<string, object>> bf0Loader)
                    {
                        bf0Raw = bf0Loader();
                    }
                    if (bf0Raw is global::System.Collections.Generic.IDictionary<string, object> bf0
                        && bf0.TryGetValue("flags", out object flagsObj)
                        && flagsObj is global::System.Collections.Generic.IList<object> allFlags)
                    {
                        for (int i = 0; i < allFlags.Count; i++)
                        {
                            if (allFlags[i] is string flag
                                && flag.StartsWith("mstone_", global::System.StringComparison.Ordinal)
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
            foreach (string flag in flagsToEnable)
            {
                LegacyDefaultBoolFlags.Add(flag);
            }

            global::System.Collections.Generic.Dictionary<string, object> playerRoot = MaterializeSection(repositories, "player");
            if (playerRoot == null || !playerRoot.TryGetValue("player", out object pObj)
                || !(pObj is global::System.Collections.Generic.Dictionary<string, object> playerDict))
            {
                return;
            }

            playerDict["foundation_tutorial_completed"] = true;

            global::System.Collections.Generic.List<object> playerFlags =
                playerDict.TryGetValue("bool_flags", out object existingFlagsObj) && existingFlagsObj is global::System.Collections.Generic.List<object> existingList
                    ? existingList
                    : new global::System.Collections.Generic.List<object>();
            global::System.Collections.Generic.HashSet<string> existingSet = new global::System.Collections.Generic.HashSet<string>(global::System.StringComparer.Ordinal);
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

        private static void PatchLegacyHomeLocation(global::System.Collections.Generic.IDictionary<string, object> repositories)
        {
            if (!repositories.TryGetValue("locations", out object locRootRaw) || locRootRaw == null)
            {
                return;
            }
            if (locRootRaw is global::Client.Models.References.ILazyRepositoryNode lazyLoc)
            {
                locRootRaw = lazyLoc.Materialize();
                repositories["locations"] = locRootRaw;
            }
            if (!(locRootRaw is global::System.Collections.Generic.IDictionary<string, object> locDict)
                || !locDict.TryGetValue("home", out object homeRaw)
                || homeRaw == null)
            {
                return;
            }

            if (!(CloneValue(homeRaw) is global::System.Collections.Generic.Dictionary<string, object> home))
            {
                return;
            }

            // Clear pre-built starter house, walls, pre-placed chopper, radio, bonfire, couch, table, wardrobe
            home["buildings"] = MakeDict(
                "foundaments", new global::System.Collections.Generic.List<object>(),
                "walls", new global::System.Collections.Generic.List<object>(),
                "furnitures", new global::System.Collections.Generic.List<object>());

            // Remove pre-spawned starter chests, lying tutorial pickaxe, and stand-up tutorial observer
            home["creation_reward"] = MakeDict("type", "empty");
            home["location_objects"] = new global::System.Collections.Generic.Dictionary<string, object>();
            home["avatars"] = new global::System.Collections.Generic.Dictionary<string, object>();

            // Replace tutorial avatars with normal wild zombies and deer
            home["unique_avatars"] = MakeDict(
                "weak_zombie", new global::System.Collections.Generic.List<object>
                {
                    MakeDict("position", new global::System.Collections.Generic.List<object> { -25.16, 0.0, -12.85 }, "rotation", new global::System.Collections.Generic.List<object> { 0.0, -115.0, 0.0 }),
                    MakeDict("position", new global::System.Collections.Generic.List<object> { -6.16, 0.0, -1.03 }, "rotation", new global::System.Collections.Generic.List<object> { 0.0, -114.0, 0.0 }),
                    MakeDict("position", new global::System.Collections.Generic.List<object> { 8.5, 0.0, -14.2 }, "rotation", new global::System.Collections.Generic.List<object> { 0.0, 45.0, 0.0 })
                },
                "deer", new global::System.Collections.Generic.List<object>
                {
                    MakeDict("position", new global::System.Collections.Generic.List<object> { -8.63, 0.0, -11.59 }, "rotation", new global::System.Collections.Generic.List<object> { 0.0, -59.0, 0.0 }),
                    MakeDict("position", new global::System.Collections.Generic.List<object> { 6.2, 0.0, 9.4 }, "rotation", new global::System.Collections.Generic.List<object> { 0.0, 120.0, 0.0 })
                });

            // Replace tutorial resource nodes with classic wild resource nodes
            home["resource_objects"] = MakeDict(
                "pine_tree", MakeDict("type", "single", "amount", 25L),
                "iron", MakeDict("type", "single", "amount", 6L),
                "rock", MakeDict("type", "single", "amount", 8L),
                "tree_item", MakeDict("type", "single", "amount", 20L),
                "rock_item", MakeDict("type", "single", "amount", 20L),
                "fiber", MakeDict("type", "single", "amount", 20L),
                "berry", MakeDict("type", "single", "amount", 8L));

            // Strip Survivor's Path / tutorial events from home location
            if (home.TryGetValue("events", out object eventsObj) && eventsObj is global::System.Collections.Generic.Dictionary<string, object> eventsDict)
            {
                global::System.Collections.Generic.List<string> removeEv = new global::System.Collections.Generic.List<string>();
                foreach (string ek in eventsDict.Keys)
                {
                    if (ek.StartsWith("tutor_", global::System.StringComparison.Ordinal)
                        || ek.IndexOf("trophy_road", global::System.StringComparison.OrdinalIgnoreCase) >= 0
                        || ek.StartsWith("act_1_", global::System.StringComparison.Ordinal)
                        || ek.StartsWith("act_2_", global::System.StringComparison.Ordinal)
                        || ek.StartsWith("pack_ads_", global::System.StringComparison.Ordinal)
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

            // Enable native BuilderModel on wild biome templates so player can construct persistent Outposts across the 64x64 world
            if (home.TryGetValue("builder", out object homeBuilderRaw) && homeBuilderRaw != null)
            {
                string[] outpostWildTemplates =
                {
                    "easy_forest", "normal_forest", "hard_forest",
                    "easy_rocks", "normal_rocks", "hard_rocks",
                    "tier_02_oak_normal_forest", "tier_02_winter_normal_forest", "tier_02_winter_hard_forest",
                    "tier_03_normal_swamp", "tier_03_hard_swamp"
                };
                for (int i = 0; i < outpostWildTemplates.Length; i++)
                {
                    string tid = outpostWildTemplates[i];
                    if (locDict.TryGetValue(tid, out object wRaw) && wRaw != null
                        && CloneValue(wRaw) is global::System.Collections.Generic.Dictionary<string, object> wDict)
                    {
                        wDict["builder"] = CloneValue(homeBuilderRaw);
                        wDict["is_home_builder"] = true;
                        locDict[tid] = wDict;
                    }
                }

                // Also clone home's builder UI components/behaviours/materials into locations_view so [B] Build button appears on wild Outpost cells
                global::System.Collections.Generic.Dictionary<string, object> locViewDict = MaterializeSection(repositories, "locations_view");
                if (locViewDict != null && locViewDict.TryGetValue("home", out object homeViewRaw)
                    && homeViewRaw is global::System.Collections.Generic.IDictionary<string, object> homeView)
                {
                    for (int i = 0; i < outpostWildTemplates.Length; i++)
                    {
                        string tid = outpostWildTemplates[i];
                        if (locViewDict.TryGetValue(tid, out object wvRaw) && wvRaw != null
                            && CloneValue(wvRaw) is global::System.Collections.Generic.Dictionary<string, object> wvDict)
                        {
                            wvDict["can_build_on_location"] = true;
                            foreach (string matKey in new[] { "builder_foundation_default_material_id", "builder_foundation_disabled_material_id", "builder_wall_default_material_id", "builder_wall_disabled_material_id" })
                            {
                                if (homeView.TryGetValue(matKey, out object mv) && mv != null) wvDict[matKey] = mv;
                            }
                            foreach (string listKey in new[] { "components", "behaviours" })
                            {
                                if (homeView.TryGetValue(listKey, out object hvListObj) && hvListObj is global::System.Collections.Generic.IList<object> hvList)
                                {
                                    global::System.Collections.Generic.List<object> merged = new global::System.Collections.Generic.List<object>();
                                    if (wvDict.TryGetValue(listKey, out object existingObj) && existingObj is global::System.Collections.Generic.IList<object> existing)
                                    {
                                        for (int k = 0; k < existing.Count; k++) merged.Add(existing[k]);
                                    }
                                    for (int k = 0; k < hvList.Count; k++)
                                    {
                                        string itemStr = hvList[k] as string ?? string.Empty;
                                        if (itemStr.IndexOf("builder", global::System.StringComparison.OrdinalIgnoreCase) >= 0 && !merged.Contains(hvList[k]))
                                        {
                                            merged.Add(hvList[k]);
                                        }
                                    }
                                    wvDict[listKey] = merged;
                                }
                            }
                            locViewDict[tid] = wvDict;
                        }
                    }
                }
            }
        }

        private static global::System.Collections.Generic.Dictionary<string, int> PatchLegacyBlueprints(
            global::System.Collections.Generic.IDictionary<string, object> repositories)
        {
            global::System.Collections.Generic.Dictionary<string, int> researchLevels =
                new global::System.Collections.Generic.Dictionary<string, int>(global::System.StringComparer.Ordinal);

            global::System.Collections.Generic.Dictionary<string, object> researches = MaterializeSection(repositories, "researches");
            global::System.Collections.Generic.Dictionary<string, object> recipes = MaterializeSection(repositories, "recipes");
            global::System.Collections.Generic.Dictionary<string, object> recipesView = MaterializeSection(repositories, "recipes_view");
            if (researches == null || recipes == null || recipesView == null)
            {
                return researchLevels;
            }

            // Add classic craftable blueprints for CB Radio (Lv.6) and Chopper (Lv.26)
            if (!researches.ContainsKey("research_buildingsite_radiotable"))
            {
                researches["research_buildingsite_radiotable"] = MakeDict(
                    "discover", false,
                    "start_requirement", MakeDict("type", "false"),
                    "requirement", MakeDict("type", "level", "level", 6L),
                    "price", MakeDict("type", "static_resource", "resource", "research_points", "amount", 1L),
                    "clear_reward", MakeDict("type", "static_resource", "resource", "research_points", "amount", 1L),
                    "reasons", new global::System.Collections.Generic.List<object>
                    {
                        MakeDict("type", "level", "requirement", MakeDict("type", "level", "level", 6L), "priority", 10L, "description", "ui_craft_panel_requirement"),
                        MakeDict("type", "simple", "requirement", MakeDict("type", "furniture_count", "furniture_id", "buildingsite_radiotable", "amount", 1L), "priority", 9L, "description", "craft_list_workbenches_limit_reach_label")
                    });
                global::System.Collections.Generic.Dictionary<string, object> radioPriceStacks = MakeDict(
                    "resource_plank_1", 3L,
                    "resource_bar_1", 5L,
                    "wire", 1L);
                recipes["recipe_buildingsite_radiotable"] = MakeDict(
                    "research", "research_buildingsite_radiotable",
                    "requirement", MakeDict("type", "and", "requirements", new global::System.Collections.Generic.List<object>
                    {
                        MakeDict("type", "research", "research", "research_buildingsite_radiotable"),
                        MakeDict("type", "inventory_empty_slot", "price_stacks", CloneDict(radioPriceStacks), "reward_stack", "buildingsite_radiotable")
                    }),
                    "price", MakeDict("type", "inventory_stacks", "inventories_getter", MakeDict("type", "external", "id", "inventories_for_craft"), "stacks", radioPriceStacks, "modifier", 1.0),
                    "reward", MakeDict("type", "single_inventory_stack", "stack", "buildingsite_radiotable"),
                    "location_reward", MakeDict("type", "resource", "resource", "danger_level", "amount", 5L),
                    "limit_requirement", MakeDict("type", "furniture_count", "furniture_id", "buildingsite_radiotable", "amount", 1L),
                    "limit_label", MakeDict(
                        "type", "format",
                        "label", MakeDict("type", "translate", "term", "craft_list_workbenches_limit_caption"),
                        "params", new global::System.Collections.Generic.List<object>
                        {
                            MakeDict("type", "amount_label", "amount", MakeDict("type", "location_furniture_amount", "furniture_id", "buildingsite_radiotable"), "is_int", true),
                            MakeDict("type", "string_label", "label", "1")
                        }));
                recipesView["recipe_buildingsite_radiotable"] = MakeDict(
                    "item_id", "buildingsite_radiotable",
                    "order_id", 125L,
                    "categories", new global::System.Collections.Generic.List<object> { "special" });
            }

            if (!researches.ContainsKey("research_buildingsite_chopper"))
            {
                researches["research_buildingsite_chopper"] = MakeDict(
                    "discover", false,
                    "start_requirement", MakeDict("type", "false"),
                    "requirement", MakeDict("type", "level", "level", 26L),
                    "price", MakeDict("type", "static_resource", "resource", "research_points", "amount", 1L),
                    "clear_reward", MakeDict("type", "static_resource", "resource", "research_points", "amount", 1L),
                    "reasons", new global::System.Collections.Generic.List<object>
                    {
                        MakeDict("type", "level", "requirement", MakeDict("type", "level", "level", 26L), "priority", 10L, "description", "ui_craft_panel_requirement"),
                        MakeDict("type", "simple", "requirement", MakeDict("type", "furniture_count", "furniture_id", "buildingsite_chopper", "amount", 1L), "priority", 9L, "description", "craft_list_workbenches_limit_reach_label"),
                        MakeDict("type", "simple", "requirement", MakeDict("type", "not", "requirement", MakeDict("type", "resource", "resource", "motorcycle", "amount", 1L)), "priority", 8L, "description", "act_dialog_ui_completed_text")
                    });
                global::System.Collections.Generic.Dictionary<string, object> chopperPriceStacks = MakeDict(
                    "resource_plank_1", 10L,
                    "resource_bar_1", 5L,
                    "screws", 5L);
                recipes["recipe_buildingsite_chopper"] = MakeDict(
                    "research", "research_buildingsite_chopper",
                    "requirement", MakeDict("type", "and", "requirements", new global::System.Collections.Generic.List<object>
                    {
                        MakeDict("type", "research", "research", "research_buildingsite_chopper"),
                        MakeDict("type", "inventory_empty_slot", "price_stacks", CloneDict(chopperPriceStacks), "reward_stack", "buildingsite_chopper")
                    }),
                    "price", MakeDict("type", "inventory_stacks", "inventories_getter", MakeDict("type", "external", "id", "inventories_for_craft"), "stacks", chopperPriceStacks, "modifier", 1.0),
                    "reward", MakeDict("type", "single_inventory_stack", "stack", "buildingsite_chopper"),
                    "location_reward", MakeDict("type", "resource", "resource", "danger_level", "amount", 5L),
                    "limit_requirement", MakeDict("type", "and", "requirements", new global::System.Collections.Generic.List<object>
                    {
                        MakeDict("type", "furniture_count", "furniture_id", "buildingsite_chopper", "amount", 1L),
                        MakeDict("type", "not", "requirement", MakeDict("type", "resource", "resource", "motorcycle", "amount", 1L))
                    }),
                    "limit_label", MakeDict(
                        "type", "format",
                        "label", MakeDict("type", "translate", "term", "craft_list_workbenches_limit_caption"),
                        "params", new global::System.Collections.Generic.List<object>
                        {
                            MakeDict("type", "amount_label", "amount", MakeDict("type", "location_furniture_amount", "furniture_id", "buildingsite_chopper"), "is_int", true),
                            MakeDict("type", "string_label", "label", "1")
                        }));
                recipesView["recipe_buildingsite_chopper"] = MakeDict(
                    "item_id", "buildingsite_chopper",
                    "order_id", 605L,
                    "categories", new global::System.Collections.Generic.List<object> { "special" });
            }

            global::System.Collections.Generic.Dictionary<string, int> anchorLevels =
                new global::System.Collections.Generic.Dictionary<string, int>(global::System.StringComparer.Ordinal)
                {
                    ["hatchet"] = 1, ["pickaxe"] = 1, ["spear_wooden"] = 1, ["portable_cleaning"] = 1,
                    ["backpack_8"] = 2, ["furniture_chest_4"] = 2, ["workbench_bonfire"] = 2, ["workbench_gardenbed"] = 2,
                    ["bat"] = 4, ["bandage"] = 4, ["simple_hat"] = 4, ["simple_shirt"] = 4, ["simple_pants"] = 4, ["simple_boots"] = 4,
                    ["buildingsite_radiotable"] = 6, ["workbench_sawmill"] = 6, ["workbench_watercatcher"] = 6, ["buildingsite_dog_enclosure"] = 6,
                    ["workbench_meatdryer"] = 8, ["bow_simple"] = 8, ["furniture_shower"] = 8, ["fishing_rod_wooden"] = 8,
                    ["workbench_smeltery"] = 10, ["workbench_stonecutter"] = 10, ["furniture_spikes"] = 10, ["furniture_wiretrap"] = 10, ["workbench_kitchen_stove"] = 10,
                    ["workbench_gunsmith"] = 12, ["cleaver"] = 12, ["workbench_tanningrack"] = 12, ["furniture_rag"] = 12, ["furniture_plant"] = 12, ["bear_trap"] = 12,
                    ["simple_shirt_fortified"] = 14, ["simple_pants_fortified"] = 14, ["simple_boots_fortified"] = 14, ["furniture_cat_playground"] = 14, ["furniture_multi_cat_house"] = 14,
                    ["workbench_bench"] = 16, ["hatchet_iron"] = 16, ["pickaxe_iron"] = 16, ["workbench_sewingmachine"] = 16, ["crossbow_light"] = 16,
                    ["workbench_recycling"] = 18, ["shovel"] = 18, ["thick_hat"] = 18, ["thick_shirt"] = 18, ["thick_pants"] = 18, ["thick_boots"] = 18,
                    ["lead_pipe"] = 20, ["furniture_table"] = 20, ["furniture_mirror"] = 20, ["workbench_medictable"] = 20, ["aid_kit"] = 20,
                    ["crowbar"] = 22, ["machete"] = 22, ["thick_hat_fortified"] = 22, ["thick_shirt_fortified"] = 22, ["thick_pants_fortified"] = 22, ["thick_boots_fortified"] = 22,
                    ["buildingsite_chopper"] = 26,
                    ["buildingsite_watch_tower_generator"] = 28, ["workbench_acid_bath"] = 28, ["sledgehammer"] = 28, ["sawblade"] = 28, ["furniture_bike_garage"] = 28,
                    ["tactical_hat"] = 30, ["tactical_shirt"] = 30, ["tactical_pants"] = 30, ["tactical_boots"] = 30, ["torch"] = 30,
                    ["fur_hat"] = 34, ["fur_shirt"] = 34, ["fur_pants"] = 34, ["fur_boots"] = 34, ["molotov"] = 34, ["pipe_pistol"] = 34, ["furniture_couch"] = 34, ["furniture_barbwire"] = 34,
                    ["workbench_alloy_smeltery"] = 38, ["backpack_12"] = 38, ["fur_hat_fortified"] = 38, ["fur_shirt_fortified"] = 38, ["fur_pants_fortified"] = 38, ["fur_boots_fortified"] = 38,
                    ["home_workbench_repair"] = 44, ["speedboat_motor"] = 46, ["buildingsite_speedboat"] = 46,
                    ["workbench_chemical"] = 50, ["antispore_mask"] = 50, ["antispore_shirt"] = 50, ["antispore_pants"] = 50, ["antispore_boots"] = 50,
                    ["sf_hat"] = 58, ["sf_shirt"] = 58, ["sf_pants"] = 58, ["sf_boots"] = 58, ["glock"] = 58, ["workbench_press"] = 58,
                    ["rifle_m16"] = 64, ["workbench_tech"] = 64, ["shotgun"] = 64, ["rifle_ak47"] = 64, ["buildingsite_atv"] = 64, ["furniture_atv_garage"] = 64,
                    ["land_mine"] = 72, ["kevlar_hat_1"] = 72, ["kevlar_armor_1"] = 72, ["kevlar_pants_1"] = 72, ["kevlar_boots_1"] = 72, ["c4_explosive"] = 72,
                    ["vss_vintorez"] = 80, ["deagle"] = 80, ["turret_grade_1"] = 80, ["turret_grade_2"] = 84, ["turret_grade_3"] = 88,
                    ["buildingsite_drone_dock_station"] = 88, ["buildingsite_drone_table"] = 88, ["rifle_svd"] = 88,
                    ["kevlar_hat_2"] = 94, ["kevlar_armor_2"] = 94, ["kevlar_pants_2"] = 94, ["kevlar_boots_2"] = 94, ["mortar"] = 96, ["backpack_military"] = 96,
                    ["buildingsite_helipad"] = 99
                };

            foreach (global::System.Collections.Generic.KeyValuePair<string, object> kvp in recipes)
            {
                if (!(kvp.Value is global::System.Collections.Generic.Dictionary<string, object> recipeDict))
                {
                    continue;
                }
                if (!recipeDict.TryGetValue("research", out object resIdObj) || !(resIdObj is string resId))
                {
                    continue;
                }
                if (!researches.TryGetValue(resId, out object resObj) || !(resObj is global::System.Collections.Generic.Dictionary<string, object> resDict))
                {
                    continue;
                }

                // Skip seasonal/expired recipes that have fixed timestamp windows
                if (resDict.ContainsKey("start_show_ts"))
                {
                    continue;
                }

                string itemId = string.Empty;
                long orderId = 500L;
                if (recipesView.TryGetValue(kvp.Key, out object rvObj) && rvObj is global::System.Collections.Generic.Dictionary<string, object> rvDict)
                {
                    if (rvDict.TryGetValue("item_id", out object idObj) && idObj is string s)
                    {
                        itemId = s;
                    }
                    if (rvDict.TryGetValue("order_id", out object ordObj) && ordObj != null)
                    {
                        orderId = global::System.Convert.ToInt64(ordObj);
                    }
                }

                int level;
                if (!anchorLevels.TryGetValue(itemId, out level))
                {
                    level = global::System.Math.Max(1, global::System.Math.Min(99, (int)global::System.Math.Round(1.0 + (orderId / 1780.0) * 98.0)));
                }
                researchLevels[resId] = level;

                resDict["discover"] = false;
                resDict["start_requirement"] = MakeDict("type", level <= 1 ? "true" : "false");

                global::System.Collections.Generic.Dictionary<string, object> levelReq = MakeDict("type", "level", "level", (long)level);
                if (resId == "research_furniture_bike_garage")
                {
                    resDict["requirement"] = MakeDict("type", "and", "requirements", new global::System.Collections.Generic.List<object>
                    {
                        levelReq,
                        MakeDict("type", "resource", "resource", "motorcycle", "amount", 1L)
                    });
                }
                else if (resId == "research_furniture_atv_garage")
                {
                    resDict["requirement"] = MakeDict("type", "and", "requirements", new global::System.Collections.Generic.List<object>
                    {
                        levelReq,
                        MakeDict("type", "resource", "resource", "atv", "amount", 1L)
                    });
                }
                else
                {
                    resDict["requirement"] = level <= 1 ? MakeDict("type", "true") : levelReq;
                }

                global::System.Collections.Generic.List<object> newReasons = new global::System.Collections.Generic.List<object>();
                if (level > 1)
                {
                    newReasons.Add(MakeDict(
                        "type", "level",
                        "requirement", MakeDict("type", "level", "level", (long)level),
                        "priority", 10L,
                        "description", "ui_craft_panel_requirement"));
                }

                if (resDict.TryGetValue("reasons", out object oldReasonsObj) && oldReasonsObj is global::System.Collections.Generic.List<object> oldReasons)
                {
                    for (int i = 0; i < oldReasons.Count; i++)
                    {
                        if (!(oldReasons[i] is global::System.Collections.Generic.Dictionary<string, object> r))
                        {
                            continue;
                        }
                        string rType = r.TryGetValue("type", out object rt) ? rt as string : null;
                        string rDesc = r.TryGetValue("description", out object rd) ? rd as string : null;
                        if (rType == "trophy_road_research" || rType == "level"
                            || rDesc == "craft_list_lock_label_general"
                            || rDesc == "sync_battle_pass_task_get_pickaxe")
                        {
                            continue;
                        }
                        newReasons.Add(r);
                    }
                }
                resDict["reasons"] = newReasons;
            }

            return researchLevels;
        }

        private static void PatchLegacyFurnitureViews(
            global::System.Collections.Generic.IDictionary<string, object> repositories,
            global::System.Collections.Generic.Dictionary<string, int> researchLevels)
        {
            global::System.Collections.Generic.Dictionary<string, object> fv = MaterializeSection(repositories, "furniture_views");
            if (fv == null)
            {
                return;
            }

            foreach (global::System.Collections.Generic.KeyValuePair<string, object> kvp in fv)
            {
                if (!(kvp.Value is global::System.Collections.Generic.Dictionary<string, object> view))
                {
                    continue;
                }

                if (view.TryGetValue("builder_requirement", out object reqObj) && reqObj != null)
                {
                    RewriteResearchDiscoveredToResearch(reqObj);
                }

                if (view.TryGetValue("block_reasons", out object brObj) && brObj is global::System.Collections.Generic.List<object> reasons)
                {
                    for (int i = 0; i < reasons.Count; i++)
                    {
                        if (reasons[i] is global::System.Collections.Generic.Dictionary<string, object> br
                            && br.TryGetValue("type", out object bt)
                            && bt as string == "trophy_road_research")
                        {
                            string resId = br.TryGetValue("research", out object ro) ? ro as string : string.Empty;
                            int lvl = researchLevels.TryGetValue(resId ?? string.Empty, out int foundLvl) ? foundLvl : 2;
                            reasons[i] = MakeDict(
                                "type", "level",
                                "requirement", MakeDict("type", "level", "level", (long)lvl),
                                "priority", 10L,
                                "description", "act_1_ui_lvl_requirement_description");
                        }
                    }
                }
            }

            // Classic starter chest: unlocked at Level 2 (no tutorial quest lock)
            if (fv.TryGetValue("furniture_chest_4", out object chestObj) && chestObj is global::System.Collections.Generic.Dictionary<string, object> chestView)
            {
                chestView["builder_requirement"] = MakeDict("type", "level", "level", 2L);
                chestView["block_reasons"] = new global::System.Collections.Generic.List<object>
                {
                    MakeDict("type", "level", "requirement", MakeDict("type", "level", "level", 2L), "priority", 10L, "description", "act_1_ui_lvl_requirement_description")
                };
            }

            global::System.Collections.Generic.Dictionary<string, object> builderFurnitures = MaterializeSection(repositories, "builder_furnitures");
            if (builderFurnitures != null)
            {
                if (builderFurnitures.TryGetValue("furniture_chest_4", out object chestDescObj)
                    && chestDescObj is global::System.Collections.Generic.Dictionary<string, object> chestDesc)
                {
                    chestDesc["build_requirement"] = MakeDict("type", "level", "level", 2L);
                }

                string[] starterWorkbenches = new[] { "workbench_bonfire", "workbench_gardenbed", "workbench_watercatcher" };
                for (int i = 0; i < starterWorkbenches.Length; i++)
                {
                    if (builderFurnitures.TryGetValue(starterWorkbenches[i], out object wbObj)
                        && wbObj is global::System.Collections.Generic.Dictionary<string, object> wbDesc)
                    {
                        wbDesc["build_requirement"] = MakeDict("type", "true");
                    }
                }
            }

            global::System.Collections.Generic.Dictionary<string, object> builderGrades = MaterializeSection(repositories, "builder_grades");
            if (builderGrades != null)
            {
                string[] freeWoodGrades = new[]
                {
                    "wood_foundation",
                    "wood_simple_wall",
                    "wood_door_wall",
                    "wood_window_wall",
                    "cultist_wood_foundation"
                };
                for (int i = 0; i < freeWoodGrades.Length; i++)
                {
                    if (builderGrades.TryGetValue(freeWoodGrades[i], out object gradeObj)
                        && gradeObj is global::System.Collections.Generic.Dictionary<string, object> gradeDesc)
                    {
                        gradeDesc["build_requirement"] = MakeDict("type", "true");
                    }
                }
            }

            global::System.Collections.Generic.Dictionary<string, object> gradeViews = MaterializeSection(repositories, "grade_views");
            if (gradeViews != null)
            {
                string[] freeWoodViews = new[]
                {
                    "wood_foundation",
                    "wood_simple_wall",
                    "wood_door_wall",
                    "wood_window_wall"
                };
                for (int i = 0; i < freeWoodViews.Length; i++)
                {
                    if (gradeViews.TryGetValue(freeWoodViews[i], out object gvObj)
                        && gvObj is global::System.Collections.Generic.Dictionary<string, object> gvDesc)
                    {
                        gvDesc["builder_requirement"] = MakeDict("type", "true");
                    }
                }
            }

            // Classic CB Radio: unlocked at Level 6
            if (fv.TryGetValue("buildingsite_radiotable", out object radioObj) && radioObj is global::System.Collections.Generic.Dictionary<string, object> radioView)
            {
                radioView["builder_requirement"] = MakeDict("type", "and", "requirements", new global::System.Collections.Generic.List<object>
                {
                    MakeDict("type", "level", "level", 6L),
                    MakeDict("type", "furniture_count", "furniture_id", "buildingsite_radiotable", "amount", 1L)
                });
                radioView["block_reasons"] = new global::System.Collections.Generic.List<object>
                {
                    MakeDict("type", "level", "requirement", MakeDict("type", "level", "level", 6L), "priority", 10L, "description", "act_1_ui_lvl_requirement_description"),
                    MakeDict("type", "simple", "requirement", MakeDict("type", "furniture_count", "furniture_id", "buildingsite_radiotable", "amount", 1L), "priority", 9L, "description", "craft_list_workbenches_limit_reach_label")
                };
            }

            // Classic Chopper: unlocked at Level 26 (placed on Lv.2 floor & assembled later)
            if (fv.TryGetValue("buildingsite_chopper", out object chopperObj) && chopperObj is global::System.Collections.Generic.Dictionary<string, object> chopperView)
            {
                chopperView["builder_requirement"] = MakeDict("type", "and", "requirements", new global::System.Collections.Generic.List<object>
                {
                    MakeDict("type", "level", "level", 26L),
                    MakeDict("type", "furniture_count", "furniture_id", "buildingsite_chopper", "amount", 1L),
                    MakeDict("type", "not", "requirement", MakeDict("type", "resource", "resource", "motorcycle", "amount", 1L))
                });
                chopperView["block_reasons"] = new global::System.Collections.Generic.List<object>
                {
                    MakeDict("type", "level", "requirement", MakeDict("type", "level", "level", 26L), "priority", 10L, "description", "act_1_ui_lvl_requirement_description"),
                    MakeDict("type", "simple", "requirement", MakeDict("type", "furniture_count", "furniture_id", "buildingsite_chopper", "amount", 1L), "priority", 9L, "description", "craft_list_workbenches_limit_reach_label"),
                    MakeDict("type", "simple", "requirement", MakeDict("type", "not", "requirement", MakeDict("type", "resource", "resource", "motorcycle", "amount", 1L)), "priority", 8L, "description", "act_dialog_ui_completed_text")
                };
            }
        }

        private static void RewriteResearchDiscoveredToResearch(object node)
        {
            if (node is global::System.Collections.Generic.Dictionary<string, object> dict)
            {
                if (dict.TryGetValue("type", out object t) && t as string == "research_discovered")
                {
                    dict["type"] = "research";
                }
                foreach (object val in dict.Values)
                {
                    RewriteResearchDiscoveredToResearch(val);
                }
            }
            else if (node is global::System.Collections.Generic.List<object> list)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    RewriteResearchDiscoveredToResearch(list[i]);
                }
            }
        }

        private static void PatchLegacyGlobalMap(global::System.Collections.Generic.IDictionary<string, object> repositories)
        {
            global::System.Collections.Generic.Dictionary<string, object> gmRoot = MaterializeSection(repositories, "global_maps");
            if (gmRoot == null || !gmRoot.TryGetValue("0", out object gm0Obj)
                || !(gm0Obj is global::System.Collections.Generic.Dictionary<string, object> gm0))
            {
                return;
            }

            if (gm0.TryGetValue("locations", out object locsObj) && locsObj is global::System.Collections.Generic.Dictionary<string, object> locs)
            {
                foreach (object locVal in locs.Values)
                {
                    if (!(locVal is global::System.Collections.Generic.Dictionary<string, object> locDict))
                    {
                        continue;
                    }
                    if (!locDict.TryGetValue("requirements", out object reqsObj)
                        || !(reqsObj is global::System.Collections.Generic.Dictionary<string, object> reqs))
                    {
                        continue;
                    }
                    global::System.Collections.Generic.List<string> toRemove = new global::System.Collections.Generic.List<string>();
                    foreach (string rk in reqs.Keys)
                    {
                        if (rk.StartsWith("level_", global::System.StringComparison.Ordinal)
                            || rk == "tutor_aircraft_required"
                            || rk == "tutor_return_home_required")
                        {
                            toRemove.Add(rk);
                        }
                    }
                    for (int i = 0; i < toRemove.Count; i++)
                    {
                        reqs.Remove(toRemove[i]);
                    }
                }
            }

            // Disable Settlement (NewBase) and Mercenary Expeditions completely
            global::System.Collections.Generic.Dictionary<string, object> allReqs = MaterializeSection(repositories, "requirements");
            if (allReqs != null)
            {
                allReqs["tier_settlement"] = MakeDict("type", "false");
            }
            if (gm0.TryGetValue("locations", out object gmLocsObj2)
                && gmLocsObj2 is global::System.Collections.Generic.Dictionary<string, object> gmLocs2)
            {
                if (gmLocs2.TryGetValue("NewBase", out object nbObj)
                    && nbObj is global::System.Collections.Generic.Dictionary<string, object> nbDict
                    && nbDict.TryGetValue("requirements", out object nbReqObj)
                    && nbReqObj is global::System.Collections.Generic.Dictionary<string, object> nbReqs)
                {
                    nbReqs["new_base_access"] = MakeDict("type", "false");
                }
                if (gmLocs2.TryGetValue("Battler_Depot_Location", out object bdObj)
                    && bdObj is global::System.Collections.Generic.Dictionary<string, object> bdDict
                    && bdDict.TryGetValue("requirements", out object bdReqObj)
                    && bdReqObj is global::System.Collections.Generic.Dictionary<string, object> bdReqs)
                {
                    bdReqs["access_denied"] = MakeDict("type", "false");
                }
            }

            if (gm0.TryGetValue("events", out object eventsObj) && eventsObj is global::System.Collections.Generic.Dictionary<string, object> eventsDict)
            {
                if (eventsDict.TryGetValue("aircraft_tutor", out object acTutorObj) && acTutorObj is global::System.Collections.Generic.Dictionary<string, object> acTutor)
                {
                    acTutor["player_requirement"] = MakeDict("type", "false");
                }
            }

            // Disable F2P auto-popups on Global Map (gacha offers, rate_us, idfa)
            if (gm0.TryGetValue("global_map_actions", out object gmaObj) && gmaObj is global::System.Collections.Generic.Dictionary<string, object> gma)
            {
                gma["work_requirement"] = MakeDict("type", "false");
            }

            // Cut F2P travel walls: 4x faster walking (0.012 -> 0.048) & ~4x less run energy cost (seconds_per_energy = 2.2)
            gm0["min_speed"] = MakeDict(
                "type", "mult",
                "first", MakeDict("type", "sum", "amounts", new global::System.Collections.Generic.List<object>
                {
                    MakeDict("type", "resource", "resource", "global_map_walking_perk_1"),
                    MakeDict("type", "resource", "resource", "global_map_walking_perk_2"),
                    MakeDict("type", "single", "amount", 1.0)
                }),
                "second", MakeDict("type", "single", "amount", 0.048));
            gm0["seconds_per_energy"] = MakeDict("type", "single", "amount", 2.2);

            // Reduce Bunker Alpha reset period from 48h (172800s) to 12h (43200s)
            if (gm0.TryGetValue("code_locations", out object clObj) && clObj is global::System.Collections.Generic.Dictionary<string, object> cl
                && cl.TryGetValue("bunker", out object bunkerObj) && bunkerObj is global::System.Collections.Generic.Dictionary<string, object> bunker)
            {
                bunker["period"] = 43200L;
            }
        }

        private static void PatchAntiMonetizationAndTimers(global::System.Collections.Generic.IDictionary<string, object> repositories)
        {
            // Disable Daily Login auto-popup
            global::System.Collections.Generic.Dictionary<string, object> dailyLogin = MaterializeSection(repositories, "daily_login");
            if (dailyLogin != null)
            {
                dailyLogin["additional_global_map_auto_show_dialog_requirement"] = MakeDict("type", "false");
            }

            // Disable RFM shop/gacha offers
            global::System.Collections.Generic.Dictionary<string, object> rfmOffers = MaterializeSection(repositories, "rfm_offers");
            if (rfmOffers != null)
            {
                rfmOffers["rfm_available_requirement"] = MakeDict("type", "false");
            }

            // Disable all ad-based actions
            global::System.Collections.Generic.Dictionary<string, object> adsActions = MaterializeSection(repositories, "ads_actions");
            if (adsActions != null)
            {
                foreach (object actObj in adsActions.Values)
                {
                    if (actObj is global::System.Collections.Generic.Dictionary<string, object> actDict)
                    {
                        actDict["requirement"] = MakeDict("type", "false");
                    }
                }
            }

            // Disable donation coins on fresh player
            if (repositories.TryGetValue("player", out object pRootObj)
                && pRootObj is global::System.Collections.Generic.Dictionary<string, object> pRoot
                && pRoot.TryGetValue("player", out object pObj)
                && pObj is global::System.Collections.Generic.Dictionary<string, object> pDict
                && pDict.TryGetValue("resources", out object resObj)
                && resObj is global::System.Collections.Generic.Dictionary<string, object> resDict
                && resDict.TryGetValue("temp_coins", out object coinsObj)
                && coinsObj is global::System.Collections.Generic.Dictionary<string, object> coinsDict)
            {
                coinsDict["amount"] = 0L;
            }

            // Cut all workbench craft & fuel timers by 4x (min 10s, preserving exact fuel-per-craft balance)
            global::System.Collections.Generic.Dictionary<string, object> workbenches = MaterializeSection(repositories, "workbenches");
            if (workbenches != null)
            {
                foreach (object wbObj in workbenches.Values)
                {
                    if (!(wbObj is global::System.Collections.Generic.Dictionary<string, object> wb))
                    {
                        continue;
                    }
                    if (wb.TryGetValue("recipes", out object rObj) && rObj is global::System.Collections.Generic.Dictionary<string, object> wbRecipes)
                    {
                        global::System.Collections.Generic.List<string> rKeys = new global::System.Collections.Generic.List<string>(wbRecipes.Keys);
                        for (int i = 0; i < rKeys.Count; i++)
                        {
                            string rk = rKeys[i];
                            if (wbRecipes[rk] != null && !(wbRecipes[rk] is global::System.Collections.Generic.IDictionary<string, object>))
                            {
                                double secs = global::System.Convert.ToDouble(wbRecipes[rk]);
                                if (secs > 10.0)
                                {
                                    wbRecipes[rk] = (long)global::System.Math.Max(10L, (long)global::System.Math.Round(secs * 0.25));
                                }
                            }
                        }
                    }
                    if (wb.TryGetValue("fuel", out object fObj) && fObj is global::System.Collections.Generic.Dictionary<string, object> wbFuel)
                    {
                        global::System.Collections.Generic.List<string> fKeys = new global::System.Collections.Generic.List<string>(wbFuel.Keys);
                        for (int i = 0; i < fKeys.Count; i++)
                        {
                            string fk = fKeys[i];
                            if (wbFuel[fk] != null && !(wbFuel[fk] is global::System.Collections.Generic.IDictionary<string, object>))
                            {
                                double secs = global::System.Convert.ToDouble(wbFuel[fk]);
                                if (secs > 10.0)
                                {
                                    wbFuel[fk] = (long)global::System.Math.Max(10L, (long)global::System.Math.Round(secs * 0.25));
                                }
                            }
                        }
                    }
                    if (wb.TryGetValue("min_repair_time", out object mrt) && mrt != null && !(mrt is global::System.Collections.Generic.IDictionary<string, object>))
                    {
                        wb["min_repair_time"] = (long)global::System.Math.Max(10L, (long)global::System.Math.Round(global::System.Convert.ToDouble(mrt) * 0.25));
                    }
                    if (wb.TryGetValue("time_to_repair_one_percent_durability", out object trp) && trp != null && !(trp is global::System.Collections.Generic.IDictionary<string, object>))
                    {
                        wb["time_to_repair_one_percent_durability"] = global::System.Math.Max(1.0, global::System.Convert.ToDouble(trp) * 0.25);
                    }
                    wb["skip_by_coins_possibility"] = false;
                    wb["skip_by_ads_possibility"] = false;
                }
            }

            // Speed up dog puppy growth 4x (24h -> 6h)
            global::System.Collections.Generic.Dictionary<string, object> amounts = MaterializeSection(repositories, "amounts");
            if (amounts != null && amounts.ContainsKey("growth_points_speed_amount"))
            {
                amounts["growth_points_speed_amount"] = MakeDict("type", "single", "amount", 4.0);
            }
        }

        public static void PatchTier34ProgressionAndDrops(global::System.Collections.Generic.IDictionary<string, object> repositories)
        {
            if (repositories == null)
            {
                return;
            }

            global::System.Collections.Generic.Dictionary<string, object> recipes = MaterializeSection(repositories, "recipes");
            global::System.Collections.Generic.Dictionary<string, object> furnitures = MaterializeSection(repositories, "builder_furnitures");
            global::System.Collections.Generic.Dictionary<string, object> playerCollections = MaterializeSection(repositories, "player_collections");
            global::System.Collections.Generic.Dictionary<string, object> builderCollections = MaterializeSection(repositories, "builder_collections");
            global::System.Collections.Generic.Dictionary<string, object> dropLists = MaterializeSection(repositories, "stack_drop_lists");

            global::System.Collections.Generic.Dictionary<string, object> droneDockPlaceStacks = MakeDict(
                "resource_bar_2", 6L,
                "resource_aluminium_plate", 10L,
                "resource_plastic", 12L,
                "wire", 15L,
                "rubber_parts", 15L);
            ReplaceRecipeAndFurnitureStacks(recipes, furnitures, "recipe_buildingsite_drone_dock_station", "buildingsite_drone_dock_station", droneDockPlaceStacks);

            global::System.Collections.Generic.Dictionary<string, object> droneTablePlaceStacks = MakeDict(
                "resource_bar_1", 12L,
                "resource_iron_plate", 10L,
                "resource_plank_2", 15L,
                "junk_wrench", 4L,
                "screws", 15L,
                "resource_adhesive", 15L);
            ReplaceRecipeAndFurnitureStacks(recipes, furnitures, "recipe_buildingsite_drone_table", "buildingsite_drone_table", droneTablePlaceStacks);

            global::System.Collections.Generic.Dictionary<string, object> boatMotorStacks = MakeDict(
                "engine_parts", 5L,
                "boat_screw", 2L,
                "resource_plastic", 10L,
                "junk_wrench", 4L,
                "resource_filter", 5L,
                "rubber_parts", 10L);
            ReplaceRecipeAndFurnitureStacks(recipes, null, "recipe_speedboat_motor", null, boatMotorStacks);

            if (playerCollections != null)
            {
                PatchPlayerCollection(
                    playerCollections,
                    "drone_dock_station_collection",
                    MakeDict(
                        "transistor", 15L,
                        "resource_electronicparts", 10L,
                        "wire", 20L,
                        "resource_aluminium_wire", 15L,
                        "car_battery", 3L,
                        "drone_controller", 3L,
                        "hydraulic_parts", 4L,
                        "resource_plastic", 15L,
                        "resource_fiberglass", 15L,
                        "duct_tape", 20L),
                    "drone_dock_station_collection_player_finish_reward");

                PatchPlayerCollection(
                    playerCollections,
                    "drone_table_collection",
                    MakeDict(
                        "resource_lens", 5L,
                        "thermal_sensor", 2L,
                        "resource_iron_plate", 15L,
                        "resource_bar_2", 10L,
                        "resource_gear", 10L,
                        "resource_adhesive", 15L,
                        "resource_copper_bar", 15L,
                        "resource_electronicparts", 15L,
                        "microcircuit", 4L,
                        "resource_rubber", 20L),
                    "drone_table_collection_player_finish_reward");

                PatchPlayerCollection(
                    playerCollections,
                    "tower_island_lighthouse_collection",
                    MakeDict(
                        "resource_concrete", 20L,
                        "resource_glass", 15L,
                        "resource_plank_2", 15L,
                        "resource_stoneblock", 25L,
                        "resource_fiberglass", 10L,
                        "resource_steel_plate", 8L),
                    null);
            }

            if (builderCollections != null)
            {
                PatchBuilderCollectionStacks(builderCollections, "collection_chopper", MakeDict(
                    "screws", 15L,
                    "bearings", 8L,
                    "rubber_parts", 12L,
                    "resource_metalscraps", 15L,
                    "engine_parts", 8L,
                    "wire", 10L,
                    "chopper_wheel", 2L,
                    "chopper_fork", 1L,
                    "chopper_gastank", 1L,
                    "backpack_8", 2L));

                PatchBuilderCollectionStacks(builderCollections, "collection_watch_tower_generator", MakeDict(
                    "resource_iron_plate", 8L,
                    "duct_tape", 20L,
                    "resource_gasoline", 5L,
                    "screws", 20L,
                    "rubber_parts", 10L,
                    "bearings", 10L));

                PatchBuilderCollectionStacks(builderCollections, "collection_acid_bath", MakeDict(
                    "resource_aluminium_plate", 10L,
                    "wire", 20L,
                    "resource_filter", 10L,
                    "screws", 30L,
                    "resource_gear", 6L,
                    "rubber_parts", 15L,
                    "resource_steel_plate", 10L,
                    "microcircuit", 3L,
                    "engine_parts", 8L,
                    "resource_aluminium_bar", 10L));

                PatchBuilderCollectionStacks(builderCollections, "collection_speedboat", MakeDict(
                    "resource_aluminium_plate", 15L,
                    "resource_rubber", 15L,
                    "speedboat_motor", 1L,
                    "resource_plank_2", 12L,
                    "resource_gasoline", 10L,
                    "resource_steel_plate", 8L,
                    "boat_pump", 4L,
                    "resource_plastic", 15L,
                    "resource_carbon", 8L,
                    "resource_weaponparts", 10L));

                PatchBuilderCollectionStacks(builderCollections, "collection_atv", MakeDict(
                    "resource_rubber", 40L,
                    "resource_filter", 25L,
                    "engine_parts", 25L,
                    "resource_gear", 25L,
                    "atv_wheel", 6L,
                    "gas_bottle", 8L,
                    "resource_carbon", 25L,
                    "resource_steel_plate", 30L,
                    "atv_transmission", 3L,
                    "car_battery", 10L));

                PatchBuilderCollectionStacks(builderCollections, "turret_grade_1", MakeDict(
                    "resource_weaponparts", 4L,
                    "turret_parts", 8L,
                    "wire", 15L,
                    "rubber_parts", 10L,
                    "screws", 15L,
                    "resource_aluminium_bar", 5L,
                    "thermal_sensor", 1L,
                    "minigun", 1L,
                    "resource_iron_plate", 10L,
                    "junk_wrench", 4L));

                PatchBuilderCollectionStacks(builderCollections, "turret_grade_2", MakeDict(
                    "resource_weaponparts", 10L,
                    "microcircuit", 1L,
                    "turret_parts", 15L,
                    "wire", 20L,
                    "resource_steel_plate", 4L,
                    "resource_aluminium_bar", 8L));

                PatchBuilderCollectionStacks(builderCollections, "turret_grade_3", MakeDict(
                    "resource_weaponparts", 15L,
                    "turret_parts", 20L,
                    "resource_bar_2", 4L,
                    "thermal_sensor", 2L,
                    "microcircuit", 2L,
                    "wire", 20L));
            }

            if (dropLists != null)
            {
                AddDropEntry(dropLists, "mechanic_parts", "chopper_wheel", 1L, 1L, 1L);
                AddDropEntry(dropLists, "mechanic_parts", "chopper_fork", 1L, 1L, 1L);
                AddDropEntry(dropLists, "mechanic_parts", "chopper_gastank", 1L, 1L, 1L);
                AddDropEntry(dropLists, "mechanic_parts", "car_battery", 2L, 1L, 1L);
                AddDropEntry(dropLists, "mechanic_parts", "hydraulic_parts", 2L, 1L, 1L);
                AddDropEntry(dropLists, "mechanic_parts", "resource_rubber", 3L, 2L, 2L);
                AddDropEntry(dropLists, "mechanic_parts", "bearings", 3L, 2L, 2L);
                AddDropEntry(dropLists, "mechanic_parts", "turret_parts", 2L, 2L, 2L);

                AddDropEntry(dropLists, "useful_parts", "microcircuit", 2L, 1L, 1L);
                AddDropEntry(dropLists, "useful_parts", "thermal_sensor", 1L, 1L, 1L);
                AddDropEntry(dropLists, "useful_parts", "drone_controller", 1L, 1L, 1L);
                AddDropEntry(dropLists, "useful_parts", "resource_carbon", 2L, 2L, 2L);
                AddDropEntry(dropLists, "useful_parts", "resource_fiberglass", 2L, 2L, 2L);
                AddDropEntry(dropLists, "useful_parts", "resource_electronicparts", 2L, 1L, 2L);

                AddDropEntry(dropLists, "big_chest_droplist", "chopper_wheel", 2L, 1L, 1L);
                AddDropEntry(dropLists, "big_chest_droplist", "chopper_fork", 2L, 1L, 1L);
                AddDropEntry(dropLists, "big_chest_droplist", "chopper_gastank", 2L, 1L, 1L);
                AddDropEntry(dropLists, "big_chest_droplist", "boat_pump", 2L, 1L, 1L);
                AddDropEntry(dropLists, "big_chest_droplist", "boat_screw", 2L, 1L, 1L);
                AddDropEntry(dropLists, "big_chest_droplist", "car_battery", 2L, 1L, 1L);
                AddDropEntry(dropLists, "big_chest_droplist", "resource_rubber", 3L, 3L, 2L);
                AddDropEntry(dropLists, "big_chest_droplist", "resource_concrete", 2L, 3L, 2L);
                AddDropEntry(dropLists, "big_chest_droplist", "resource_fiberglass", 2L, 2L, 2L);

                AddDropEntry(dropLists, "big_chest_t2_droplist", "boat_pump", 2L, 1L, 2L);
                AddDropEntry(dropLists, "big_chest_t2_droplist", "boat_screw", 2L, 1L, 2L);
                AddDropEntry(dropLists, "big_chest_t2_droplist", "atv_wheel", 2L, 1L, 1L);
                AddDropEntry(dropLists, "big_chest_t2_droplist", "car_battery", 3L, 1L, 2L);
                AddDropEntry(dropLists, "big_chest_t2_droplist", "hydraulic_parts", 2L, 1L, 2L);
                AddDropEntry(dropLists, "big_chest_t2_droplist", "microcircuit", 2L, 1L, 1L);
                AddDropEntry(dropLists, "big_chest_t2_droplist", "thermal_sensor", 2L, 1L, 1L);
                AddDropEntry(dropLists, "big_chest_t2_droplist", "resource_carbon", 3L, 3L, 2L);
                AddDropEntry(dropLists, "big_chest_t2_droplist", "resource_fiberglass", 3L, 3L, 2L);
                AddDropEntry(dropLists, "big_chest_t2_droplist", "resource_concrete", 3L, 4L, 2L);

                AddDropEntry(dropLists, "big_chest_t3_droplist", "atv_transmission", 2L, 1L, 1L);
                AddDropEntry(dropLists, "big_chest_t3_droplist", "atv_wheel", 3L, 1L, 2L);
                AddDropEntry(dropLists, "big_chest_t3_droplist", "drone_controller", 3L, 1L, 2L);
                AddDropEntry(dropLists, "big_chest_t3_droplist", "hydraulic_parts", 3L, 1L, 2L);
                AddDropEntry(dropLists, "big_chest_t3_droplist", "microcircuit", 3L, 1L, 2L);
                AddDropEntry(dropLists, "big_chest_t3_droplist", "thermal_sensor", 3L, 1L, 2L);
                AddDropEntry(dropLists, "big_chest_t3_droplist", "car_battery", 3L, 1L, 2L);
                AddDropEntry(dropLists, "big_chest_t3_droplist", "gas_bottle", 3L, 2L, 2L);
                AddDropEntry(dropLists, "big_chest_t3_droplist", "c4_explosive", 2L, 1L, 1L);
                AddDropEntry(dropLists, "big_chest_t3_droplist", "minigun", 1L, 1L, 1L);

                AddDropEntry(dropLists, "island_resources", "boat_pump", 2L, 1L, 1L);
                AddDropEntry(dropLists, "island_resources", "boat_screw", 2L, 1L, 1L);
                AddDropEntry(dropLists, "island_resources", "resource_concrete", 3L, 3L, 2L);
                AddDropEntry(dropLists, "island_resources", "resource_fiberglass", 3L, 3L, 2L);

                AddDropEntry(dropLists, "winter_resources", "thermal_sensor", 2L, 1L, 1L);
                AddDropEntry(dropLists, "winter_resources", "car_battery", 2L, 1L, 1L);
                AddDropEntry(dropLists, "winter_resources", "atv_wheel", 2L, 1L, 1L);
                AddDropEntry(dropLists, "winter_resources", "resource_carbon", 3L, 2L, 2L);

                AddDropEntry(dropLists, "swamp_resources", "atv_transmission", 2L, 1L, 1L);
                AddDropEntry(dropLists, "swamp_resources", "drone_controller", 2L, 1L, 1L);
                AddDropEntry(dropLists, "swamp_resources", "hydraulic_parts", 2L, 1L, 1L);
                AddDropEntry(dropLists, "swamp_resources", "microcircuit", 2L, 1L, 1L);
                AddDropEntry(dropLists, "swamp_resources", "gas_bottle", 2L, 2L, 2L);
                AddDropEntry(dropLists, "swamp_resources", "resource_rubber", 3L, 3L, 2L);
            }
        }

        private static void ReplaceRecipeAndFurnitureStacks(
            global::System.Collections.Generic.Dictionary<string, object> recipes,
            global::System.Collections.Generic.Dictionary<string, object> furnitures,
            string recipeId,
            string furnitureId,
            global::System.Collections.Generic.Dictionary<string, object> newStacks)
        {
            if (recipes != null && !string.IsNullOrEmpty(recipeId)
                && recipes.TryGetValue(recipeId, out object recObj)
                && recObj is global::System.Collections.Generic.Dictionary<string, object> rec)
            {
                if (rec.TryGetValue("price", out object priceObj)
                    && priceObj is global::System.Collections.Generic.Dictionary<string, object> price)
                {
                    price["stacks"] = CloneDict(newStacks);
                }
                if (rec.TryGetValue("requirement", out object reqObj))
                {
                    ReplacePriceStacksInRequirement(reqObj, newStacks);
                }
            }

            if (furnitures != null && !string.IsNullOrEmpty(furnitureId)
                && furnitures.TryGetValue(furnitureId, out object bfObj)
                && bfObj is global::System.Collections.Generic.Dictionary<string, object> bf
                && bf.TryGetValue("build_price", out object bpObj)
                && bpObj is global::System.Collections.Generic.Dictionary<string, object> bp
                && bp.TryGetValue("composite_stacks_price", out object cspObj)
                && cspObj is global::System.Collections.Generic.Dictionary<string, object> csp)
            {
                csp["stacks"] = CloneDict(newStacks);
            }
        }

        private static void ReplacePriceStacksInRequirement(
            object reqNode,
            global::System.Collections.Generic.Dictionary<string, object> newStacks)
        {
            if (reqNode is global::System.Collections.Generic.Dictionary<string, object> dict)
            {
                if (dict.ContainsKey("price_stacks"))
                {
                    dict["price_stacks"] = CloneDict(newStacks);
                }
                if (dict.TryGetValue("requirements", out object listObj)
                    && listObj is global::System.Collections.Generic.List<object> list)
                {
                    for (int i = 0; i < list.Count; i++)
                    {
                        ReplacePriceStacksInRequirement(list[i], newStacks);
                    }
                }
            }
        }

        private static void PatchPlayerCollection(
            global::System.Collections.Generic.Dictionary<string, object> playerCollections,
            string collectionId,
            global::System.Collections.Generic.Dictionary<string, object> newCollections,
            string externalFinishRewardId)
        {
            if (!playerCollections.TryGetValue(collectionId, out object colObj)
                || !(colObj is global::System.Collections.Generic.Dictionary<string, object> col))
            {
                return;
            }
            col["requirement"] = MakeDict("type", "true");
            col["collections"] = CloneDict(newCollections);
            if (!string.IsNullOrEmpty(externalFinishRewardId))
            {
                col["reward"] = MakeDict("type", "external", "id", externalFinishRewardId);
            }
        }

        private static void PatchBuilderCollectionStacks(
            global::System.Collections.Generic.Dictionary<string, object> builderCollections,
            string collectionId,
            global::System.Collections.Generic.Dictionary<string, object> newCollections)
        {
            if (!builderCollections.TryGetValue(collectionId, out object colObj)
                || !(colObj is global::System.Collections.Generic.Dictionary<string, object> col))
            {
                return;
            }
            col["collections"] = CloneDict(newCollections);
            if (col.ContainsKey("complete_shop_pack_id"))
            {
                col.Remove("complete_shop_pack_id");
            }
        }

        private static void AddDropEntry(
            global::System.Collections.Generic.Dictionary<string, object> dropLists,
            string dropListId,
            string itemId,
            long weight,
            long amount,
            long maxCount)
        {
            if (!dropLists.TryGetValue(dropListId, out object dlObj)
                || !(dlObj is global::System.Collections.Generic.Dictionary<string, object> dl)
                || !dl.TryGetValue("entries", out object entObj)
                || !(entObj is global::System.Collections.Generic.Dictionary<string, object> entries))
            {
                return;
            }
            if (!entries.ContainsKey(itemId))
            {
                entries[itemId] = MakeDict("weight", weight, "amount", amount, "max_count", maxCount);
            }
        }

        private async global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Framework.Legacy.Core.Either.IEither<string, global::System.ValueTuple<global::Client.Models.References.References, int>>> LoadClientReferences(
            global::Framework.Legacy.Core.References.IReferences syncReferences)
        {
            global::Client.Models.References.ReferencesLoaders.Loaders.IReferencesLoader loader = BuildSingleReferencesLoader(_manager);
            global::System.Diagnostics.Stopwatch stopwatch = new global::System.Diagnostics.Stopwatch();
            stopwatch.Start();
            global::Framework.Legacy.Core.Either.IEither<string, global::System.ValueTuple<global::System.Collections.Generic.IDictionary<string, object>, global::Client.Models.References.ReferencesAssetsContainer, int>> loadResult =
                await loader.Load();
            stopwatch.Restart();

            if (loadResult.IsLeft)
            {
                return new global::Framework.Legacy.Core.Either.Left<string, global::System.ValueTuple<global::Client.Models.References.References, int>>(loadResult.AsLeft);
            }

            global::System.ValueTuple<global::System.Collections.Generic.IDictionary<string, object>, global::Client.Models.References.ReferencesAssetsContainer, int> loaded = loadResult.AsRight;
            global::Client.Models.References.References references = await loader.CreateReferences(syncReferences, _context, loaded.Item1, loaded.Item2);
            stopwatch.Stop();
            return new global::Framework.Legacy.Core.Either.Right<string, global::System.ValueTuple<global::Client.Models.References.References, int>>(
                new global::System.ValueTuple<global::Client.Models.References.References, int>(references, loaded.Item3));
        }

        private static global::Client.Models.References.ReferencesLoaders.Loaders.IReferencesLoader BuildSingleReferencesLoader(global::Assets.Core.Manager.GameManager manager)
        {
            global::System.Collections.Generic.List<string> referenceUrls = manager.ConnectionInfo.ReferenceUrls;
            string checksum = manager.ConnectionInfo.SingleReferencesChecksum;
            float timeout = manager.ConnectionInfo.LoadReferencesTimeOut;
            global::Assets.Core.Any.Platform.Environment environment = global::Assets.Core.Any.Platform.CurrentEnvironment;
            bool isMobileLocal = global::Utils.Options.IsMobileLocalReference;
            bool useUiTest = global::Assets.Core.Helpers.UiTestSettingsContainer.UseUiTestReferences;
            global::Kefir.ReferencesLocation referencesLocation = global::Utils.Options.ReferencesLocation;

            global::Client.Models.References.ReferencesLoaders.Loaders.IReferencesLoader loader;
            if (environment == global::Assets.Core.Any.Platform.Environment.Editor)
            {
                if (useUiTest)
                {
                    loader = new global::Client.Models.References.ReferencesLoaders.Loaders.UITestEditorNoCachedReferencesLoader();
                }
                else if (referencesLocation == global::Kefir.ReferencesLocation.Local)
                {
                    loader = new global::Client.Models.References.ReferencesLoaders.Loaders.EditorReferencesLoader();
                }
                else if (referencesLocation == global::Kefir.ReferencesLocation.Remote)
                {
                    loader = new global::Client.Models.References.ReferencesLoaders.Loaders.AttemptsReferencesLoader(
                        new global::Client.Models.References.ReferencesLoaders.Loaders.ReferencesLoader(manager, referenceUrls, checksum, timeout),
                        5);
                }
                else
                {
                    throw new global::System.ArgumentOutOfRangeException();
                }
            }
            else if (environment == global::Assets.Core.Any.Platform.Environment.Runtime)
            {
                byte[] embeddedReferences = global::Assets.Core.Any.BuildExtensions.BuildEmbeddedContent.References;
                if (embeddedReferences != null)
                {
                    string storeDirectory = global::Assets.Core.Helpers.UiTestSettingsContainer.ReferencesStoreDirectory ?? global::UnityEngine.Application.persistentDataPath;
                    loader = new global::Client.Models.References.ReferencesLoaders.Loaders.EmbeddedReferencesLoader(embeddedReferences, checksum, storeDirectory);
                }
                else if (isMobileLocal)
                {
                    loader = new global::Client.Models.References.ReferencesLoaders.Loaders.MobileLocalReferencesLoader();
                }
                else if (useUiTest)
                {
                    loader = new global::Client.Models.References.ReferencesLoaders.Loaders.AttemptsReferencesLoader(
                        new global::Client.Models.References.ReferencesLoaders.Loaders.UITestRemoteNoCachedReferencesLoader(manager, referenceUrls, checksum, timeout),
                        5);
                }
                else
                {
                    loader = new global::Client.Models.References.ReferencesLoaders.Loaders.AttemptsReferencesLoader(
                        new global::Client.Models.References.ReferencesLoaders.Loaders.ReferencesLoader(manager, referenceUrls, checksum, timeout),
                        5);
                }
            }
            else
            {
                throw new global::System.ArgumentOutOfRangeException();
            }

            if (global::Assets.Core.Any.Platform.CurrentBuild == global::Assets.Core.Any.Platform.Build.Develop)
            {
                loader = new global::Client.Models.References.ReferencesLoaders.Loaders.DevMigrateReferencesLoader(loader);
            }

            if (global::UnityEngine.Application.isEditor && !string.IsNullOrEmpty(global::Utils.Options.OverridenReferencesPath))
            {
                global::Client.Models.References.ReferencesLoaders.UnityCached.UnityCacheReferencesLoader.Reset();
                loader = new global::Client.Models.References.ReferencesLoaders.Loaders.OverriddenReferencesLoader(loader, global::Utils.Options.OverridenReferencesPath);
            }

            return loader;
        }

        private static global::Assets.Core.Sync.Controllers.ISyncReferencesLoader BuildSyncReferencesLoader(
            global::Framework.Legacy.Core.Factories.IRegisterFactories factories,
            global::Assets.Core.Manager.RequestManager requestManager)
        {
            return new global::Assets.Core.Sync.Controllers.SyncReferencesLoader(factories, requestManager);
        }
    }
}
