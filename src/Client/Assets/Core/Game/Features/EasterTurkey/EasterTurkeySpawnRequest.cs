// PORTED_CLASS: Assets.Core.Game.Features.EasterTurkey.EasterTurkeySpawnRequest
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace Assets.Core.Game.Features.EasterTurkey
{
    public struct EasterTurkeySpawnRequest
    {
        public readonly string AvatarId;
        public readonly string BehaviourId;
        public readonly Vector3 Position;
        public readonly Quaternion Rotation;
        public readonly bool IsInfected;

        // PORTED_RVA: 0x4868f04
        public EasterTurkeySpawnRequest(string avatarId, string behaviourId, Vector3 position, Quaternion rotation, bool isInfected)
        {
            AvatarId = avatarId;
            BehaviourId = behaviourId;
            Position = position;
            Rotation = rotation;
            IsInfected = isInfected;
        }
    }
}
