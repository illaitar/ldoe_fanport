// PORTED_CLASS: Assets.Core.Models.DecorObjects.Views.LocationDoorView
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DecorObjects.Views
{
    public sealed class LocationDoorView : LocationDecorObjectView
    {
        public string ClosedNotify { get; private set; }
        public string PriceId { get; private set; }
        public string RequirementId { get; private set; }
        public string OpenSound { get; private set; }
        public string CloseSound { get; private set; }
        public string LocationObjectId { get; set; }
        public string UseRule { get; private set; }

        // PORTED_RVA: 0x5e227d4
        public LocationDoorView(string id, IDictionary<string, object> node) : base(id, node)
        {
            LocationObjectId = node.GetString("location_object_id", "");
            ClosedNotify = node.GetString("closed_notify", "");
            RequirementId = node.GetString("requirement_id", "true_requirement");
            PriceId = node.GetString("price_id", "");
            OpenSound = node.GetString("open_sound", "");
            CloseSound = node.GetString("close_sound", "");
            UseRule = node.GetString("use_rule", "");
        }
    }
}
