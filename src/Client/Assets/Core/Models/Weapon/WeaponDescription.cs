// PORTED_CLASS: Assets.Core.Models.Weapon.WeaponDescription
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.CharacterImpacts;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Entity;
using Client.Models.Filters.Characters;
using Extensions;

namespace Assets.Core.Models.Weapon
{
    public sealed class WeaponDescription : global::Assets.Core.Models.Description.Description
    {
        public enum PenetrationType
        {
            ElementalArmor = 0,
        }

        public ICharacterFilter SelfRewardFilter;
        public ICharacterFilter TargetRewardFilter;
        private readonly IAmount _durabilityPrice;
        private readonly DoublePrivate _attackDamageTime;
        private readonly IDictionary<string, IAmount> _stats = new Dictionary<string, IAmount>();

        // PORTED_RVA: 0x5b78ef4
        public float AttackDamageTime => (float)_attackDamageTime.GetValue();

        public float AttackEndingTime { get; }
        public IAmount TargetDurabilityPrice { get; }
        public WeaponHitStateSelector HitStates { get; }
        public string AttackAction { get; }
        public string AttackFromBikeAction { get; }
        public bool CanAttackFromBike { get; }
        public IRequirement CriticalCharacterRequirement { get; }
        public IRequirement CriticalTargetRequirement { get; }
        public IRequirement WeaponRoundRequirement { get; }
        public IRequirement AttackRequirement { get; }
        public IAmount CriticalModifier { get; }
        public ICharacterImpactModifierDescription[] Modifiers { get; }
        public IAmount ArmorPenetrationModifier { get; }
        public IAmount CleanlinessPenalty { get; }
        public IAmount Danger { get; }
        public IReward SelfReward { get; }
        public IReward TargetReward { get; }
        public IReward WeaponFatigueReward { get; }
        public bool LookAtTarget { get; }
        public HashSet<PenetrationType> IgnoredPenetrationTypes { get; }

        // PORTED_RVA: 0x5b78fb8
        public WeaponDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _attackDamageTime = new DoublePrivate(descrNode.GetFloat("attack_damage_time"));
            AttackEndingTime = descrNode.GetFloat("attack_ending_time");
            _durabilityPrice = BuildTypedDescription<IAmount>(descrNode.GetValue("durability_price", 1));
            TargetDurabilityPrice = BuildTypedDescription<IAmount>(descrNode.GetValue("target_durability_price", 1));
            HitStates = BuildTypedDescription<WeaponHitStateSelector>(descrNode.GetNode("hit_states"));
            CleanlinessPenalty = BuildTypedDescription<IAmount>(descrNode.GetValue("cleanliness_penalty", 0));
            AttackAction = descrNode.GetString("attack_action");

            IDictionary<string, object> roundReqNode = descrNode.TryGetNode("weapon_round_requirement");
            _ = roundReqNode.Count;
            WeaponRoundRequirement = BuildTypedDescription<IRequirement>(roundReqNode);
            AttackRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("attack_requirement"));
            CriticalCharacterRequirement = BuildTypedDescription<IRequirement>(descrNode.GetNode("critical_character_requirement"));
            CriticalTargetRequirement = BuildTypedDescription<IRequirement>(descrNode.GetNode("critical_target_requirement"));
            CriticalModifier = BuildTypedDescription<IAmount>(descrNode.GetValue<object>("critical_modifier"));

            IList<IDictionary<string, object>> modifiersList = descrNode.GetNodeList("weapon_modifiers");
            Modifiers = new ICharacterImpactModifierDescription[modifiersList.Count];
            int index = 0;
            foreach (IDictionary<string, object> modifierNode in modifiersList)
            {
                Modifiers[index] = BuildTypedDescription<ICharacterImpactModifierDescription>(modifierNode);
                index++;
            }

            ArmorPenetrationModifier = BuildTypedDescription<IAmount>(descrNode.GetValue("armor_penetration_modifier", 0));
            SelfReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("self_reward"));
            TargetReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("target_reward"));
            SelfRewardFilter = BuildTypedDescription<ICharacterFilter>(descrNode.TryGetNode("self_reward_filter"));
            TargetRewardFilter = BuildTypedDescription<ICharacterFilter>(descrNode.TryGetNode("target_reward_filter"));
            if (descrNode.ContainsKey("weapon_fatigue_reward"))
            {
                WeaponFatigueReward = BuildTypedDescription<IReward>(descrNode.GetNode("weapon_fatigue_reward"));
            }

            Danger = BuildTypedDescription<IAmount>(descrNode.GetValue("danger", 0));
            IDictionary<string, object> statsNode = descrNode.TryGetNode("stats");
            foreach (KeyValuePair<string, object> pair in statsNode)
            {
                _stats.Add(pair.Key, BuildTypedDescription<IAmount>(statsNode.GetValue(pair.Key, 1)));
            }

            LookAtTarget = descrNode.GetBool("look_at_target", true);
            AttackFromBikeAction = descrNode.GetString("attack_from_bike_action");
            CanAttackFromBike = descrNode.GetBool("can_attack_from_bike");
            IgnoredPenetrationTypes = CreateIgnoredPenetrationTypes(descrNode.GetStringList("ignored_penetration_types"));

            // PORTED_RVA: 0x5b7a1a0
            static HashSet<PenetrationType> CreateIgnoredPenetrationTypes(List<string> stringList)
            {
                HashSet<PenetrationType> set = new HashSet<PenetrationType>(stringList.Count);
                foreach (string value in stringList)
                {
                    PenetrationType item = value.AsEnum<PenetrationType>().AssertIsTrue("Parameter 'ignored_penetration_types' has value '" + value + "' that must be specified");
                    set.Add(item);
                }

                return set;
            }
        }

        // PORTED_RVA: 0x5b7a3f4
        public int GetDurabilityPrice(IEntity entity, IArguments args = null)
        {
            return (int)_durabilityPrice.Generate(entity, args);
        }

        // PORTED_RVA: 0x5b748ec
        public float GetStat(string stat, IEntity entity, IArguments args = null)
        {
            if (!_stats.ContainsKey(stat))
            {
                return 0f;
            }

            return (float)_stats[stat].Generate(entity, args);
        }
    }
}
