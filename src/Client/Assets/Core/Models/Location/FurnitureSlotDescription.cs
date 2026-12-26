// PORTED_CLASS: Assets.Core.Models.Location.FurnitureSlotDescription
using System;
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Location
{
    public sealed class FurnitureSlotDescription
    {
        private const string _drawFallback = "draw";

        // PORTED_RVA: 0x5cf2220
        public BuilderPlaceDescription Place { get; }

        // PORTED_RVA: 0x5cf2230
        public ValueTuple<int, int> Position => Place.Position;

        // PORTED_RVA: 0x5cf2238
        public int Rotation => Place.Rotation;

        // PORTED_RVA: 0x5cf2240
        public string Pool { get; }

        // PORTED_RVA: 0x5cf2248
        public string PinnedEntry { get; }

        // PORTED_RVA: 0x5cf2250
        public string PinRequirementId { get; }

        // PORTED_RVA: 0x5cf2258
        public SlotPinFallback PinFallback { get; }

        // PORTED_RVA: 0x5cedff8
        public FurnitureSlotDescription(IDictionary<string, object> descrNode)
        {
            Place = new BuilderPlaceDescription(descrNode, out _);
            Pool = descrNode.GetString("pool", string.Empty);
            PinnedEntry = descrNode.GetString("pinned_entry", string.Empty);
            PinRequirementId = descrNode.GetString("pin_requirement_id", string.Empty);
            string fallback = descrNode.GetString("pin_fallback", _drawFallback);
            PinFallback = (fallback == _drawFallback || string.IsNullOrEmpty(fallback))
                ? SlotPinFallback.Draw
                : SlotPinFallback.None;
        }
    }
}
