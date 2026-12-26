// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ChangeLightLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Location.SunLight;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public sealed class ChangeLightLocationActionView : LocationActionView<DurationLocationAction, ChangeLightLocationActionViewDescription>
    {
        private readonly SunLightSystem _sunLightController;
        private readonly AnimationCurve _lightCurve;

        // PORTED_RVA: 0x45f374c
        public ChangeLightLocationActionView(GameManager manager, BattleController battleController, DurationLocationAction action)
            : base(manager, battleController, action)
        {
            _sunLightController = battleController.SunLightController;
            _sunLightController.SunLightSystemDataToLerp = GetLightData();
            _sunLightController.NeedLightLerp = true;
            _lightCurve = manager.References.CurveReferences.GetByKey(ViewDescription.CurveId);
            Action.OnUpdate += UpdateLight;
        }

        // PORTED_RVA: 0x45f38c4
        private SunLightSystemData GetLightData()
        {
            return Manager.LoadManager.GetLoader(LoaderType.Other).Get<SunLightSystemData>(ViewDescription.LightDataAddressables);
        }

        // PORTED_RVA: 0x45f3944
        private void UpdateLight(double deltaTime)
        {
            float progress = Mathf.Clamp01(1f - Action.Timer / Action.Description.Duration);
            _sunLightController.LightLerpValue = _lightCurve.Evaluate(progress);
        }

        // PORTED_RVA: 0x45f39d4
        protected override void OnActionComplete(ILocationAction action)
        {
            Action.OnUpdate -= UpdateLight;
        }
    }
}
