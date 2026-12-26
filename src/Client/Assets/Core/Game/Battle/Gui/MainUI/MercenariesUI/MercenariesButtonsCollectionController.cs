// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI.MercenariesButtonsCollectionController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;
using Assets.Core.Game.Dialogs.Mercenaries.Descriptions;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Characters;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users;
using Framework.Legacy.Core.Either;
using Models.Model.Mercenaries.Mercenary;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI
{
    public class MercenariesButtonsCollectionController : ControllerBase
    {
        [SerializeField]
        private List<MercenaryPerkController> _mercenaryControllers;
        private GameManager _manager;
        private BattleController _battleController;
        private List<IMercenary> _mercenaries;
        private readonly List<ButtonViewModelController> _weaponPerkButtonViewModelControllers;
        private int _mercenariesCount;
        private LocationModel _location;

        // PORTED_RVA: 0x4cf72c8
        public void Init(GameManager manager, BattleController battleController, List<IMercenary> mercenaries)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _manager = manager;
            _battleController = battleController;
            _mercenaries = mercenaries;
            _location = _manager.EntityContext.Location;

            foreach (MercenaryPerkController controller in _mercenaryControllers)
            {
                controller.Container.Root.SetSafeActive(false);
            }

            foreach (CharacterModel character in _manager.EntityContext.Location.Characters)
            {
                TryAddMercenariesButton(character);
            }

            _location.Characters.Added += OnCharacterAdded;
        }

        // PORTED_RVA: 0x4cf787c
        private void OnCharacterAdded(IndexedCollection<CharacterModel, CharactersContext> collection, CharacterModel character)
        {
            TryAddMercenariesButton(character);
        }

        // PORTED_RVA: 0x4cf7740
        private void TryAddMercenariesButton(CharacterModel character)
        {
            IEither<bool, IMercenary> mercenaryEither = GetMercenaryByCharacter(character);
            if (mercenaryEither.IsLeft)
            {
                return;
            }

            AddMercenariesButton(mercenaryEither.AsRight, character);
        }

        // PORTED_RVA: 0x4cf7b30
        private void AddMercenariesButton(IMercenary mercenaryModel, CharacterModel mercenaryCharacter)
        {
            if (_mercenariesCount >= _mercenaryControllers.Count)
            {
                return;
            }

            NewMercenaryDescription mercenaryDescription = _manager.References.NewMercenariesDescription.Mercenaries[mercenaryModel.Id];
            ButtonViewModel buttonViewModel = _manager.ModelView.UiButtonsModelView.GetButton<ButtonViewModel>(mercenaryDescription.PerkButtonId);
            ButtonViewModelController viewModelController = new ButtonViewModelController(
                buttonViewModel,
                _mercenaryControllers[_mercenariesCount].Container,
                _battleController.BattleContext,
                _battleController,
                mercenaryCharacter);
            _weaponPerkButtonViewModelControllers.Add(viewModelController);
            _mercenaryControllers[_mercenariesCount].SetKey(buttonViewModel.ButtonModelStates[0].Id);
            _mercenaryControllers[_mercenariesCount].Container.Root.SetSafeActive(true);
            _mercenaryControllers[_mercenariesCount].Init(_manager, buttonViewModel);
            _mercenariesCount++;
        }

        // PORTED_RVA: 0x4cf7884
        private IEither<bool, IMercenary> GetMercenaryByCharacter(CharacterModel character)
        {
            foreach (IMercenary mercenary in _mercenaries)
            {
                if (character.AvatarDescription.Tags.Contains(mercenary.Id))
                {
                    return new Right<bool, IMercenary>(mercenary);
                }
            }

            return new Left<bool, IMercenary>(false);
        }

        // PORTED_RVA: 0x4cf7e54
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            _location.Characters.Added -= OnCharacterAdded;

            foreach (MercenaryPerkController controller in _mercenaryControllers)
            {
                controller.Dispose();
            }

            _mercenaryControllers.Clear();

            foreach (ButtonViewModelController viewModelController in _weaponPerkButtonViewModelControllers)
            {
                viewModelController.Dispose();
            }

            _weaponPerkButtonViewModelControllers.Clear();
        }

        // PORTED_RVA: 0x4cf81a4
        public MercenariesButtonsCollectionController()
        {
            _weaponPerkButtonViewModelControllers = new List<ButtonViewModelController>();
        }
    }
}
