namespace Assets.Core.Manager.GameLoader.GameLoadSteps.SceneSelectors
{
    public class SingleSceneSelector
    {
        private readonly global::Assets.Core.Manager.GameManager _manager;
        private static int _countLoad;

        public event global::System.Action<string> Selected;

        public SingleSceneSelector(global::Assets.Core.Manager.GameManager gameManager)
        {
            _manager = gameManager;
        }

        public void Start()
        {
            if (_countLoad == 0)
            {
                _countLoad = 1;
            }

            string sceneName = "global_map";
            global::Assets.Core.Models.Resources.IResource health = _manager.Player.Character.Stats["health"];
            global::Assets.Core.Models.GlobalMapMovementModel.GlobalMapMovement globalMapMovement = _manager.Player.GlobalMapMovement;

            // LDOE_PATCH: direct-to-location boot override via DevBootConfig
            string devLocationId = global::LdoeCustom.Hooks.DevBootConfig.StartLocationId;
            if (!string.IsNullOrEmpty(devLocationId))
            {
                if (devLocationId == "global_map")
                {
                    if (globalMapMovement.IsInsideLocation)
                    {
                        LeaveLocation(globalMapMovement);
                    }
                    Selected?.Invoke("global_map");
                    return;
                }

                string resolvedId = devLocationId;
                if (!_manager.References.GlobalMaps["0"].Locations.ContainsKey(resolvedId) &&
                    (string.Equals(resolvedId, "Base_01", global::System.StringComparison.OrdinalIgnoreCase) ||
                     string.Equals(resolvedId, "home", global::System.StringComparison.OrdinalIgnoreCase)))
                {
                    resolvedId = globalMapMovement.HomeLocationId;
                }

                if (_manager.References.GlobalMaps["0"].Locations.TryGetValue(resolvedId, out global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationDescription targetDesc))
                {
                    int level = global::System.Math.Min(
                        global::LdoeCustom.Hooks.DevBootConfig.StartLevel,
                        global::System.Math.Max(0, targetDesc.Levels.Count - 1));
                    if (globalMapMovement.IsInsideLocation)
                    {
                        LeaveLocation(globalMapMovement);
                    }
                    if (global::LdoeCustom.Hooks.DevBootConfig.FreshLocation)
                    {
                        _manager.LocationsManager.GlobalMap.ReloadLocation(_manager.Player, targetDesc.Id, level, null, true);
                    }
                    globalMapMovement.SetLocation(targetDesc, level, string.Empty);
                    global::Assets.Core.Models.Users.LocationModel targetLoc = _manager.LocationsManager.GetLocation(targetDesc.Id, level);
                    string targetScene = _manager.References.LocationsView[targetLoc.Description.Id].Scene;
                    global::UnityEngine.Debug.Log($"[DevBootConfig] Jumping directly to '{targetDesc.Id}' level={level} (scene='{targetScene}')");
                    Selected?.Invoke(targetScene);
                    return;
                }

                global::UnityEngine.Debug.LogWarning($"[DevBootConfig] Unknown start location '{devLocationId}', falling back to normal selector.");
            }

            if (health.GetAmount() <= 0.0)
            {
                if (globalMapMovement.InsideHomeLocation)
                {
                    LeaveLocation(globalMapMovement);
                }

                _manager.Player.ReviveCharacter();
                _manager.Player.GlobalMapMovement.SetLocationToHome();
                _manager.LocationsManager.FreeMapLocations(_manager.Player.GlobalMapMovement.LastGlobalMapLocationDescription);
                sceneName = "battle";
            }
            else if (_manager.Player.TrophyRoad != null && _manager.Player.TrophyRoad.GetIsStayHome(_manager.Player, _manager.EntityContext.Arguments))
            {
                sceneName = "battle";
            }
            else if (globalMapMovement.InsideHomeLocation)
            {
                sceneName = "battle";
                if (!_manager.Player.FirstSession)
                {
                    LeaveLocation(globalMapMovement);
                }
            }
            else if (globalMapMovement.IsInsideLocation)
            {
                LeaveLocation(globalMapMovement);
            }

            if (sceneName == "battle")
            {
                global::Assets.Core.Models.GlobalMapMovementModel.GlobalMapMovement currentMovement = _manager.Player.GlobalMapMovement;
                global::Assets.Core.Models.Users.LocationModel location =
                    _manager.LocationsManager.GetLocation(currentMovement.GlobalMapLocationDescription.Id, currentMovement.CurrentLevel);
                sceneName = _manager.References.LocationsView[location.Description.Id].Scene;
            }

            Selected?.Invoke(sceneName);
        }

        private void LeaveLocation(global::Assets.Core.Models.GlobalMapMovementModel.GlobalMapMovement playerGlobalMapMovement)
        {
            _manager.LocationsManager.LeaveLocation(playerGlobalMapMovement.LastInsideLocation);
            _manager.AnalyticsManager.ExitLocation(playerGlobalMapMovement.LastInsideLocation.LevelIds[playerGlobalMapMovement.CurrentLevel]);
        }

        private static void ResetStatics()
        {
            _countLoad = 0;
        }
    }
}
