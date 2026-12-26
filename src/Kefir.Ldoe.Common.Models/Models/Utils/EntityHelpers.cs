// PORTED_CLASS: Models.Utils.EntityHelpers
using Framework.Legacy.Ecs.Entity;
using Models.Model.Byte;
using Models.Model.Int;
using Models.Model.Transform;
using Models.NavigationGrid.NavGridRaycaster;

namespace Models.Utils
{
    public static class EntityHelpers
    {
        // PORTED_RVA: 0x8a87ed0
        public static RaycasterModel GetRaycaster(this IEntity entity)
        {
            return entity.TryGet<RaycasterModel>("navgrid_raycaster", out RaycasterModel result) ? result : null;
        }

        // PORTED_RVA: 0x8a87fc0
        public static ITransformModel GetTransform(this IEntity entity)
        {
            return entity.TryGet<ITransformModel>("t", out ITransformModel result) ? result : null;
        }

        // PORTED_RVA: 0x8a880b0
        public static IInt GetNavCell(this IEntity entity)
        {
            return entity.TryGet<IInt>("nav_cell", out IInt result) ? result : null;
        }

        // PORTED_RVA: 0x8a881a0
        public static IByte GetNavNode(this IEntity entity)
        {
            return entity.TryGet<IByte>("nav_node", out IByte result) ? result : null;
        }
    }
}
