// PORTED_CLASS: Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.CatchUsePointCharacterExtension
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Manager;
using Assets.Core.Models.Avatar.View;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Property;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Character.ExtensionCharacterControllers
{
    public class CatchUsePointCharacterExtension : CharacterExtensionBase<ExtensionControllerDescription>
    {
        private readonly IState _state;
        private LyingObjectModel _locationObjectModel;

        // PORTED_RVA: 0x4bce484
        public CatchUsePointCharacterExtension(GameManager manager, BattleController battleController, CharacterController controller, ExtensionControllerDescription description)
            : base(manager, battleController, controller, description)
        {
            _state = _controller.Model.States["defeated"];
        }

        // PORTED_RVA: 0x4bce5b4
        protected override void OnActivate()
        {
            _state.Changed += OnStateChanged;
            OnStateChanged(_state);
        }

        // PORTED_RVA: 0x4bce7f8
        protected override void OnUpdate(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4bce6b0
        private void OnStateChanged(IState state)
        {
            if (state.Activated)
            {
                _locationObjectModel = AddObject();
            }
            else if (_locationObjectModel != null)
            {
                _battleController.Location.LocationObjects.RemoveItem(_battleController.Location.LocationObjects.GetIndex(_locationObjectModel));
            }
        }

        // PORTED_RVA: 0x4bce7fc
        private LyingObjectModel AddObject()
        {
            Vector3 rotation = _controller.Model.Rotation;
            Vector3 position = _controller.Model.Position;
            Vector3 offset = Quaternion.Euler(rotation) * new Vector3(0f, 0f, _controller.Model.AvatarDescription.SizeType == "small" ? 0.6f : 0.8f);
            LocationObjectDescription objectDescription = _manager.References.LocationObjectDescriptions["catch_use_point"];
            LyingObjectModel model = new LyingObjectModel(
                _battleController.Location.LocationObjects.GetNewUniqueIndex(),
                _manager.EntityContext,
                objectDescription,
                EmptyRaw.Default);
            model.Place(position + offset, new Vector3(rotation.x, rotation.y - 180f, rotation.z));
            model.SetProperty("character", new NonSerializableProperty<CharacterModel>(_controller.Model));
            model.Description.Components.Get<TempObjectComponentDescription>("temp").SetTemplate(_battleController.Location, model);
            _battleController.Location.LocationObjects.AddItem(model, model.UId);
            LyingObjectContainer container = (LyingObjectContainer)_battleController.LocationController.ObjectsCollection.GetLyingLocationObjectPair(model).Value.Container;
            container.UseController.UsePoint = new Vector3(_controller.Model.AvatarDescription.SizeType == "small" ? 1f : 1.2f, 0f, 0f);
            return model;
        }

        // PORTED_RVA: 0x4bced6c
        protected override void OnDeactivate()
        {
            _state.Changed -= OnStateChanged;
        }
    }
}
