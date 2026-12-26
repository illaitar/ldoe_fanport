// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.UseDroneActiveSkillView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Target;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class UseDroneActiveSkillView : LocationActionView<UseDroneActiveSkill, UseDroneActiveSkillViewDescription>
    {
        private readonly int _availableState;
        private readonly int _unavailableState = 1;
        private DroneTargetController _aoeMarker;
        private UseDroneActiveSkill _action;
        private BattleController _battleController;

        // PORTED_RVA: 0x465e574
        public UseDroneActiveSkillView(GameManager manager, BattleController battleController, UseDroneActiveSkill action)
            : base(manager, battleController, action)
        {
            _action = action;
            _battleController = battleController;
            Attach();
        }

        // PORTED_RVA: 0x465e614
        private void Attach()
        {
            Action.OnUpdate += OnUpdateAction;
        }

        // PORTED_RVA: 0x465e6b8
        private void Detach()
        {
            Action.OnUpdate -= OnUpdateAction;
        }

        // PORTED_RVA: 0x465e75c
        private void CreateMarker()
        {
            if (_aoeMarker != null)
            {
                return;
            }

            DroneTargetController prefab = Manager.LoadManager.GetLoader(LoaderType.Sfx).GetComponent<DroneTargetController>(ViewDescription.AOEMarkerPrefab);
            _aoeMarker = Object.Instantiate(prefab, _battleController.LocationController.transform);
            _aoeMarker.Show(_action.CharacterModel.Position, Vector3.one);
            _aoeMarker.gameObject.SetActive(true);
        }

        // PORTED_RVA: 0x465e958
        private void OnUpdateAction(double deltaTime)
        {
            if (Action.IsWorkWithDpadComplete || Action.IsSneakThrow)
            {
                return;
            }

            CreateMarker();
            DrawMarker();
        }

        // PORTED_RVA: 0x465e99c
        private void DrawMarker()
        {
            Vector3 destinationPosition = Action.GetDestinationPosition();
            if (_aoeMarker.Container.Transform.position == destinationPosition)
            {
                return;
            }

            _aoeMarker.Container.Transform.position = destinationPosition;
            UpdateMarkerState(Action.CheckPoint(destinationPosition) ? _availableState : _unavailableState);
        }

        // PORTED_RVA: 0x465eac0
        private void DrawAvailable()
        {
            UpdateMarkerState(_availableState);
        }

        // PORTED_RVA: 0x465eaa0
        private void DrawUnavailable()
        {
            UpdateMarkerState(_unavailableState);
        }

        // PORTED_RVA: 0x465eae0
        private void UpdateMarkerState(int state)
        {
            _aoeMarker.UpdateMarkerState(state);
        }

        // PORTED_RVA: 0x465eaf8
        protected override void OnActionComplete(ILocationAction action)
        {
            Detach();
            if (_aoeMarker != null)
            {
                Object.Destroy(_aoeMarker.gameObject);
            }
        }

        // PORTED_RVA: 0x465eba8
        protected override void OnDispose()
        {
            Detach();
            base.OnDispose();
        }
    }
}
