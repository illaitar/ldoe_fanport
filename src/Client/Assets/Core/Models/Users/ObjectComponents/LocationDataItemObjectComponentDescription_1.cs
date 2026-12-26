// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.LocationDataItemObjectComponentDescription`1
using System.Collections.Generic;
using Assets.Core.Models.DataItems;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public abstract class LocationDataItemObjectComponentDescription<T> : ObjectComponentDescription
    {
        protected readonly string _itemId;

        // PORTED_RVA: 0x7457f74
        public T Amount { get; protected set; }

        // PORTED_RVA: 0x7457f84
        protected LocationDataItemObjectComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _itemId = descrNode.GetString("item_id", string.Empty);
        }

        public abstract DataItem<T> GetLocationResource(LocationModel location, LocationObjectModel objectModel);

        // PORTED_RVA: 0x7458040
        public T GetAmount(LocationModel location, LocationObjectModel objectModel)
        {
            return GetLocationResource(location, objectModel).GetValue();
        }

        // PORTED_RVA: 0x7458064
        public void SetAmount(LocationModel location, LocationObjectModel objectModel, T amount)
        {
            GetLocationResource(location, objectModel).SetValue(amount);
        }

        // PORTED_RVA: 0x74580a4
        public override void SetData(LocationModel location, LocationObjectModel objectModel, IDictionary<string, object> itemNode)
        {
            SetPropertyId(location, objectModel, _itemId);
        }
    }
}
