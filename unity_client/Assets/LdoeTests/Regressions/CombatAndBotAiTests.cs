using System.Collections;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Ldoe.Tests.Harness;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Ldoe.Tests.Regressions
{
    public class CombatAndBotAiTests
    {
        [UnityTest]
        public IEnumerator SpawnedBots_MoveAndAttackPlayer_WithoutAiFreezeOrFirearmNre()
        {
            yield return LdoeTestSession.EnsureBooted("home", 0);
            yield return LdoeTestSession.ResetForTest();

            using (LogScope logs = new LogScope())
            {
                yield return LdoeTestSession.EnterLocation("Base_01", 0, fresh: false);

                GameManager gm = LdoeTestSession.GM;
                CharacterModel playerChar = gm.Player.Character;
                double startHp = PlayerActionsHelper.GetStat(playerChar, "health");
                double minHp = startHp;

                CharacterModel bot1 = PlayerActionsHelper.SpawnBot(gm, "player_bot_easy_1", new Vector3(5.5f, 0f, 0f));
                Vector3 bot1Start = bot1.Position;
                PlayerActionsHelper.HitBotFromPlayer(bot1, playerChar, 5);

                CharacterModel bot2 = PlayerActionsHelper.SpawnBot(gm, "bot_new", new Vector3(-5.5f, 0f, 0f), "bot_gather_agr_clever");
                Vector3 bot2Start = bot2.Position;
                PlayerActionsHelper.HitBotFromPlayer(bot2, playerChar, 5);

                float bot1MaxMove = 0f;
                float bot2MaxMove = 0f;
                float endTime = Time.realtimeSinceStartup + 4.0f;
                while (Time.realtimeSinceStartup < endTime)
                {
                    double hp = PlayerActionsHelper.GetStat(playerChar, "health");
                    if (hp > 0 && hp < minHp) minHp = hp;

                    float d1 = Vector3.Distance(bot1.Position, bot1Start);
                    if (d1 > bot1MaxMove) bot1MaxMove = d1;

                    float d2 = Vector3.Distance(bot2.Position, bot2Start);
                    if (d2 > bot2MaxMove) bot2MaxMove = d2;

                    yield return null;
                }

                // Restore player HP so subsequent tests start healthy
                playerChar.Stats["health"].AddAmount(startHp - PlayerActionsHelper.GetStat(playerChar, "health"));

                double hpLost = startHp - minHp;
                Assert.Greater(bot1MaxMove, 2.0f, $"Bot1 (AttackPlayerBehaviour) barely moved ({bot1MaxMove:F2}m)");
                Assert.Greater(hpLost, 0.0, $"Bot1 did not damage player (hpLost={hpLost:F1})");
                Assert.Greater(bot2MaxMove, 1.5f, $"Bot2 (StateMachine) barely moved ({bot2MaxMove:F2}m)");
                logs.AssertClean("CombatAndBotAi");
            }
        }
    }
}
