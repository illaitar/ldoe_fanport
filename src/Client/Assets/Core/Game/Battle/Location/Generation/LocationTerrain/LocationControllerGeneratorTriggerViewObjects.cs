// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerGeneratorTriggerViewObjects
using System.Collections.Generic;
using Assets.Core.Any.Addressable;
using Assets.Core.Manager;
using Assets.Core.Models.Location;
using UnityEngine;
using TriggerController = Assets.Core.Game.Battle.Location.Triggers.LocationTriggerController;

namespace Assets.Core.Game.Battle.Location.Generation.LocationTerrain
{
    public class LocationControllerGeneratorTriggerViewObjects
    {
        // PORTED_RVA: 0x4b4c9b4
        public LocationControllerGeneratorTriggerViewObjects(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController)
        {
            Generate(locationController);
        }

        // PORTED_RVA: 0x4b56bc4
        private void Generate(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController)
        {
            List<LocationTriggerViewDescription> triggers = locationController.ViewDescription.LocationTriggers;
            LocationTriggerObjectViews triggerViews = locationController.Manager.References.LocationTriggerObjectViews;
            BundleLoader loader = locationController.Manager.LoadManager.GetLoader(LoaderType.Other);
            for (int i = 0; i < triggers.Count; i++)
            {
                LocationTriggerViewDescription triggerDesc = triggers[i];
                LocationTriggerObjectView view = triggerViews[triggerDesc.LocationTriggerViewId];
                GameObject prefab = loader.GetLoadedOrGet<GameObject>(view.PrefabBundle);
                GameObject instance = Object.Instantiate(prefab, locationController.LocationContainer.LocationTransform);
                TriggerController controller = instance.GetComponent<TriggerController>();
                instance.transform.position = new Vector3(triggerDesc.Position.x, 0f, triggerDesc.Position.z);
                instance.transform.rotation = Quaternion.Euler(0f, triggerDesc.Position.y, 0f);
                controller.Init(
                    locationController.Manager,
                    locationController.BattleController,
                    locationController.LocationModel,
                    triggerDesc.TriggerId,
                    triggerDesc.RequirementId,
                    triggerDesc.PlayerRequirementId,
                    0);
                locationController.ObjectsCollection.LocationTriggers[controller.LocationObject] = controller;
            }
        }
    }
}
