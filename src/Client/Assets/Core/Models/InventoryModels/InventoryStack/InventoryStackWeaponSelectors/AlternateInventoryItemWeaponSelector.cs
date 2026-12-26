// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.InventoryStackWeaponSelectors.AlternateInventoryItemWeaponSelector
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack.InventoryStackWeaponSelectors
{
    public class AlternateInventoryItemWeaponSelector : InventoryItemWeaponSelector
    {
        private readonly List<(string, IRequirement)> _weapons;

        // PORTED_RVA: 0x5da980c
        public AlternateInventoryItemWeaponSelector(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            IList<IDictionary<string, object>> weaponNodes = descrNode.GetNodeList("weapons");
            _weapons = new List<(string, IRequirement)>(weaponNodes.Count);
            foreach (IDictionary<string, object> weaponNode in weaponNodes)
            {
                IDictionary<string, object> reqNode = weaponNode.TryGetNode("requirement");
                string weaponId = weaponNode.GetString("weapon", "");
                IRequirement requirement = FactoryManager.Instance.Build<IRequirement>(reqNode.GetString("type", ""), reqNode);
                _weapons.Add((weaponId, requirement));
            }
        }

        // PORTED_RVA: 0x5da9e18
        protected override string GetWeaponId(string standardWeaponId, CharacterModel characterModel, IArguments args)
        {
            foreach ((string weaponId, IRequirement requirement) in _weapons)
            {
                if (requirement.Check(characterModel, args))
                {
                    return weaponId;
                }
            }
            return characterModel.CurrentDefaultWeaponDescription.Id;
        }
    }
}
