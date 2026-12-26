// PORTED_CLASS: LdoeClient.Models.HidingZoneGridModel.BaseHidingZoneGridModel
using System.Collections.Generic;
using Models.Maths;

namespace LdoeClient.Models.HidingZoneGridModel
{
    public abstract class BaseHidingZoneGridModel : IHidingZoneGridModel
    {
        public abstract bool HasHidingZoneGrid { get; }
        public abstract IEnumerable<IHidingZoneModel> Zones { get; }
        public abstract IEnumerable<(string, Vector2D, float)> ActiveCharacters { get; }

        public abstract void AddListeners();
        public abstract void RemoveListeners();
        public abstract Vector2D GetPositionByCell(int x, int y);

        // PORTED_RVA: 0x898fb70
        protected BaseHidingZoneGridModel()
        {
        }
    }
}
