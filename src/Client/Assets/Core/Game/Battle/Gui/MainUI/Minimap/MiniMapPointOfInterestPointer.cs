// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Minimap.MiniMapPointOfInterestPointer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Extensions;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Location;
using Assets.Core.Models.Users;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Assets.Core.Game.Battle.Gui.MainUI.Minimap
{
    public sealed class MiniMapPointOfInterestPointer : BaseCoreController, IMiniMapPointer
    {
        private readonly MajorMinorPointOfInterestModel _model;
        private readonly MiniMapPointOfInterestPointerContainer _container;
        private readonly MiniMapPointOfInterestAreaContainer _areaContainer;
        private readonly CharacterModel _player;
        private Vector3 _pointerWorldPosition;

        // PORTED_RVA: 0x4cd2b7c
        public string Id => _model.Description.Id;

        // PORTED_RVA: 0x4cd2ba0
        // PORTED_RVA: 0x4cd2ba8
        public bool IsDisposed { get; private set; }

        // PORTED_RVA: 0x4cd2bb0
        public Vector3 PointerWorldPosition => _pointerWorldPosition;

        // PORTED_RVA: 0x4cd2bbc
        public MiniMapPointOfInterestPointer(CharacterModel player, MajorMinorPointOfInterestModel model, MiniMapPointOfInterestPointerContainer container, MiniMapPointOfInterestAreaContainer areaContainer)
        {
            _player = player;
            _model = model;
            _container = container;
            _areaContainer = areaContainer;
            IsDisposed = false;
            Activate();
        }

        // PORTED_RVA: 0x4cd2c40
        protected override void OnActivate()
        {
            _container.SetState(MiniMapPointOfInterestPointerContainer.StateType.Undefined);
            _container.SetBigSize(false);
            _pointerWorldPosition = _model.AdjustPosition(_model.Description.BoundingCircle.Origin);
            float radius = _model.Description.BoundingCircle.Radius;
            _areaContainer.SetSize(radius + radius);
            _areaContainer.SetPosition(_pointerWorldPosition);
            _areaContainer.gameObject.SetSafeActive(false);
        }

        // PORTED_RVA: 0x4cd2d58
        protected override void OnDeactivate()
        {
            if (IsDisposed)
            {
                return;
            }

            IsDisposed = true;
            Object.Destroy(_container.gameObject);
            Object.Destroy(_areaContainer.gameObject);
        }

        // PORTED_RVA: 0x4cd2e00
        public void UpdateMiniMapPointer()
        {
            _pointerWorldPosition = _model.AdjustPosition(_model.Description.BoundingCircle.Origin);
            float radius = _model.Description.BoundingCircle.Radius;
            Vector3 diff = _pointerWorldPosition - _player.Position;
            float sqrMagnitude = diff.sqrMagnitude;
            Vector3 normalized = diff.normalized;
            _container.SetPointerRotation(new Vector2(normalized.x, normalized.z));

            if (sqrMagnitude + _container.DistanceOffset < radius * radius)
            {
                _areaContainer.gameObject.SetSafeActive(true);
                _container.SetAsArea(true);
                _container.SetBigSize(false);
                MiniMapPointOfInterestPointerContainer.StateType stateType = GetStateTypeFromLoot(_model);
                _container.SetState(_model.IsCollected ? MiniMapPointOfInterestPointerContainer.StateType.Completed : stateType);
                _areaContainer.SetType(stateType);
                _areaContainer.SetCompleted(_model.IsCollected);
            }
            else
            {
                _areaContainer.gameObject.SetSafeActive(false);
                _container.SetAsArea(false);
                if (_model.IsCollected)
                {
                    _container.SetState(MiniMapPointOfInterestPointerContainer.StateType.Completed);
                }
                else
                {
                    _container.SetState(_model.IsExplored || _model.IsRevealed
                        ? GetStateTypeFromLoot(_model)
                        : MiniMapPointOfInterestPointerContainer.StateType.Undefined);
                }
            }
        }

        // PORTED_RVA: 0x4cd330c
        public void SetActivePoint(bool value)
        {
            _container.SetBigSize(value);
            if (value)
            {
                _container.transform.SetAsLastSibling();
            }
        }

        // PORTED_RVA: 0x4cd32a4
        public static MiniMapPointOfInterestPointerContainer.StateType GetStateTypeFromLoot(MajorMinorPointOfInterestModel model)
        {
            switch (model.Description.LootType)
            {
                case MajorMinorPointOfInterestDescription.Loot.Food:
                    return MiniMapPointOfInterestPointerContainer.StateType.Food;
                case MajorMinorPointOfInterestDescription.Loot.Medicament:
                    return MiniMapPointOfInterestPointerContainer.StateType.Medic;
                case MajorMinorPointOfInterestDescription.Loot.Spares:
                    return MiniMapPointOfInterestPointerContainer.StateType.Details;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        // PORTED_RVA: 0x4cd3378
        public void Dispose()
        {
            Deactivate();
        }
    }
}
