// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ObjectAttack.LocationObjectRadiusAttackActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Any.Addressable;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.AreaField;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Location;
using Core.Models.LocationActions.ObjectAttack;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ObjectAttack
{
    public class LocationObjectRadiusAttackActionView : LocationActionView<LocationObjectRadiusAttackAction, LocationObjectRadiusAttackActionViewDescription>
    {
        private IAreaTelegraph _telegraph;

        // PORTED_RVA: 0x466f4ac
        public LocationObjectRadiusAttackActionView(GameManager manager, BattleController battleController, LocationObjectRadiusAttackAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x466f51c
        protected override void OnInit()
        {
            base.OnInit();
            if (!ViewDescription.HideTelegraphs)
            {
                InitTelegraph();
            }
        }

        // PORTED_RVA: 0x466f82c
        protected override void OnActionComplete(ILocationAction action)
        {
            if (!string.IsNullOrEmpty(ViewDescription.EffectSfx))
            {
                GameObject prefab = Manager.LoadManager.GetLoader(LoaderType.Sfx).Get<GameObject>(ViewDescription.EffectSfx);
                GameObject instance = Object.Instantiate(prefab, BattleController.LocationController.LocationContainer.LocationTransform);
                instance.transform.position = Action.Position + new Vector3(0f, 0.5f, 0f);
                SfxInstanceController sfx = instance.GetComponent<SfxInstanceController>();
                sfx.SetSelfDestruction(true);
                sfx.Play();
                if (!string.IsNullOrEmpty(ViewDescription.Sound))
                {
                    Manager.SoundManager.PlaySound(ViewDescription.Sound, instance.transform, true);
                }
            }
            else if (!string.IsNullOrEmpty(ViewDescription.Sound))
            {
                Manager.SoundManager.PlaySound(ViewDescription.Sound, Action.Position, true, 0f);
            }
        }

        // PORTED_RVA: 0x466f598
        private void InitTelegraph()
        {
            string locationId = BattleController.BattleContext.LocationModel.Description.Id;
            LocationViewDescription locationView = Manager.References.LocationsView[locationId];
            string customConfig = locationView.Verticality == LocationViewDescription.VerticalityType.MultiFloor
                ? "circle_area_effect_swamp_config"
                : null;
            _telegraph = Manager.CacheManager.Take<IAreaTelegraph>(CacheType.Object, "circle_area_field");
            _telegraph.Init(BattleController.BattleContext, Action.Position, Vector3.zero, Action.AttackDamageTime, Action.GetRadius(), 360f, null, customConfig);
        }
    }
}
