// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.LyingStackObjectModel
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Property;

namespace Assets.Core.Models.Users.LocationObject
{
    public class LyingStackObjectModel : LyingObjectModel
    {
        // PORTED_RVA: 0x607d03c
        public LyingStackObjectModel(string uId, EntityContext context, LocationObjectDescription description, IDictionary<string, object> initNode)
            : base(uId, context, description, initNode)
        {
            _properties.Add("stack", new InventoryStackProperty(null));
        }
    }
}
