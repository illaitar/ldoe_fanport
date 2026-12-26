// PORTED_CLASS: Assets.Core.Models.Builder.Rooms.SpecializationViewDescription
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Builder.Rooms
{
    public class SpecializationViewDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x5ec25c4
        public string SpriteId { get; }

        // PORTED_RVA: 0x5ec25cc
        public Color Color { get; }

        // PORTED_RVA: 0x5ec243c
        public SpecializationViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            SpriteId = descrNode.GetString("sprite", string.Empty);
            Color = descrNode.GetColor32("color");
        }
    }
}
