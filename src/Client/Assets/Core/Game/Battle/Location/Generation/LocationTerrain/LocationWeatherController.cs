// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationWeatherController
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using Assets.Core.Models.Location;

namespace Assets.Core.Game.Battle.Location.Generation.LocationTerrain
{
    public sealed class LocationWeatherController : global::Assets.Core.Any.BaseCoreController
    {
        private readonly global::Assets.Core.Manager.GameManager _manager;
        private readonly global::Assets.Core.Any.SfxWeatherInstanceController _weatherSfx;
        private readonly global::Assets.Core.Game.Battle.Location.SunLight.SunLightSystem _sunLightSystem;
        private readonly global::Assets.Core.Models.Location.LocationViewDescription _locationViewDescription;
        private readonly global::System.Collections.Generic.Dictionary<global::Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.IRequirementObserver, global::Assets.Core.Models.Location.LocationWeatherSfxViewDescription> _weathers = new Dictionary<IRequirementObserver, LocationWeatherSfxViewDescription>();

        // PORTED_RVA: 0x4b64520
        public LocationWeatherController(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.Users.LocationModel location, global::Assets.Core.Any.SfxWeatherInstanceController weatherSfx, global::Assets.Core.Game.Battle.Location.SunLight.SunLightSystem sunLightSystem)
        {
            _manager = manager;
            _weatherSfx = weatherSfx;
            _sunLightSystem = sunLightSystem;
            _locationViewDescription = _manager.References.LocationsView[location.Description.Id];
        }

        // PORTED_RVA: 0x4b64658
        protected override void OnActivate()
        {
            _weatherSfx.Init(_manager);
            foreach (LocationWeatherSfxViewDescription weatherDescription in _locationViewDescription.WeatherSfx)
            {
                IRequirementObserver observer = FactoryManager.Factory.Build<IRequirementObserver>(weatherDescription.Requirement.Type, _manager.Player, weatherDescription.Requirement);
                observer.Attach();
                observer.Completed += OnWeatherRequirementCompleted;
                observer.Incompleted += OnWeatherRequirementIncomplete;
                _weathers.Add(observer, weatherDescription);
            }
            foreach (IRequirementObserver observer in _weathers.Keys)
            {
                if (observer.Check())
                {
                    SetWeather(_weathers[observer].PrefabId, true);
                }
            }
            ApplyLight();
        }

        // PORTED_RVA: 0x4b65338
        private void OnWeatherRequirementCompleted(global::Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.IRequirementObserver observer)
        {
            SetWeather(_weathers[observer].PrefabId, true);
            ApplyLight();
        }

        // PORTED_RVA: 0x4b653ac
        private void OnWeatherRequirementIncomplete(global::Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.IRequirementObserver observer)
        {
            SetWeather(_weathers[observer].PrefabId, false);
            ApplyLight();
        }

        // PORTED_RVA: 0x4b64d7c
        private void SetWeather(string weatherSfxPrefabId, bool enabled)
        {
            foreach (KeyValuePair<IRequirementObserver, LocationWeatherSfxViewDescription> pair in _weathers)
            {
                (IRequirementObserver observer, LocationWeatherSfxViewDescription weatherDescription) = pair;
                if (weatherDescription.PrefabId == weatherSfxPrefabId)
                {
                    enabled |= observer.Check();
                }
            }
            if (enabled)
            {
                if (!_weatherSfx.IsPlaying(weatherSfxPrefabId))
                {
                    _weatherSfx.Play(weatherSfxPrefabId);
                }
            }
            else
            {
                _weatherSfx.Stop(weatherSfxPrefabId);
            }
        }

        // PORTED_RVA: 0x4b64ffc
        private void ApplyLight()
        {
            foreach (KeyValuePair<IRequirementObserver, LocationWeatherSfxViewDescription> pair in _weathers)
            {
                (IRequirementObserver observer, LocationWeatherSfxViewDescription weatherDescription) = pair;
                if (!observer.Check())
                {
                    continue;
                }
                if (!string.IsNullOrEmpty(weatherDescription.DynamicLightDataAddressables))
                {
                    _sunLightSystem.ResetOverridenFixedSunLightData();
                    _sunLightSystem.SunLightSystemDataToLerp = _manager.LoadManager.GetLoader(LoaderType.Other).GetLoadedOrGet<SunLightSystemData>(weatherDescription.DynamicLightDataAddressables);
                    _sunLightSystem.NeedLightLerp = true;
                    _sunLightSystem.LightLerpValue = 1f;
                    return;
                }
                if (!string.IsNullOrEmpty(weatherDescription.FixedLightDataAddressables))
                {
                    ResetDynamicLight();
                    _sunLightSystem.OverrideFixedSunLightData(weatherDescription.FixedLightDataAddressables);
                    return;
                }
            }
            ResetDynamicLight();
            _sunLightSystem.ResetOverridenFixedSunLightData();
        }

        // PORTED_RVA: 0x4b65420
        private void ResetDynamicLight()
        {
            _sunLightSystem.SunLightSystemDataToLerp = null;
            _sunLightSystem.NeedLightLerp = false;
            _sunLightSystem.LightLerpValue = 0f;
        }

        // PORTED_RVA: 0x4b65458
        protected override void OnDeactivate()
        {
            _weatherSfx.Dispose();
            foreach (IRequirementObserver observer in _weathers.Keys)
            {
                observer.Detach();
                observer.Completed -= OnWeatherRequirementCompleted;
                observer.Incompleted -= OnWeatherRequirementIncomplete;
            }
            _weathers.Clear();
        }
    }
}
