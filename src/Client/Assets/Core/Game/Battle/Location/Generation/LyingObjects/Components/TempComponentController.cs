// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.TempComponentController
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class TempComponentController : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.LocationObjectModelComponentController<global::Assets.Core.Models.Users.ObjectComponents.TempObjectComponentDescription>
    {
        // PORTED_RVA: 0x4b1eb08
        public TempComponentController(global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer container, global::Assets.Core.Models.Users.LocationObject.LocationObjectModel locationObject, global::Assets.Core.Models.Users.ObjectComponents.TempObjectComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
        }

        // PORTED_RVA: 0x4b1eb80
        protected override void OnInit()
        {
            global::Assets.Core.Models.Users.ObjectComponents.TempObjectComponentDescription temp = _locationObject.Description.Components.Get<global::Assets.Core.Models.Users.ObjectComponents.TempObjectComponentDescription>("temp");
            if (!temp.IsAvailable(_context.LocationModel, _locationObject))
            {
                _context.Engine.GetSystem<global::Assets.Core.Ecs.System.ObjectsRemoveSystem>("objects_remove").Add(_locationObject);
            }
        }

        // PORTED_RVA: 0x4b1ed04
        protected override void OnDispose()
        {
        }
    }
}
