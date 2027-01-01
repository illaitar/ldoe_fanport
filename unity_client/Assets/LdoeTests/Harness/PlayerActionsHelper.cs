using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Manager;
using Assets.Core.Models.Builder;
using Core.Models.Builder;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users;
using UnityEngine;
using UnityEngine.AI;

namespace Ldoe.Tests.Harness
{
    public static class PlayerActionsHelper
    {
        public static double GetStat(CharacterModel character, string statId)
        {
            return character?.Stats?[statId]?.GetAmount() ?? -1.0;
        }

        public static bool GiveItem(GameManager gm, string itemId, int amount)
        {
            if (gm?.References?.InventoryStacks == null || !gm.References.InventoryStacks.ContainsKey(itemId))
            {
                Debug.LogWarning($"[PlayerActionsHelper] Unknown item ID '{itemId}'");
                return false;
            }
            Dictionary<string, object> initNode = new Dictionary<string, object>
            {
                ["id"] = itemId,
                ["amount"] = amount
            };
            IInventoryStack stack = gm.References.BuildInventoryStack(itemId, initNode);
            if (stack == null)
            {
                return false;
            }
            gm.Player.Character.Inventories.Add(stack);
            return true;
        }

        public static CharacterModel SpawnBot(
            GameManager gm,
            string avatarId,
            Vector3 offsetFromPlayer,
            string behaviourOverride = null)
        {
            LocationModel loc = gm.LocationsManager.Current;
            Player player = gm.Player;
            Vector3 pPos = player.Character.Position;
            Vector3 spawnPos = pPos + offsetFromPlayer;
            if (NavMesh.SamplePosition(spawnPos, out NavMeshHit hit, 6f, NavMesh.AllAreas))
            {
                spawnPos = hit.position;
            }

            CharacterModel bot = loc.Characters.AddAvatar(avatarId, spawnPos, loc, player, 0f);
            if (!string.IsNullOrEmpty(behaviourOverride))
            {
                bot.SetBehaviour(behaviourOverride);
            }
            bot.InitPosition();
            return bot;
        }

        public static void HitBotFromPlayer(CharacterModel bot, CharacterModel playerChar, int damage = 5)
        {
            bot.Hit(
                damage,
                playerChar.Position,
                null,
                null,
                0,
                playerChar,
                HitSource.Player,
                false);
        }

        public static int CountTransparentOrInvisibleChests(
            Dictionary<(int, int), BuilderStructureControllerBase> fDict,
            out string diag)
        {
            int bad = 0;
            StringBuilder sb = new StringBuilder();
            foreach (KeyValuePair<(int, int), BuilderStructureControllerBase> kv in fDict)
            {
                BuilderStructureControllerBase ctrl = kv.Value;
                object cont = ReflectionInspect.Get(ctrl, "Container");
                GameObject go = ReflectionInspect.Get(cont, "GameObject") as GameObject;
                Material defMat = ReflectionInspect.Get(cont, "DefaultMaterial") as Material;
                GameObject scheme = ReflectionInspect.Get(cont, "SchemeObject") as GameObject;
                IList rends = ReflectionInspect.Get(cont, "Renderers") as IList;

                bool isBad = go == null || !go.activeSelf || (scheme != null && scheme.activeSelf);
                if (!isBad && rends != null)
                {
                    foreach (object ro in rends)
                    {
                        if (ro is Renderer r && (!r.gameObject.activeSelf || !r.enabled || (defMat != null && r.sharedMaterial != defMat)))
                        {
                            isBad = true;
                            break;
                        }
                    }
                }
                if (isBad)
                {
                    bad++;
                    string goState = go != null ? go.activeSelf.ToString() : "null";
                    string schemeState = scheme != null ? scheme.activeSelf.ToString() : "null";
                    sb.Append($"{kv.Key}(go={goState},scheme={schemeState}) ");
                }
            }
            diag = sb.ToString().Trim();
            return bad;
        }

