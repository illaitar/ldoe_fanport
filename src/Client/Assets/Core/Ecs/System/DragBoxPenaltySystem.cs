// PORTED_CLASS: Assets.Core.Ecs.System.DragBoxPenaltySystem
using System.Collections.Generic;
using Assets.Core.Models.DragBoxObjects;
using Assets.Core.Models.Users;

namespace Assets.Core.Ecs.System
{
    public class DragBoxPenaltySystem : RateSystem<LocationModel>
    {
        private readonly List<DragBoxObjectModel> _releasedDragBoxes = new List<DragBoxObjectModel>();

        // PORTED_RVA: 0x5b63734
        public DragBoxPenaltySystem()
            : base("drag_box_penalty", 0.5f)
        {
        }

        // PORTED_RVA: 0x5b637f8
        protected override void Update(LocationModel location, double deltaTime)
        {
            foreach (DragBoxObjectModel dragBoxObject in location.DragBoxObjects)
            {
                if (dragBoxObject.Durability > 0.0)
                {
                    dragBoxObject.UpdateDurability(1);
                }
                if (dragBoxObject.Broken && !dragBoxObject.HasBrokenReward())
                {
                    _releasedDragBoxes.Add(dragBoxObject);
                }
            }
            foreach (DragBoxObjectModel releasedDragBox in _releasedDragBoxes)
            {
                location.DragBoxObjects.RemoveItem(location.DragBoxObjects.GetIndex(releasedDragBox));
            }
            _releasedDragBoxes.Clear();
        }
    }
}
