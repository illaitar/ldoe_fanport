// PORTED_CLASS: Assets.Core.Game.Features.EasterTurkey.EasterTurkeySpawnRuntime
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Features.AnimalFarm;
using Assets.Core.Manager;
using Assets.Core.Models.Users;

namespace Assets.Core.Game.Features.EasterTurkey
{
    public sealed class EasterTurkeySpawnRuntime : IEasterTurkeySpawnRuntime
    {
        private readonly GameManager _manager;
        private readonly LocationModel _location;

        // PORTED_RVA: 0x4868fb4
        public EasterTurkeySpawnRuntime(GameManager manager, LocationModel location)
        {
            _manager = manager;
            _location = location;
        }

        // PORTED_RVA: 0x4868ff8
        public int CountSpawned(HashSet<string> avatarIds)
        {
            return AnimalFarmCreatureCounter.CountByAvatarIds(_location, avatarIds).Total;
        }

        // PORTED_RVA: 0x486938c
        public bool TrySpawn(EasterTurkeySpawnRequest request)
        {
            if (_manager == null || _location == null || string.IsNullOrEmpty(request.AvatarId))
            {
                return false;
            }

            EasterTurkeyViewHelper.SpawnTurkey(
                _manager,
                _location,
                request.AvatarId,
                request.Position,
                request.Rotation.eulerAngles.y,
                request.BehaviourId);
            return true;
        }
    }
}
