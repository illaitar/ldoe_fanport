using System;
using System.Collections;
using System.IO;
using Assets.Core.Game.Battle;
using Assets.Core.Helpers;
using Assets.Core.Manager;
using Ldoe.Tests.Harness;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Ldoe.Tests.Tools
{
    public class SavePresetGeneratorTests
    {
        [UnityTest]
        [Explicit("Run via `./scripts/ldoe generate-presets` or Location Launcher to regenerate versioned save presets")]
        public IEnumerator GenerateDefaultSavePresets()
        {
            string presetsRoot = Path.Combine(Application.dataPath, "LdoeDev", "Presets");
            Directory.CreateDirectory(presetsRoot);

            yield return LdoeTestSession.EnsureBooted("home", 0);

            using (LogScope logs = new LogScope())
            {
                GameManager gm = LdoeTestSession.GM;

                // 1) fresh_lv1 — clean wild home base at Lv.1
                yield return LdoeTestSession.EnterLocation("home", 0, fresh: true);
                yield return SaveToPreset(gm, Path.Combine(presetsRoot, "fresh_lv1"));

                // 2) home_builder — 2x2 room + 2 chests + building materials
                BattleController bc = LdoeTestSession.CurrentBattle;
                yield return PlayerActionsHelper.BuildTestRoom(gm, bc, null);
                PlayerActionsHelper.GiveItem(gm, "wood_1", 20);
                PlayerActionsHelper.GiveItem(gm, "stone_1", 20);
                PlayerActionsHelper.GiveItem(gm, "resource_plank_1", 20);
                PlayerActionsHelper.GiveItem(gm, "resource_bar_1", 20);
                PlayerActionsHelper.GiveItem(gm, "resource_stoneblock", 20);
                yield return new WaitForSecondsRealtime(0.2f);
                yield return SaveToPreset(gm, Path.Combine(presetsRoot, "home_builder"));

                // 3) armed_explorer — combat loadout for bunkers & dangerous zones
                PlayerActionsHelper.GiveItem(gm, "backpack_military", 1);
                PlayerActionsHelper.GiveItem(gm, "glock", 1);
                PlayerActionsHelper.GiveItem(gm, "rifle_m16", 1);
                PlayerActionsHelper.GiveItem(gm, "machete", 1);
                PlayerActionsHelper.GiveItem(gm, "aid_kit", 10);
                PlayerActionsHelper.GiveItem(gm, "bandage", 20);
                gm.Player.Character.Stats["health"]?.SetAmount(100.0);
                gm.Player.Character.Stats["hunger"]?.SetAmount(100.0);
                gm.Player.Character.Stats["thirst"]?.SetAmount(100.0);
                yield return new WaitForSecondsRealtime(0.2f);
                yield return SaveToPreset(gm, Path.Combine(presetsRoot, "armed_explorer"));

                logs.AssertClean("GenerateDefaultSavePresets");
            }
        }

        private static IEnumerator SaveToPreset(GameManager gm, string dstDir)
        {
            yield return LdoeTestSession.WaitForSaveIdle();
            CryptoManager.SetForcedSave();
            gm.CryptoManager.FlushSaveSync();

            string srcDir = SaveRootPath.Get();
            Directory.CreateDirectory(dstDir);
            foreach (string existing in Directory.GetFiles(dstDir))
            {
                if (!existing.EndsWith(".meta", StringComparison.OrdinalIgnoreCase))
                {
                    File.Delete(existing);
                }
            }

            int copied = 0;
            foreach (string file in Directory.GetFiles(srcDir))
            {
                string name = Path.GetFileName(file);
                if (name.EndsWith(".tmp", StringComparison.OrdinalIgnoreCase) || name == ".DS_Store")
                {
                    continue;
                }
                File.Copy(file, Path.Combine(dstDir, name), overwrite: true);
                copied++;
            }
            Assert.Greater(copied, 0, $"No save files found in {srcDir} for preset {dstDir}");
            Debug.Log($"[SavePresetGeneratorTests] Generated preset '{Path.GetFileName(dstDir)}' ({copied} files)");
        }
    }
}
