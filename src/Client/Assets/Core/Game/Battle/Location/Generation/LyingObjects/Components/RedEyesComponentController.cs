// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.RedEyesComponentController
using Assets.Core.Any;
using Assets.Core.Any.Addressable;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class RedEyesComponentController : LocationObjectModelComponentController<RedEyesObjectComponentDescription>
    {
        private RedEyes _redEyes;
        private readonly IState _state;
        private readonly string _redEyesAddressableId;
        private readonly CharacterController _characterController;

        // PORTED_RVA: 0x4b1b79c
        public RedEyesComponentController(BattleContext context, ILocationObjectContainer container, LocationObjectModel locationObject, RedEyesObjectComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
            CharacterModel characterModel = (CharacterModel)locationObject;
            _characterController = ((CharacterContainer)_locationObjectContainer).GetComponent<CharacterController>();
            _redEyesAddressableId = _context.References.AvatarsView[characterModel.AvatarDescription.Id].RedEyesAddressable;
            _state = characterModel.States[ComponentDescription.StateId];
        }

        // PORTED_RVA: 0x4b1b9b8
        protected override void OnInit()
        {
            OnStateChanged(_state);
            _state.Changed += OnStateChanged;
            _characterController.OnDead += OnDead;
        }

        // PORTED_RVA: 0x4b1bb10
        private void OnStateChanged(IState state)
        {
            if (state.Activated)
            {
                InitEyes();
            }
            else
            {
                DestroyEyes();
            }
        }

        // PORTED_RVA: 0x4b1bdec
        private void OnDead(CharacterController obj)
        {
            DestroyEyes();
        }

        // PORTED_RVA: 0x4b1bbd0
        private void InitEyes()
        {
            if (_redEyes != null || _characterController.IsDead)
            {
                return;
            }

            BundleLoader loader = _context.ManagerModelView.LoadManager.GetLoader(LoaderType.Other);
            RedEyes prefab = loader.GetComponent<RedEyes>(_redEyesAddressableId);
            _redEyes = Object.Instantiate(prefab, _characterController.CharacterContainer.Transfrom);
            _redEyes.Init(_characterController);
        }

        // PORTED_RVA: 0x4b1bd20
        private void DestroyEyes()
        {
            if (_redEyes == null)
            {
                return;
            }

            _redEyes.Dispose();
            Object.Destroy(_redEyes.gameObject);
            _redEyes = null;
        }

        // PORTED_RVA: 0x4b1bdf0
        protected override void OnDispose()
        {
            _state.Changed -= OnStateChanged;
            _characterController.OnDead -= OnDead;
            DestroyEyes();
        }
    }
}
