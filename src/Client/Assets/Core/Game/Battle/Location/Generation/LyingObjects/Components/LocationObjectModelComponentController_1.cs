// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.LocationObjectModelComponentController`1
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public abstract class LocationObjectModelComponentController<T> : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.ObjectComponentControllerBase<T, global::Assets.Core.Models.Users.LocationObject.LocationObjectModel> where T : global::Assets.Core.Models.Users.ObjectComponents.IObjectComponentDescription
    {
        // PORTED_RVA: 0x745a8e0
        protected LocationObjectModelComponentController(global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer container, global::Assets.Core.Models.Users.LocationObject.LocationObjectModel locationObject, T componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
        }
    }
}
