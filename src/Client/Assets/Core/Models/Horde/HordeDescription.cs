// PORTED_CLASS: Assets.Core.Models.Horde.HordeDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Identified;
using Extensions;

namespace Assets.Core.Models.Horde
{
    public class HordeDescription : Description.Description, IHordeDescription, IDescription, IIdentified
    {
        private readonly int _priority;
        private readonly int _maxAvatarCount;
        private readonly IAmount _power;
        private readonly IAmount _weightPower;
        private readonly float _width;
        private readonly string _furnitureTargetType;
        private readonly IDictionary<string, int> _wallPowerPrices;
        private readonly IDictionary<string, int> _furnitureTrapPowerPrices;
        private readonly IReward _trapReward;
        private readonly IReward _furnitureTargetReward;
        private readonly IAmount _furnitureTargetWeight;
        private readonly IRequirement _destroyBaseRequirement;

        // PORTED_RVA: 0x5dbedb4
        public int Priority => _priority;

        // PORTED_RVA: 0x5dbedbc
        public int MaxAvatarCount => _maxAvatarCount;

        // PORTED_RVA: 0x5dbedc4
        public IAmount Power => _power;

        // PORTED_RVA: 0x5dbedcc
        public IAmount WeightPower => _weightPower;

        // PORTED_RVA: 0x5dbedd4
        public float Width => _width;

        // PORTED_RVA: 0x5dbeddc
        public string FurnitureTargetType => _furnitureTargetType;

        // PORTED_RVA: 0x5dbede4
        public IDictionary<string, int> WallPowerPrices => _wallPowerPrices;

        // PORTED_RVA: 0x5dbedec
        public IDictionary<string, int> FurnitureTrapPowerPrices => _furnitureTrapPowerPrices;

        // PORTED_RVA: 0x5dbedf4
        public IReward TrapReward => _trapReward;

        // PORTED_RVA: 0x5dbedfc
        public IReward FurnitureTargetReward => _furnitureTargetReward;

        // PORTED_RVA: 0x5dbee04
        public IAmount FurnitureTargetWeight => _furnitureTargetWeight;

        // PORTED_RVA: 0x5dbee0c
        public IRequirement DestroyBaseRequirement => _destroyBaseRequirement;

        // PORTED_RVA: 0x5dbe6c8
        public HordeDescription(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            _priority = descrNode.GetInt("priority");
            _maxAvatarCount = descrNode.GetInt("max_avatar_count");
            _power = BuildTypedDescription<IAmount>(descrNode.GetNode("power"));
            _weightPower = BuildTypedDescription<IAmount>(descrNode.GetNode("weight_power"));
            _width = descrNode.GetFloat("width");
            _furnitureTargetType = descrNode.GetString("furniture_target_type", "");
            _wallPowerPrices = BuildDictionaryStringInt(descrNode.GetNode("wall_power_prices"));
            _furnitureTrapPowerPrices = BuildDictionaryStringInt(descrNode.GetNode("furniture_trap_power_prices"));
            _trapReward = BuildTypedDescription<IReward>(descrNode.GetNode("trap_reward"));
            _furnitureTargetReward = BuildTypedDescription<IReward>(descrNode.GetNode("furniture_target_reward"));
            _furnitureTargetWeight = BuildTypedDescription<IAmount>(descrNode.GetNode("furniture_target_weight"));
            _destroyBaseRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("destroy_base_requirement"));
        }

        // PORTED_RVA: 0x5dbea18
        private IDictionary<string, int> BuildDictionaryStringInt(IDictionary<string, object> descrNode)
        {
            Dictionary<string, int> dictionary = new Dictionary<string, int>();
            foreach (string key in descrNode.Keys)
            {
                dictionary.Add(key, descrNode.GetInt(key));
            }
            return dictionary;
        }
    }
}
