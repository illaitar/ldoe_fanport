using System.Collections;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Weapon;
using Ldoe.Runtime.Animation;
using Ldoe.Runtime.Combat;
using Ldoe.Runtime.Rendering;
using Ldoe.Tests.Harness;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Ldoe.Tests.Regressions
{
    public class ProceduralAndCombatPhysicsTests
    {
        [Test]
        public void SecondOrderDynamics_StableAndConvergesUnderLargeDt()
        {
            SecondOrderFloat s = new SecondOrderFloat(3.5f, 0.55f, 1.3f, 0f);
            // Simulate choppy 20 FPS spikes -> must remain finite and converge to target 1.0
            for (int i = 0; i < 120; i++)
            {
                float v = s.Update(0.05f, 1.0f);
                Assert.IsFalse(float.IsNaN(v) || float.IsInfinity(v), "SecondOrderFloat became NaN/Inf");
                Assert.Less(Mathf.Abs(v), 5f, "SecondOrderFloat diverged");
            }
            Assert.AreEqual(1.0f, s.Value, 0.02f, "SecondOrderFloat failed to converge");

            // Impulse response should overshoot and settle cleanly back to 0
            s.Reset(0f);
            s.AddImpulse(120f);
            float peak = 0f;
            for (int i = 0; i < 120; i++)
            {
                float v = s.Update(0.016f, 0f);
                if (v > peak) peak = v;
            }
            Assert.Greater(peak, 1.0f, "Impulse produced no displacement");
            Assert.AreEqual(0f, s.Value, 0.05f, "Impulse failed to settle back to 0");
        }

        [Test]
        public void WeaponImpactClassifier_ScalesProperlyAcrossWeaponClasses()
        {
            WeaponImpactProfile fists = LdoeCombatPhysics.ClassifyWeaponImpact(null, 6, false);
            WeaponImpactProfile shotgun = LdoeCombatPhysics.ClassifyWeaponImpact(
                CreateFakeWeaponDesc("shotgun"), 70, false);
            WeaponImpactProfile sledge = LdoeCombatPhysics.ClassifyWeaponImpact(
                CreateFakeWeaponDesc("sledgehammer"), 55, false);
            WeaponImpactProfile pistol = LdoeCombatPhysics.ClassifyWeaponImpact(
                CreateFakeWeaponDesc("glock_17"), 20, false);
            WeaponImpactProfile critShotgun = LdoeCombatPhysics.ClassifyWeaponImpact(
                CreateFakeWeaponDesc("shotgun"), 70, true);

            Assert.Greater(shotgun.KnockbackImpulse, sledge.KnockbackImpulse, "Shotgun must push harder than heavy melee");
            Assert.Greater(sledge.KnockbackImpulse, pistol.KnockbackImpulse, "Heavy 2H melee must push harder than pistol");
            Assert.Less(sledge.KnockbackImpulse, 0.55f, "Heavy melee knockback must stay grounded (not punt zombies out of reach)");
            Assert.Greater(sledge.KnockbackImpulse, fists.KnockbackImpulse, "Sledgehammer must push harder than fists");
            Assert.Less(shotgun.SlowTargetMultiplier, fists.SlowTargetMultiplier, "Shotgun must slow more than fists");
            Assert.Greater(critShotgun.KnockbackImpulse, shotgun.KnockbackImpulse, "Crit must amplify knockback");
        }

        [UnityTest]
        public IEnumerator LiveCombat_ProceduralPlayer_And_EnemyWeightKnockbackSlow()
        {
            // Enter Pine Bushes (Trees_01_1) where real roaming zombies spawn
            yield return LdoeTestSession.EnsureBooted("Trees_01_1", 0);
            yield return LdoeTestSession.ResetForTest();
            yield return LdoeTestSession.EnterLocation("Trees_01_1", 0, fresh: true);

            using (LogScope logs = new LogScope())
            {
                // Allow LdoeProceduralAnimationManager to attach components
                float wait = 0f;
                while (LdoeProceduralAnimationManager.ActivePlayerProcedural == null && wait < 3f)
                {
                    wait += Time.unscaledDeltaTime;
                    yield return null;
                }

                // 1. Verify procedural player controller attached with valid unified rig
                LdoeProceduralCharacter playerProc = LdoeProceduralAnimationManager.ActivePlayerProcedural;
                Assert.IsNotNull(playerProc, "LdoeProceduralCharacter did not attach to player");

                // Verify settings toggles work cleanly and persist
                int prevGrass = LdoeVisualProfile.GrassDensityLevel;
                LdoeVisualProfile.SetGrassDensityLevel(1, savePref: false);
                Assert.AreEqual(0.35f, LdoeVisualProfile.GrassDensityScale, 0.001f);
                LdoeVisualProfile.SetGrassDensityLevel(0, savePref: false);
                Assert.IsFalse(LdoeVisualProfile.GrassEnabled);
                LdoeVisualProfile.SetGrassDensityLevel(prevGrass, savePref: false);

                // 2. Find closest live zombie to player (never culled) with LdoeZombieProceduralAnim
                CharacterModel playerModel = GameManager.Instance.Player.Character;
                LdoeZombieProceduralAnim enemyAnim = null;
                CharacterController enemyCc = null;
                float bestD2 = float.MaxValue;
                for (int tries = 0; tries < 20 && enemyAnim == null; tries++)
                {
                    LdoeZombieProceduralAnim[] all = Object.FindObjectsByType<LdoeZombieProceduralAnim>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
                    foreach (LdoeZombieProceduralAnim z in all)
                    {
                        CharacterController cc = z.GetComponent<CharacterController>();
                        if (cc != null && cc.Model != null && !cc.Model.IsDead && !cc.Model.IsPlayerCreated &&
                            cc.CharacterContainer != null && cc.CharacterContainer.Transfrom != null &&
                            z.WeightProfile.WeightClass != EnemyWeightClass.Immovable &&
                            z.WeightProfile.IsZombie &&
                            cc.Model.Stats.TryGetValue("health", out var hpR) && hpR.GetAmount() >= 30)
                        {
                            float d2 = (cc.Model.Position - playerModel.Position).sqrMagnitude;
                            if (d2 < bestD2)
                            {
                                bestD2 = d2;
                                enemyAnim = z;
                                enemyCc = cc;
                            }
                        }
                    }
                    yield return null;
                }
                Assert.IsNotNull(enemyAnim, "No live enemy found with LdoeZombieProceduralAnim");

                // Verify Foot IK values are valid and finite
                Assert.IsFalse(float.IsNaN(playerProc.CurrentPelvisDrop), "Foot IK pelvis drop is NaN");
                Assert.IsFalse(float.IsNaN(playerProc.CurrentLeftFootOffset), "Foot IK left offset is NaN");
                Assert.IsFalse(float.IsNaN(playerProc.CurrentRightFootOffset), "Foot IK right offset is NaN");

                // 3. Simulate a non-lethal heavy shotgun hit on the enemy and verify slow + knockback + flinch + player unaffected!
                CharacterModel enemyModel = enemyCc.Model;
                Vector3 posBefore = enemyModel.Position;
                Vector3 hitSource = posBefore + Vector3.back * 2.5f;

                WeaponDescription shotgunDesc = null;
                foreach (var kv in GameManager.Instance.References.Weapons)
                {
                    if (kv.Key != null && kv.Key.ToLowerInvariant().Contains("shotgun"))
                    {
                        shotgunDesc = kv.Value;
                        break;
                    }
                }

                // Trigger non-lethal hit
                enemyModel.Hit(5, hitSource, null, shotgunDesc, 0, playerModel);

                // Verify immediate slow & flinch impulse on enemy, while player stays at 1.0
                Assert.Less(enemyModel.RuntimeHitSlowMultiplier, 0.90f, "Enemy was not slowed on shotgun hit");
                Assert.AreEqual(1.0f, playerModel.RuntimeHitSlowMultiplier, 0.001f, "Player must never be slowed");
                Assert.Greater(enemyAnim.CurrentKnockbackVelocity.magnitude, 0.5f, "Enemy received no knockback velocity");

                // Step ~0.25s so knockback integrates & second-order flinch bends torso
                float maxFlinch = 0f;
                for (int f = 0; f < 15; f++)
                {
                    yield return null;
                    if (enemyAnim == null) break;
                    float fm = enemyAnim.CurrentFlinchAngles.magnitude;
                    if (fm > maxFlinch) maxFlinch = fm;
                }

                Vector3 posAfter = enemyModel.Position;
                float pushedDist = Vector3.Distance(
                    new Vector3(posBefore.x, 0f, posBefore.z),
                    new Vector3(posAfter.x, 0f, posAfter.z));

                Debug.Log($"[CombatPhysicsTest] enemy={enemyModel.AvatarDescription.Id} weight={enemyAnim.WeightProfile.WeightClass} " +
                          $"mass={enemyAnim.WeightProfile.Mass:F2} slow={enemyModel.RuntimeHitSlowMultiplier:F2} " +
                          $"pushed={pushedDist:F2}m maxFlinch={maxFlinch:F1}deg");

                Assert.Greater(pushedDist, 0.10f, "Enemy was not visually pushed back on heavy hit");
                Assert.Greater(maxFlinch, 3.0f, "Enemy upper body did not flinch via Second-Order Dynamics");

                // 4. Verify slow recovers cleanly back to 1.0 after hold duration
                float recoverWait = 0f;
                while (enemyModel.RuntimeHitSlowMultiplier < 0.99f && recoverWait < 2.5f)
                {
                    recoverWait += Time.deltaTime;
                    yield return null;
                }
                Assert.AreEqual(1.0f, enemyModel.RuntimeHitSlowMultiplier, 0.02f, "Enemy RuntimeHitSlowMultiplier failed to recover to 1.0");

                // 5. Open SettingsDialog (normal dialog, not overlay) and verify LdoeGraphicsPlusButton injected cleanly
                GameManager.Instance.ModelView.DialogsModel.ShowDialogAsync(new Assets.Core.Manager.ModelViews.DialogParams("settings"));
                GameObject gfxBtn = null;
                for (int f = 0; f < 60 && gfxBtn == null; f++)
                {
                    yield return null;
                    gfxBtn = GameObject.Find("LdoeGraphicsPlusButton");
                }
                Assert.IsNotNull(gfxBtn, "LdoeGraphicsPlusButton was not injected into SettingsDialog");

                // Click "ГРАФИКА +" button to open the panel and verify it activates cleanly
                UnityEngine.UI.Button btn = gfxBtn.GetComponent<UnityEngine.UI.Button>();
                Assert.IsNotNull(btn, "LdoeGraphicsPlusButton missing Button component");
                btn.onClick.Invoke();
                yield return null;
                GameObject panel = GameObject.Find("LdoeGraphicsPlusPanel");
                Assert.IsNotNull(panel, "LdoeGraphicsPlusPanel did not open on click");
                Assert.IsTrue(panel.activeInHierarchy, "LdoeGraphicsPlusPanel is not active");

                GameManager.Instance.ModelView.DialogsModel.HideDialog();
                for (int f = 0; f < 5; f++) yield return null;

                logs.AssertClean("LiveCombat_ProceduralPlayer_And_EnemyWeightKnockbackSlow");
            }
        }

        private static WeaponDescription CreateFakeWeaponDesc(string id)
        {
            var dict = new System.Collections.Generic.Dictionary<string, object>
            {
                { "attack_damage_time", 0.2f },
                { "attack_ending_time", 0.8f },
                { "attack_action", "attack_" + id },
                { "hit_states", new System.Collections.Generic.Dictionary<string, object>() },
                { "weapon_round_requirement", new System.Collections.Generic.Dictionary<string, object>() },
                { "critical_character_requirement", new System.Collections.Generic.Dictionary<string, object>() },
                { "critical_target_requirement", new System.Collections.Generic.Dictionary<string, object>() },
                { "weapon_modifiers", new System.Collections.Generic.List<object>() },
                { "ignored_penetration_types", new System.Collections.Generic.List<object>() },
            };
            try
            {
                return new WeaponDescription(id, dict);
            }
            catch
            {
                return null;
            }
        }
    }
}
