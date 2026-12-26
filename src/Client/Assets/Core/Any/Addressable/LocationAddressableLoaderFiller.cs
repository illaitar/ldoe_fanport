// PORTED_CLASS: Assets.Core.Any.Addressable.LocationAddressableLoaderFiller
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Location;
using Assets.Core.Models.LootObjects;
using Assets.Core.Models.ResourceObjects;
using Assets.Core.Models.ResourceObjects.Views;
using Assets.Core.Models.Sync;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.LocationObject.View;

namespace Assets.Core.Any.Addressable
{
    public static class LocationAddressableLoaderFiller
    {
        // PORTED_RVA: 0x534c2f0
        public static IEnumerable<string> GetLocationAddressables(GameManager manager, LocationModel locationModel)
        {
            LocationViewDescription viewDesc = manager.References.LocationsView[locationModel.Description.Id];
            Arguments args = new Arguments(manager.Player.Context.Arguments);
            args.Set("location", locationModel);

            foreach (ResourceObjectModel resource in locationModel.ResourceObjects)
            {
                ResourceObjectView view = manager.References.ResourceObjectViews[resource.Description.Id];
                foreach (string addressable in view.Addressables)
                {
                    yield return addressable;
                }
                if (!string.IsNullOrEmpty(view.CustomMapIcon))
                {
                    yield return view.CustomMapIcon;
                }
            }

            foreach (LootObjectModel loot in locationModel.LootObjects)
            {
                yield return manager.References.LootObjectViews[loot.LootDescription.Id].Addressables[loot.PrefabIndex];
            }

            foreach (var decor in viewDesc.DecorObjects)
            {
                yield return manager.References.LocationDecorObjectViews[decor.Key].Addressable;
            }

            foreach (LocationObjectModel obj in locationModel.LocationObjects)
            {
                if (obj.Description.Type != "loot")
                {
                    yield return ((LyingObjectViewDescription)manager.References.LocationObjectsViews[obj.Description.Id]).Addressable;
                }
                else
                {
                    LootObjectModel loot = (LootObjectModel)obj;
                    yield return manager.References.LootObjectViews[loot.LootDescription.Id].Addressables[loot.PrefabIndex];
                }
            }

            GroundSettingsDescription groundSettings = locationModel.GetActiveGroundSettings();
            GroundMaterialSettings materialSettings = groundSettings.MaterialSettings;
            yield return materialSettings.GenerateGroundMaterial ? materialSettings.GroundShader : materialSettings.GroundMaterial;
            yield return materialSettings.Layer0TexPathAddressable;
            yield return materialSettings.Layer1TexPathAddressable;
            yield return materialSettings.Layer2TexPathAddressable;
            yield return materialSettings.LayerMixTexPathAddressable;
            if (materialSettings.UseCoverageSystemLayers)
            {
                yield return materialSettings.GreenChannelCoverageTexPathAddressable;
                yield return materialSettings.BlueChannelCoverageTexPathAddressable;
                yield return materialSettings.AlphaChannelCoverageTexPathAddressable;
            }
            if (!string.IsNullOrEmpty(materialSettings.LayerWetTexPathAddressable))
            {
                yield return materialSettings.LayerWetTexPathAddressable;
            }

            GrassSettings grassSettings = groundSettings.GrassSettings;
            yield return grassSettings.GrassShader;
            yield return grassSettings.GrassTexPathAddressable;
            yield return grassSettings.GrassAlphaPathAddressable;

            yield return viewDesc.GetCustomSunLightSystemDataAddressables(manager.Player, args);

            string fixedSunLight = viewDesc.GetFixedSunLightSystemDataAddressables(manager.Player, args);
            if (!string.IsNullOrEmpty(fixedSunLight))
            {
                yield return fixedSunLight;
            }

            if (!string.IsNullOrEmpty(viewDesc.SnowConfigAddressable))
            {
                yield return viewDesc.SnowConfigAddressable;
            }

            if (locationModel.Description.HidingObjectsSettings.Active)
            {
                yield return "material_SyncGrassBlitSingle";
                foreach (string material in locationModel.Description.HidingObjectsSettings.Materials)
                {
                    yield return material;
                }
            }

            foreach (LocationWeatherSfxViewDescription weatherSfx in viewDesc.WeatherSfx)
            {
                if (!string.IsNullOrEmpty(weatherSfx.DynamicLightDataAddressables))
                {
                    yield return weatherSfx.DynamicLightDataAddressables;
                }
                if (!string.IsNullOrEmpty(weatherSfx.FixedLightDataAddressables))
                {
                    yield return weatherSfx.FixedLightDataAddressables;
                }
            }

            if (locationModel.LocationCampfires.Count > 0)
            {
                yield return "prefab_Firepit_Winter";
            }

            foreach (TransportModel transport in locationModel.LocationTransports)
            {
                string prefab = manager.References.TransportViews[transport.TransportDescription.Id].PaintPatternViews[transport.PaintPattern].StaticPrefabAddressables;
                if (!string.IsNullOrEmpty(prefab))
                {
                    yield return prefab;
                }
            }

            foreach (LocationTriggerViewDescription trigger in viewDesc.LocationTriggers)
            {
                string prefabBundle = manager.References.LocationTriggerObjectViews[trigger.LocationTriggerViewId].PrefabBundle;
                if (!string.IsNullOrEmpty(prefabBundle))
                {
                    yield return prefabBundle;
                }
            }
        }

        // PORTED_RVA: 0x534c3c0
        public static IEnumerable<string> GetSyncLocationAddressables(SyncLocationViewDescription description)
        {
            GroundMaterialSettings materialSettings = description.GroundMaterialSettings;
            yield return materialSettings.GenerateGroundMaterial ? materialSettings.GroundShader : materialSettings.GroundMaterial;
            yield return description.SunLightBundleData;
            yield return description.FixedSunlightData;
            yield return materialSettings.Layer0TexPathAddressable;
            yield return materialSettings.Layer1TexPathAddressable;
            yield return materialSettings.Layer2TexPathAddressable;
            yield return materialSettings.LayerMixTexPathAddressable;
            yield return materialSettings.LayerWetTexPathAddressable;

            GrassSettings grassSettings = description.GrassSettings;
            yield return grassSettings.GrassShader;
            yield return grassSettings.GrassTexPathAddressable;
            yield return grassSettings.GrassAlphaPathAddressable;

            if (materialSettings.UseCoverageSystemLayers)
            {
                yield return materialSettings.GreenChannelCoverageTexPathAddressable;
                yield return materialSettings.BlueChannelCoverageTexPathAddressable;
                yield return materialSettings.AlphaChannelCoverageTexPathAddressable;
            }
        }
    }
}
