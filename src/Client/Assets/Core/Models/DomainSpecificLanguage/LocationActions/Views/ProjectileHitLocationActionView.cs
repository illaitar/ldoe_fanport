// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ProjectileHitLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class ProjectileHitLocationActionView : LocationActionView<ProjectileHitLocationAction, ProjectileHitLocationActionViewDescription>
    {
        private GameObject _effect;

        // PORTED_RVA: 0x4643200
        public ProjectileHitLocationActionView(GameManager manager, BattleController battleController, ProjectileHitLocationAction action)
            : base(manager, battleController, action)
        {
            Start();
        }

        // PORTED_RVA: 0x4643278
        private void Start()
        {
            GameObject prefab = Manager.LoadManager.GetLoader(LoaderType.Sfx).Get<GameObject>(ViewDescription.EffectPath);
            _effect = global::UnityEngine.Object.Instantiate(prefab, BattleController.LocationController.LocationContainer.LocationTransform, false);
            _effect.transform.position = Action.Position;
            _effect.transform.rotation = Action.Rotation;
        }

        // PORTED_RVA: 0x46433d8
        protected override void OnActionComplete(ILocationAction action)
        {
            RemoveSfx();
        }

        // PORTED_RVA: 0x46433dc
        private void RemoveSfx()
        {
            if (!(_effect == null))
            {
                global::UnityEngine.Object.Destroy(_effect);
                _effect = null;
            }
        }

        // PORTED_RVA: 0x464347c
        protected override void OnDispose()
        {
            RemoveSfx();
            base.OnDispose();
        }
    }
}