        public static IEnumerator BuildTestRoom(
            GameManager gm,
            BattleController bc,
            Action<int, int, List<(int, int)>> onBuilt)
        {
            BuilderController bCtrl = bc.BuilderController;
            BuilderModel bModel = (BuilderModel)bCtrl.LocationModel.BuilderModel;
            Dictionary<(int, int), BuilderStructureControllerBase> fnDict = bCtrl.BuilderGridFoundation.Grid;
            Dictionary<(int, int), BuilderStructureControllerBase> wDict = bCtrl.BuilderGridWall.Grid;
            Dictionary<(int, int), BuilderStructureControllerBase> fDict = bCtrl.BuilderGridFurniture.Grid;

            int rx = 10, rz = 10;
            for (int tx = 6; tx <= 14; tx++)
            {
                bool found = false;
                for (int tz = 6; tz <= 14; tz++)
                {
                    bool ok = true;
                    for (int dx = 0; dx <= 1 && ok; dx++)
                    {
                        for (int dz = 0; dz <= 1 && ok; dz++)
                        {
                            int cx = tx + dx, cz = tz + dz;
                            if (bModel.IsCellDisabled(cx, cz) || bModel.IsCellLocked(cx, cz) ||
                                fnDict.ContainsKey((cx, cz)) || fDict.ContainsKey((cx, cz)))
                            {
                                ok = false;
                            }
                        }
                    }
                    if (ok) { rx = tx; rz = tz; found = true; break; }
                }
                if (found) break;
            }

            IGradableBuildingDescription fDesc = null;
            foreach (var kv in gm.References.BuilderFoundaments) { fDesc = kv.Value; break; }
            IGradableBuildingDescription wDesc = null;
            foreach (var kv in gm.References.BuilderWalls) { wDesc = kv.Value; break; }
            var cDesc = gm.References.BuilderFurnitures["furniture_chest_4"];

            for (int dx = 0; dx <= 1; dx++)
            {
                for (int dz = 0; dz <= 1; dz++)
                {
                    if (!fnDict.ContainsKey((rx + dx, rz + dz)))
                    {
                        bModel.BuildGradeFoundation(gm.Player, rx + dx, rz + dz, fDesc, 0, true, true);
                    }
                }
            }
            yield return new WaitForSecondsRealtime(0.15f);

            List<(int, int)> wallCoordsList = new List<(int, int)>();
            for (int side = 0; side < 4; side++)
            {
                (int wx, int wz) = bModel.FoundationToWallCoords(rx, rz, side);
                wallCoordsList.Add((wx, wz));
                if (!wDict.ContainsKey((wx, wz)))
                {
                    string guid = "test_wall_" + side + "_" + Guid.NewGuid().ToString("N").Substring(0, 6);
                    string idx = bModel.Walls.AddItem(guid, wDesc, 0, false);
                    var wallModel = bModel.Walls[idx];
                    wallModel.SetPosition(wx, wz);
                    ReflectionInspect.Call(bModel, "OnWallBuilt", gm.Player, wx, wz, true, wallModel, idx, true);
                }
            }

            if (!fDict.ContainsKey((rx, rz)))
            {
                bModel.BuildFurniture(gm.Player, bCtrl.LocationModel, rx, rz, 0, cDesc, true, true);
            }
            if (!fDict.ContainsKey((rx + 1, rz)))
            {
                bModel.BuildFurniture(gm.Player, bCtrl.LocationModel, rx + 1, rz, 0, cDesc, true, true);
            }

            bCtrl.UpdateWall();
            for (int w = 0; w < 60; w++)
            {
                yield return null;
                bool req = (bool)(ReflectionInspect.Get(bCtrl, "_updateRoofRequest") ?? false);
                bool proc = (bool)(ReflectionInspect.Get(bCtrl, "_updateRoofProcess") ?? false);
                IDictionary roofMap = ReflectionInspect.Get(bCtrl, "_roof") as IDictionary;
                if (!req && !proc && roofMap != null && roofMap.Count > 0) break;
            }
            yield return new WaitForSecondsRealtime(0.15f);
            onBuilt?.Invoke(rx, rz, wallCoordsList);
        }
    }
}
