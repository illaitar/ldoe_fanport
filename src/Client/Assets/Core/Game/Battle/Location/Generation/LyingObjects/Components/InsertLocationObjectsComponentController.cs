// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.InsertLocationObjectsComponentController
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class InsertLocationObjectsComponentController : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.LocationObjectModelComponentController<global::Assets.Core.Models.Users.ObjectComponents.InsertLocationObjectsComponentDescription>
    {
        // PORTED_RVA: 0x4b0e3e4
        public InsertLocationObjectsComponentController(global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer container, global::Assets.Core.Models.Users.LocationObject.LocationObjectModel locationObject, global::Assets.Core.Models.Users.ObjectComponents.InsertLocationObjectsComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
        }

        // PORTED_RVA: 0x4b0e45c
        protected override void OnInit()
        {
            if (ComponentDescription.CheckTrigger(_context.LocationModel, _locationObject))
            {
                return;
            }
            global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.IInsertLocationObjectContainer container = (global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.IInsertLocationObjectContainer)_locationObjectContainer;
            int count = container.InsertPlaces.Length;
            List<Transform> places = container.InsertPlaces.ToList();
            for (int i = 0; i < count; i++)
            {
                Transform place = places[Random.Range(0, places.Count)];
                places.Remove(place);
                if (!ComponentDescription.TryPlaceLocationObject(_context, place.position, place.rotation.eulerAngles))
                {
                    break;
                }
            }
            ComponentDescription.SetTrigger(_context.LocationModel, _locationObject, true);
        }

        // PORTED_RVA: 0x4b0e734
        protected override void OnDispose()
        {
        }
    }
}
