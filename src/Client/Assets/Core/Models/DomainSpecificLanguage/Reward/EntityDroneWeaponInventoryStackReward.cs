// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.EntityDroneWeaponInventoryStackReward
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class EntityDroneWeaponInventoryStackReward : Reward
    {
        private readonly string _inventoriesFieldId;
        private readonly KeyValuePair<string, object>[] _additionalData;

        // PORTED_RVA: 0x46e8544
        public EntityDroneWeaponInventoryStackReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _inventoriesFieldId = descrNode.GetString("inventory", "inventories");
            _additionalData = RawNodeSnapshot.Snapshot(descrNode.TryGetNode("additional_data"));
        }

        // PORTED_RVA: 0x46e8618
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IEither<IValue, WeaponInventoryStack> result = entity.Context.Player.Drone.GetCurrentDroneWeaponStack();
            if (result.IsLeft)
            {
                throw new Exception(result.AsLeft.AsString());
            }
            WeaponInventoryStack stack = result.AsRight;
            stack.SetAdditionalData(RawNodeSnapshot.BuildReadOnlyDictionary(_additionalData));
            GetInventories(entity, arguments).Add(stack);
            return new LimitedInventoryStackRewardResult(Type, stack.Id, 1, 0);
        }

        // PORTED_RVA: 0x46e8960
        private IInventories GetInventories(IEntity entity, IArguments arguments = null)
        {
            return entity.Get<IInventories>(_inventoriesFieldId);
        }
    }
}
