// PORTED_CLASS: LdoeClient.Models.HidingZoneGridModel.EmptyHidingZoneGridModel
using System;
using System.Collections.Generic;
using System.Linq;
using Models.Maths;

namespace LdoeClient.Models.HidingZoneGridModel
{
    public class EmptyHidingZoneGridModel : BaseHidingZoneGridModel
    {
        // PORTED_RVA: 0x898fbb8
        public override bool HasHidingZoneGrid => false;

        // PORTED_RVA: 0x898fbc0
        public override IEnumerable<IHidingZoneModel> Zones => Enumerable.Empty<IHidingZoneModel>();

        // PORTED_RVA: 0x898fc54
        public override IEnumerable<(string, Vector2D, float)> ActiveCharacters => Enumerable.Empty<(string, Vector2D, float)>();

        // PORTED_RVA: 0x898fb78
        public override void AddListeners()
        {
        }

        // PORTED_RVA: 0x898fb7c
        public override void RemoveListeners()
        {
        }

        // PORTED_RVA: 0x898fb80
        public override Vector2D GetPositionByCell(int x, int y)
        {
            throw new InvalidOperationException();
        }

        // PORTED_RVA: 0x898fce8
        public EmptyHidingZoneGridModel()
        {
        }
    }
}
