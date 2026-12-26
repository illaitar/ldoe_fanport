// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.SetBlackboardVector3Reward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class SetBlackboardVector3Reward : Reward
    {
        // PORTED_RVA: 0x4722a9c
        public string Key { get; }

        // PORTED_RVA: 0x4722aa4
        public IPointOfInterest Point { get; }

        // PORTED_RVA: 0x4722aac
        public SetBlackboardVector3Reward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Key = descrNode.GetString("key", "");
            Point = BuildTypedDescription<IPointOfInterest>(descrNode.GetNode("point"));
        }

        // PORTED_RVA: 0x4722b9c
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            CharacterModel character = (CharacterModel)entity;
            Vector3 value = Point.Generate(character.Context.Player, character.Context.Location, character, arguments);
            character.SetBlackboardValue(Key, value);
            return new EmptyRewardResult(Type);
        }
    }
}
