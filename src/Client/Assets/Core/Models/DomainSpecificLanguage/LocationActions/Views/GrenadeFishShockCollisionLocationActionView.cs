// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.GrenadeFishShockCollisionLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Any;
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class GrenadeFishShockCollisionLocationActionView : LocationActionView<GrenadeFishShockCollisionLocationAction, GrenadeFishShockCollisionLocationActionViewDescription>
    {
        private const string startSfxId = "prefab_sfx_WaterImpactMedium";
        private const string explosionSfxId = "prefab_sfx_WaterImpactLarge";

        // PORTED_RVA: 0x460eb08
        public GrenadeFishShockCollisionLocationActionView(GameManager manager, BattleController battleController, GrenadeFishShockCollisionLocationAction action)
            : base(manager, battleController, action)
        {
            AttachAction();
            Start();
        }

        // PORTED_RVA: 0x460ec18
        private void Start()
        {
            GameObject prefab = Manager.LoadManager.GetLoader(LoaderType.Sfx).Get<GameObject>(startSfxId);
            GameObject instance = Object.Instantiate(prefab, BattleController.LocationController.LocationContainer.LocationTransform);
            SfxInstanceController sfx = instance.GetComponent<SfxInstanceController>();
            sfx.SetSelfDestruction(true);
            sfx.Play(Action.Position, Quaternion.identity, null);
            GameManager.Instance.SoundManager.PlaySound("sounds_fishing_grenade_water", sfx.transform);
        }

        // PORTED_RVA: 0x460eb88
        private void AttachAction()
        {
            Action.OnDelayCompleted += OnDelayCompleted;
        }

        // PORTED_RVA: 0x460ee24
        private void DetachAction()
        {
            Action.OnDelayCompleted -= OnDelayCompleted;
        }

        // PORTED_RVA: 0x460eeb4
        private void OnDelayCompleted()
        {
            GameObject prefab = Manager.LoadManager.GetLoader(LoaderType.Sfx).Get<GameObject>(explosionSfxId);
            GameObject instance = Object.Instantiate(prefab, BattleController.LocationController.LocationContainer.LocationTransform);
            SfxInstanceController sfx = instance.GetComponent<SfxInstanceController>();
            sfx.SetSelfDestruction(true);
            sfx.Play(Action.Position, Quaternion.identity, null);
            Manager.SoundManager.PlaySound("sounds_fishing_grenade_water_impact", sfx.transform);
        }

        // PORTED_RVA: 0x460f0c0
        protected override void OnActionComplete(ILocationAction action)
        {
        }

        // PORTED_RVA: 0x460f0c4
        protected override void OnDispose()
        {
            base.OnDispose();
            DetachAction();
        }
    }
}
