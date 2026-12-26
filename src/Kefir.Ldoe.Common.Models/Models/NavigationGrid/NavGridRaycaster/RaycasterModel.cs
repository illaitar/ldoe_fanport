// PORTED_CLASS: Models.NavigationGrid.NavGridRaycaster.RaycasterModel
using Framework.Legacy.Ecs.Entity;
using Models.Model.Byte;
using Models.Model.Int;
using Models.Model.Transform;
using Models.NavigationGrid.NavGridColorsData;
using Models.Utils;

namespace Models.NavigationGrid.NavGridRaycaster
{
    public class RaycasterModel : Framework.Legacy.Ecs.Model.Model
    {
        // PORTED_RVA: 0x8b113f0
        public INavGridRaycaster NavGridRaycaster { get; }

        // PORTED_RVA: 0x8b113e8
        public RaycasterModel(string id, IEntity entity)
            : base(id, entity)
        {
        }

        // PORTED_RVA: 0x8b113f8
        public bool IsValid()
        {
            return NavGridRaycaster != null;
        }

        // PORTED_RVA: 0x8b11408
        public bool CheckVisibility(IEntity from, IEntity to)
        {
            if (NavGridRaycaster == null)
            {
                return false;
            }
            IByte navNode = from.GetNavNode();
            if (navNode == null)
            {
                return true;
            }
            ITransformModel transform = from.GetTransform();
            IInt navCell = from.GetNavCell();
            ITransformModel targetTransform = to.GetTransform();
            return !NavGridRaycaster.Raycast(transform.Position, navCell.Value, navNode.Value, targetTransform.Position, false, navNode.Value, ObstacleLayer.Static).IsContact;
        }
    }
}
