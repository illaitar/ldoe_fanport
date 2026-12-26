// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.SetRandomSkinReward.SetRandomSkinReward
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.BoolFlags;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;
using JetBrains.Annotations;
using UnityEngine.Pool;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.SetRandomSkinReward
{
    public sealed class SetRandomSkinReward : Reward
    {
        // PORTED_RVA: 0x4739c50
        public string RandomId { get; }

        // PORTED_RVA: 0x4739c58
        public IList<WeightSkinDescription> WeightSkins { get; }

        // PORTED_RVA: 0x4739c60
        public IReward DefaultReward { get; }

        // PORTED_RVA: 0x4739c68
        // PORTED_RVA: 0x473a7c4
        public SetRandomSkinReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            RandomId = descrNode.GetString("random_id", "");
            WeightSkins = descrNode.GetNodeList("weight_skins").Select(node => new WeightSkinDescription(node)).ToList();
            DefaultReward = BuildTypedDescription<IReward>(descrNode.GetNode("default_reward"));
        }

        // PORTED_RVA: 0x4739e8c
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            WeightSkinDescription randomSkin = GetRandomSkin(entity, arguments);
            if (randomSkin == null)
            {
                return DefaultReward.Award(entity, arguments);
            }
            if (randomSkin.Skin is TransportSkinDescription transportSkin && transportSkin.ButtonFreeStatus)
            {
                entity.Context.Player.Transport.TransportPatterns.GetPattern(randomSkin.Skin.Id).SetFreeStatus();
            }
            GetSkinBoolFlag(entity.Context.Player, randomSkin).SetActive(true);
            SetSkinRewardResult result = new SetSkinRewardResult(Type, randomSkin.Skin.Id);
            result.SetViewId(ViewId);
            return result;
        }

        // PORTED_RVA: 0x473a200
        // PORTED_RVA: 0x473a994
        // PORTED_RVA: 0x473aa60
        [CanBeNull]
        private WeightSkinDescription GetRandomSkin(IEntity entity, IArguments arguments)
        {
            List<(WeightSkinDescription, double)> list = CollectionPool<List<(WeightSkinDescription, double)>, (WeightSkinDescription, double)>.Get();
            list.AddRange(
                WeightSkins
                    .Where(weightSkin => !GetSkinBoolFlag(entity.Context.Player, weightSkin).IsActive)
                    .Select(weightSkin => (weightSkin, weightSkin.Weight.Generate(entity, arguments)))
            );
            if (!list.Any())
            {
                return null;
            }
            WeightSkinDescription result = entity.Context.Player.RandomModels[RandomId].GetRandomElement(list);
            CollectionPool<List<(WeightSkinDescription, double)>, (WeightSkinDescription, double)>.Release(list);
            return result;
        }

        // PORTED_RVA: 0x473a540
        private static BoolFlag GetSkinBoolFlag(Player player, WeightSkinDescription skinDescription)
        {
            string flagId;
            if (skinDescription.Skin is BodypartSkinDescription)
            {
                flagId = player.Character.Skins.GetSkin(skinDescription.Skin.Id).Description.BoolFlagId;
            }
            else if (skinDescription.Skin is TransportSkinDescription)
            {
                flagId = player.Transport.TransportPatterns.GetPattern(skinDescription.Skin.Id).Description.RequirementFlag;
            }
            else
            {
                throw new ArgumentOutOfRangeException();
            }
            return player.BoolFlags[flagId];
        }
    }
}
