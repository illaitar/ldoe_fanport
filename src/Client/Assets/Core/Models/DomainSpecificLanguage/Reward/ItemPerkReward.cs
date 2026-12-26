// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ItemPerkReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Effect;
using Assets.Core.Models.Effects;
using Assets.Core.Models.Entity;
using Assets.Core.Models.PlayerPerks;
using Assets.Core.Models.Users;
using Client.Models.References;
using Extensions;
using UnityEngine.Pool;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ItemPerkReward : Reward
    {
        private readonly string _perk;
        private readonly int _grade;

        // PORTED_RVA: 0x46f9d40
        public ItemPerkReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _perk = descrNode.GetString("perk", string.Empty);
            _grade = descrNode.GetInt("grade", 0);
        }

        // PORTED_RVA: 0x46f9e04
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            if (!entity.Context.References.ItemsPerks.TryGetValue(_perk, out ItemsPerkDescription perkDescription)
                || !TryGetGrade(perkDescription, out string gradeKey, out IReward reward))
            {
                return EmptyRewardResult.Instance;
            }
            if (entity.Context.References.Effects.ContainsKey(gradeKey))
            {
                RemoveOtherPerksOfGroup(entity, perkDescription);
            }
            IRewardResult result = reward.Award(entity, arguments);
            string category = perkDescription.AnalyticsCategory;
            if (!string.IsNullOrEmpty(category))
            {
                int duration = FindEffectDuration(result);
                string locationId = entity.Context.Location == null ? string.Empty : entity.Context.Location.Id;
                entity.Context.AnalyticsManager.CustomTrack(true, true, category, "get_buff", string.Format("{0}_{1}", _perk, _grade), duration, locationId);
            }
            return result;
        }

        // PORTED_RVA: 0x46fa278
        private bool TryGetGrade(ItemsPerkDescription perk, out string gradeKey, out IReward reward)
        {
            foreach (KeyValuePair<string, ItemPerkGradeDescription> pair in perk.Grades)
            {
                if (pair.Value.Grade == _grade)
                {
                    gradeKey = pair.Key;
                    reward = pair.Value.Reward;
                    return true;
                }
            }
            gradeKey = null;
            reward = null;
            return false;
        }

        // PORTED_RVA: 0x46fa444
        private static void RemoveOtherPerksOfGroup(IEntity entity, ItemsPerkDescription perk)
        {
            if (perk.Group == null)
            {
                return;
            }
            using (CollectionPool<HashSet<string>, string>.Get(out HashSet<string> effectIds))
            {
                foreach (ItemsPerkDescription otherPerk in entity.Context.References.ItemsPerks.Values)
                {
                    if (otherPerk.Id != perk.Id && otherPerk.Group == perk.Group)
                    {
                        foreach (string gradeKey in otherPerk.Grades.Keys)
                        {
                            effectIds.Add(gradeKey);
                        }
                    }
                }
                Player player = entity.Context.Player;
                RemoveEffects(player.Effects, effectIds);
                if (player.Character != null)
                {
                    RemoveEffects(player.Character.Effects, effectIds);
                }
            }
        }

        // PORTED_RVA: 0x46fa9bc
        private static int FindEffectDuration(IRewardResult result)
        {
            Stack<IRewardResult> stack = new Stack<IRewardResult>();
            stack.Push(result);
            while (stack.Count > 0)
            {
                IRewardResult current = stack.Pop();
                if (current is EffectRewardResult effectResult && effectResult.Effect is ITimeEffect timeEffect)
                {
                    return (int)timeEffect.Duration;
                }
                if (current is CompositeRewardResult compositeResult)
                {
                    for (int i = compositeResult.RewardResults.Count - 1; i >= 0; i--)
                    {
                        stack.Push(compositeResult.RewardResults[i]);
                    }
                }
            }
            return 0;
        }

        // PORTED_RVA: 0x46facec
        private static void RemoveEffects(IEffects effects, HashSet<string> effectIds)
        {
            using (CollectionPool<List<IEffect>, IEffect>.Get(out List<IEffect> toRemove))
            {
                foreach (IEffect effect in effects)
                {
                    if (effectIds.Contains(effect.Description.Id))
                    {
                        toRemove.Add(effect);
                    }
                }
                foreach (IEffect effect in toRemove)
                {
                    effects.Remove(effect);
                }
            }
        }

        // PORTED_RVA: 0x46fb3a4
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            if (string.IsNullOrEmpty(_perk))
            {
                logFunc(this, "perk field is empty");
                return false;
            }
            if (!references.ItemsPerks.ContainsKey(_perk))
            {
                logFunc(this, "Item perk '" + _perk + "' doesn't exist");
                return false;
            }
            foreach (ItemPerkGradeDescription grade in references.ItemsPerks[_perk].Grades.Values)
            {
                if (grade.Grade == _grade)
                {
                    return ((Reward)grade.Reward).Validate(references, logFunc, args);
                }
            }
            logFunc(this, string.Format("Item perk '{0}' has no grade {1}", _perk, _grade));
            return false;
        }
    }
}
