// PORTED_CLASS: Assets.Core.Models.WeaponStatAmount.WeaponStatAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Weapon;
using Extensions;

namespace Assets.Core.Models.WeaponStatAmount
{
    public abstract class WeaponStatAmount : global::Assets.Core.Models.Description.Description, IWeaponStatAmount, IDescription, IIdentified
    {
        private readonly string _type;

        // PORTED_RVA: 0x5b74d80
        public string Type => _type;

        // PORTED_RVA: 0x5b74828
        protected WeaponStatAmount(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _type = descrNode.GetString("type");
        }

        public abstract float Generate(IEntity entity, WeaponDescription weaponDescription, IInventoryStack stack, IArguments arguments = null);
    }
}
