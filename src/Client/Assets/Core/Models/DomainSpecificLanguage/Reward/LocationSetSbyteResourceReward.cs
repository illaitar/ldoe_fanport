// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.LocationSetSbyteResourceReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DataItems;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class LocationSetSbyteResourceReward : Reward, IResourceReward, IReward, ITyped
    {
        private readonly string _componentId;
        private readonly IAmount _amount;

        // PORTED_RVA: 0x4702bfc
        public string ResourceId => string.Empty;

        // PORTED_RVA: 0x4702c14
        public LocationSetSbyteResourceReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _componentId = descrNode.GetString("component_id", "");
            _amount = BuildTyped<IAmount>(descrNode.GetValue("amount", 0));
        }

        // PORTED_RVA: 0x4702d98
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            LocationModel locationModel = (LocationModel)entity;
            DataItem<sbyte> dataItem = GetSbyteDataItem(locationModel, entity, arguments);
            if (dataItem != null)
            {
                dataItem.SetValue((sbyte)_amount.Generate(locationModel, arguments));
            }

            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x4703100
        private void PrintLog()
        {
        }

        // PORTED_RVA: 0x4702f18
        private DataItem<sbyte> GetSbyteDataItem(LocationModel locationModel, IEntity entity, IArguments arguments = null)
        {
            if (arguments != null && arguments.ContainsKey("location_object"))
            {
                LocationObjectModel locationObject = (LocationObjectModel)arguments.GetObject("location_object");
                return locationObject.Description.Components.Get<LocationSbyteObjectComponentDescription>(_componentId).GetLocationResource(locationModel, locationObject);
            }

            return null;
        }

        // PORTED_RVA: 0x4703104
        public double GetAmount(IEntity entity, IArguments arguments = null)
        {
            return _amount.Generate(entity, arguments);
        }
    }
}
