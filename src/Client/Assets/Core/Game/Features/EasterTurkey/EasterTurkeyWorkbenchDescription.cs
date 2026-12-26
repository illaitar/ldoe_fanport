// PORTED_CLASS: Assets.Core.Game.Features.EasterTurkey.EasterTurkeyWorkbenchDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Game.Features.AnimalFarm;
using Extensions;

namespace Assets.Core.Game.Features.EasterTurkey
{
    public sealed class EasterTurkeyWorkbenchDescription : AnimalFarmWorkbenchDescription
    {
        // PORTED_RVA: 0x4869fbc
        public float InfectedChance { get; }

        // PORTED_RVA: 0x4869fc4
        public string TurkeyAvatarId { get; }

        // PORTED_RVA: 0x4869fcc
        public string InfectedTurkeyAvatarId { get; }

        // PORTED_RVA: 0x4869fd4
        public string TurkeyBehaviourId { get; }

        // PORTED_RVA: 0x4869fdc
        public string InfectedTurkeyBehaviourId { get; }

        // PORTED_RVA: 0x4869fe4
        public EasterTurkeyWorkbenchDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            InfectedChance = Math.Clamp(descrNode.GetFloat("infected_chance", 0f), 0f, 1f);
            TurkeyAvatarId = descrNode.GetString("turkey_avatar_id", string.Empty);
            InfectedTurkeyAvatarId = descrNode.GetString("infected_turkey_avatar_id", string.Empty);
            TurkeyBehaviourId = descrNode.GetString("turkey_behaviour_id", string.Empty);
            InfectedTurkeyBehaviourId = descrNode.GetString("infected_turkey_behaviour_id", string.Empty);

            AddAvatarIdIfNotEmpty(SpawnAvatarIds, TurkeyAvatarId);
            AddAvatarIdIfNotEmpty(SpawnAvatarIds, InfectedTurkeyAvatarId);
        }
    }
}
