using System;
using System.Collections;
using Ldoe.Tests.Harness;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Ldoe.Tests.Locations
{
    public class LocationSmokeTests
    {
        [UnityTest]
        public IEnumerator TargetLocation_FromEnv_PassesHealthChecks()
        {
            string locId = Environment.GetEnvironmentVariable("LDOE_TARGET_LOCATION");
            if (string.IsNullOrWhiteSpace(locId))
            {
                locId = "Base_01";
            }
            string levelRaw = Environment.GetEnvironmentVariable("LDOE_TARGET_LEVEL");
            int level = int.TryParse(levelRaw, out int parsed) && parsed >= 0 ? parsed : 0;

            yield return LocationHealthChecks.VerifyLocation(locId.Trim(), level, fresh: true, checkSaveRoundTrip: true);
        }

        [UnityTest]
        [TestCase("Base_01", 0, ExpectedResult = null)]
        [TestCase("Trees_01_1", 0, ExpectedResult = null)]
        [TestCase("Stones_01_5", 0, ExpectedResult = null)]
        [TestCase("Farm_01", 0, ExpectedResult = null)]
        [TestCase("Motel", 0, ExpectedResult = null)]
        [TestCase("Shelter_01_8", 0, ExpectedResult = null)]
        [TestCase("Shelter_01_8", 1, ExpectedResult = null)]
        [TestCase("Tower_town", 0, ExpectedResult = null)]
        [TestCase("Port", 0, ExpectedResult = null)]
        public IEnumerator LocationMatrix_PassesHealthChecks(string locationId, int level)
        {
            yield return LocationHealthChecks.VerifyLocation(locationId, level, fresh: true, checkSaveRoundTrip: true);
        }
    }
}
