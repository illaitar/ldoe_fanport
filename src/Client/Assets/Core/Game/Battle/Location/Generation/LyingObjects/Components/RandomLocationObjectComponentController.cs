// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.RandomLocationObjectComponentController
using Assets.Core.Factory;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class RandomLocationObjectComponentController : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.LocationObjectModelComponentController<global::Assets.Core.Models.Users.ObjectComponents.RandomIdObjectComponentDescription>
    {
        // PORTED_RVA: 0x4b1b270
        public RandomLocationObjectComponentController(global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer container, global::Assets.Core.Models.Users.LocationObject.LocationObjectModel locationObject, global::Assets.Core.Models.Users.ObjectComponents.RandomIdObjectComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
        }

        // PORTED_RVA: 0x4b1b2e8
        protected override void OnInit()
        {
            if (ComponentDescription.CheckTrigger(_context.LocationModel, _locationObject))
            {
                return;
            }
            LocationObjectDescription description = _context.References.LocationObjectDescriptions[ComponentDescription.GetRandomId()];
            LocationObjectModel model = FactoryManager.Factory.Build<LocationObjectModel>(
                description.Type,
                _context.LocationModel.LocationObjects.GetNewUniqueIndex(),
                _context.LocationModel.Context,
                description,
                EmptyRaw.Default);
            model.Init(_context.LocationModel);
            global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.IPlacerLocationObjectContainer placerContainer = (global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.IPlacerLocationObjectContainer)_locationObjectContainer;
            model.Place(placerContainer.Placer.position, placerContainer.Placer.rotation.eulerAngles);
            _context.LocationModel.LocationObjects.AddItem(model, model.UId);
            ComponentDescription.SetTrigger(_context.LocationModel, _locationObject, true);
        }

        // PORTED_RVA: 0x4b1b798
        protected override void OnDispose()
        {
        }
    }
}
