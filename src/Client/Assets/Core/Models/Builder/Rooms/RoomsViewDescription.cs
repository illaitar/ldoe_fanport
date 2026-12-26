// PORTED_CLASS: Assets.Core.Models.Builder.Rooms.RoomsViewDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Models.Builder.Rooms
{
    public class RoomsViewDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x5ec241c
        public float BorderWidth { get; }

        // PORTED_RVA: 0x5ec2424
        public float OffsetBorderInsideRoom { get; }

        // PORTED_RVA: 0x5ec242c
        public Descriptions<RoomsBuilderCategoriesDescription> BuilderCategories { get; }

        // PORTED_RVA: 0x5ec2434
        public Descriptions<SpecializationViewDescription> Specializations { get; }

        // PORTED_RVA: 0x5ebd750
        public RoomsViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            BorderWidth = descrNode.GetFloat("border_width", 0f);
            OffsetBorderInsideRoom = descrNode.GetFloat("offset_border_inside_room", 0f);

            BuilderCategories = new Descriptions<RoomsBuilderCategoriesDescription>();
            foreach (var pair in descrNode.TryGetNode("builder_categories"))
            {
                var item = new RoomsBuilderCategoriesDescription(pair.Key, (IDictionary<string, object>)pair.Value);
                BuilderCategories.Add(item.Id, item);
            }

            Specializations = new Descriptions<SpecializationViewDescription>();
            foreach (var pair in descrNode.TryGetNode("specializations"))
            {
                var item = new SpecializationViewDescription(pair.Key, (IDictionary<string, object>)pair.Value);
                Specializations.Add(item.Id, item);
            }
        }
    }
}
