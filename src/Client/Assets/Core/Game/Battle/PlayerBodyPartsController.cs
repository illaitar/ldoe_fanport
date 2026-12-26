// PORTED_CLASS: Assets.Core.Game.Battle.PlayerBodyPartsController
using System;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Characters.Views;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;
using UnityEngine;

namespace Assets.Core.Game.Battle
{
    public class PlayerBodyPartsController
    {
        private CharacterGenerationController _generator;
        private GameManager _manager;
        private CharacterModelView _characterModelView;
        private List<SkinnedMeshRenderer> _rendererList;
        private CharacterModel _character;
        private CharacterGenerationData _currentView;
        private CharacterGenerationData? _generatedView;
        private int _lifetimeVersion;
        private bool _disposed;
        private IAwaiter<Unit> _framesWaiter = CompletedAwaiter.Default<Unit>();

        public event Action<CharacterGenerationData> Updated;

        // PORTED_RVA: 0x4a41a74
        public PlayerBodyPartsController()
        {
        }

        // PORTED_RVA: 0x4a412c8
        public void Init(GameManager manager, CharacterGenerationController generator, CharacterModelView characterModelView, List<SkinnedMeshRenderer> rendererList)
        {
            _disposed = false;
            _currentView = default;
            _lifetimeVersion++;
            _framesWaiter = CompletedAwaiter.Default<Unit>();
            _manager = manager;
            _generator = generator;
            _character = _manager.Player.Character;
            _characterModelView = characterModelView;
            _rendererList = rendererList;
            UpdateBodyparts(GetStandardViewData());
            _characterModelView.OnEquipmentChanged += OnEquipmentChanged;
            _characterModelView.UpdateBodyParts += OnUpdateBodyParts;
        }

        // PORTED_RVA: 0x4a41530
        private CharacterGenerationData GetStandardViewData()
        {
            return new CharacterGenerationData(_manager, _characterModelView, false, true, true);
        }

        // PORTED_RVA: 0x4a4163c
        public void UndressForShower()
        {
            CharacterGenerationData data = GetStandardViewData();
            data.RemoveClothes(_character.Skins, (int)_character.Gender);
            UpdateBodyparts(data);
        }

        // PORTED_RVA: 0x4a416c4
        private void OnEquipmentChanged(TagInventoryCell equipInventoryCell)
        {
            if (!equipInventoryCell.Tag.Equals("weapon") &&
                !equipInventoryCell.Tag.Equals("quick") &&
                !equipInventoryCell.Tag.Equals("second_quick"))
            {
                UpdateBodyparts(GetStandardViewData());
            }
        }

        // PORTED_RVA: 0x4a417f0
        private void OnUpdateBodyParts()
        {
            UpdateBodyparts(GetStandardViewData());
        }

        // PORTED_RVA: 0x4a4155c
        private async void UpdateBodyparts(CharacterGenerationData viewNew)
        {
            if (_disposed || _currentView.Equals(viewNew))
            {
                return;
            }

            ReleaseGeneratedBody();
            _currentView = viewNew;
            if (!_framesWaiter.IsCompleted)
            {
                return;
            }

            int lifetimeVersion = _lifetimeVersion;
            _framesWaiter = AsyncExtensions.WaitForFrames(2);
            await _framesWaiter;
            if (!_disposed && lifetimeVersion == _lifetimeVersion)
            {
                _generator.GenerateBody(_rendererList, _currentView, true, true, true);
                _generatedView = _currentView;
                CallUpdated(_currentView);
            }
        }

        // PORTED_RVA: 0x4a41858
        private void CallUpdated(CharacterGenerationData characterGenerationData)
        {
            Updated?.Invoke(characterGenerationData);
        }

        // PORTED_RVA: 0x4a418a0
        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _lifetimeVersion++;
            _characterModelView.OnEquipmentChanged -= OnEquipmentChanged;
            _characterModelView.UpdateBodyParts -= OnUpdateBodyParts;
            ReleaseGeneratedBody();
            _currentView = default;
        }

        // PORTED_RVA: 0x4a419bc
        private void ReleaseGeneratedBody()
        {
            if (_generatedView.HasValue)
            {
                _generator.ReleaseBody(_generatedView.Value, true);
                _generatedView = null;
            }
        }
    }
}
