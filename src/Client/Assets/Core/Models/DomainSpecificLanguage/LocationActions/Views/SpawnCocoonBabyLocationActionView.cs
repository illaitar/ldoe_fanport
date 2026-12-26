// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.SpawnCocoonBabyLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any.Addressable;
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class SpawnCocoonBabyLocationActionView : LocationActionView<SpawnCocoonBabyLocationAction, SpawnCocoonBabyLocationActionViewDescription>
    {
        private GameObject _go;
        private Transform _transform;
        private Animator _animator;
        private static readonly int BabyDownKey;
        private static readonly int CocoonShotKey;

        // PORTED_RVA: 0x464e450
        static SpawnCocoonBabyLocationActionView()
        {
            BabyDownKey = Animator.StringToHash("BabyDown");
            CocoonShotKey = Animator.StringToHash("CocoonShot");
        }

        // PORTED_RVA: 0x464df24
        public SpawnCocoonBabyLocationActionView(GameManager manager, BattleController battleController, SpawnCocoonBabyLocationAction action) : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x464df94
        protected override void OnInit()
        {
            Action.OnUpdate += OnUpdate;
            GameObject prefab = Manager.LoadManager.GetLoader(LoaderType.Character).Get<GameObject>(ViewDescription.Prefab);
            _go = Object.Instantiate(prefab, Action.Position, Quaternion.identity);
            _transform = _go.transform;
            _animator = _go.GetComponentInChildren<Animator>();
            _animator.SetTrigger(CocoonShotKey);
            base.OnInit();
        }

        // PORTED_RVA: 0x464e22c
        private void OnUpdate(double delta)
        {
            if (_transform != null)
            {
                _transform.position = Action.Position;
                _transform.rotation = Action.Rotation;
            }
        }

        // PORTED_RVA: 0x464e2e0
        protected override void OnActionComplete(ILocationAction action)
        {
            _animator.SetTrigger(BabyDownKey);
            Object.Destroy(_go, 0.2f);
        }

        // PORTED_RVA: 0x464e38c
        protected override void OnDispose()
        {
            Action.OnUpdate -= OnUpdate;
            base.OnDispose();
        }
    }
}
