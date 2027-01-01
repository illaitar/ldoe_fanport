using System.Collections;
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Ldoe.Tests.Harness;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Ldoe.Tests.Regressions
{
    public class FarmPuppySerializationTests
    {
        [UnityTest]
        public IEnumerator DogSkinProperties_ValidAndFarm01PuppySaveRoundTrip_DoesNotHang()
        {
            yield return LdoeTestSession.EnsureBooted("home", 0);
            yield return LdoeTestSession.ResetForTest();

            using (LogScope logs = new LogScope())
            {
                yield return LdoeTestSession.EnterLocation("Base_01", 0, fresh: false);

                BattleController bc = LdoeTestSession.CurrentBattle;
                Assert.IsNotNull(bc, "BattleController missing on Base_01");
                var genContainer = bc.CharacterGeneration?.GenerationContainer;
                Assert.IsNotNull(genContainer, "CharacterGeneration.GenerationContainer is null");

                IList puppies = ReflectionInspect.Get(genContainer, "PuppiesSkinMaterialProperties") as IList;
                IList dogs = ReflectionInspect.Get(genContainer, "DogsSkinMaterialProperties") as IList;
                Assert.AreEqual(14, puppies?.Count ?? -1, "Expected 14 PuppiesSkinMaterialProperties");
                Assert.AreEqual(14, dogs?.Count ?? -1, "Expected 14 DogsSkinMaterialProperties");

                for (int i = 0; i < 14; i++)
                {
                    Assert.IsNotNull(ReflectionInspect.Get(puppies[i], "DogTextureAddressable"), $"Puppy[{i}].DogTextureAddressable null");
                    Assert.IsNotNull(ReflectionInspect.Get(puppies[i], "MaskTextureAddressable"), $"Puppy[{i}].MaskTextureAddressable null");
                    Assert.IsNotNull(ReflectionInspect.Get(dogs[i], "DogTextureAddressable"), $"Dog[{i}].DogTextureAddressable null");
                    Assert.IsNotNull(ReflectionInspect.Get(dogs[i], "MaskTextureAddressable"), $"Dog[{i}].MaskTextureAddressable null");
                }

                // Enter Farm_01 and verify full LocationHealthChecks including synchronous Save+Reload round-trip
                yield return LocationHealthChecks.VerifyLocation("Farm_01", 0, fresh: true, checkSaveRoundTrip: true);

                GameManager gm = LdoeTestSession.GM;
                Assert.IsNotNull(gm.LocationsManager.Current);
                logs.AssertClean("FarmPuppySerialization");
            }
        }
    }
}
