// PORTED_CLASS: Assets.Core.Game.Features.EasterTurkey.EasterTurkeySpawner
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace Assets.Core.Game.Features.EasterTurkey
{
    public sealed class EasterTurkeySpawner
    {
        private readonly IEasterTurkeySpawnRuntime _runtime;

        // PORTED_RVA: 0x4869814
        // PORTED_RVA: 0x48698b0
        public event Action OnSpawn;

        // PORTED_RVA: 0x486994c
        public EasterTurkeySpawner(IEasterTurkeySpawnRuntime runtime)
        {
            _runtime = runtime;
        }

        // PORTED_RVA: 0x486997c
        public int GetCurrentSpawnedCount(EasterTurkeyWorkbenchDescription description)
        {
            if (description == null || _runtime == null)
            {
                return 0;
            }

            return _runtime.CountSpawned(description.SpawnAvatarIds);
        }

        // PORTED_RVA: 0x4869a38
        public bool IsLimitReached(EasterTurkeyWorkbenchDescription description)
        {
            if (description == null)
            {
                return false;
            }

            return GetCurrentSpawnedCount(description) >= description.SpawnLimit;
        }

        // PORTED_RVA: 0x4869a64
        public EasterTurkeySpawnResult TrySpawn(EasterTurkeyWorkbench workbench, Transform spawnTransform)
        {
            if (workbench == null)
            {
                return EasterTurkeySpawnResult.Fail();
            }

            EasterTurkeyWorkbenchDescription description = workbench.Description;
            int spawnedCount = GetCurrentSpawnedCount(description);
            if (workbench.Working || !workbench.Ready)
            {
                return EasterTurkeySpawnResult.Fail();
            }

            if (description == null || spawnTransform == null || spawnedCount >= description.SpawnLimit)
            {
                return EasterTurkeySpawnResult.Fail();
            }

            if (!workbench.TryConsumeReady())
            {
                return EasterTurkeySpawnResult.Fail();
            }

            bool isInfected = RollInfected(description.InfectedChance);
            string avatarId = isInfected ? description.InfectedTurkeyAvatarId : description.TurkeyAvatarId;
            string behaviourId = isInfected ? description.InfectedTurkeyBehaviourId : description.TurkeyBehaviourId;

            EasterTurkeySpawnRequest request = new EasterTurkeySpawnRequest(
                avatarId,
                behaviourId,
                spawnTransform.position,
                spawnTransform.rotation,
                isInfected);

            if (_runtime != null && _runtime.TrySpawn(request))
            {
                OnSpawn?.Invoke();
                return EasterTurkeySpawnResult.Success();
            }

            workbench.RestoreReadyAfterFailedSpawn();
            return EasterTurkeySpawnResult.Fail();
        }

        // PORTED_RVA: 0x4869de8
        private static bool RollInfected(float infectedChance)
        {
            return infectedChance > 0f && UnityEngine.Random.value <= infectedChance;
        }
    }
}
