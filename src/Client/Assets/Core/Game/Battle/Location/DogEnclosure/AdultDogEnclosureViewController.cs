// PORTED_CLASS: Assets.Core.Game.Battle.Location.DogEnclosure.AdultDogEnclosureViewController
using Assets.Core.Game.Battle.Pets;
using Assets.Core.Helpers;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Characters.Views;
using Assets.Core.Models.InventoryModels.InventoryCell;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.DogEnclosure
{
    public class AdultDogEnclosureViewController : DogEnclosureViewController
    {
        private CharacterModelView _modelView;
        private DogGenerationController _generator;

        // PORTED_RVA: 0x4b70f68
        public AdultDogEnclosureViewController(GameManager manager, DogEnclosureViewContainer container, DogEnclosureViewRecord record, Transform spawnPoint, Transform instancesContainer)
            : base(manager, container, record, spawnPoint, instancesContainer)
        {
            _generator = new DogGenerationController(_manager.LoadManager.GetLoader(LoaderType.CharacterParts));
        }

        // PORTED_RVA: 0x4b710f0
        protected override void InitDog()
        {
            _generator.Activate();
            CharacterModel model = _manager.Player.DogsModel.GetOrCreateUiDogCharacterModel(_record.PetStack);
            _modelView = new CharacterModelView(_manager.Player.Context, model);
            _container.InitDogDraw(_parent, _spawnPoint);
            UpdateDog();
            _modelView.OnEquipmentChanged += OnEquipmentChanged;
        }

        // PORTED_RVA: 0x4b71358
        private void OnEquipmentChanged(TagInventoryCell obj)
        {
            UpdateDog();
        }

        // PORTED_RVA: 0x4b712c8
        private void UpdateDog()
        {
            CurrentGenerationData = DogViewHelper.GetGenerationData(_manager.Player.Context, _modelView.Model);
            _generator.GenerateBody(_container.Renderer, CurrentGenerationData);
        }

        // PORTED_RVA: 0x4b7135c
        public override void UpdateActions()
        {
            UpdateDogActions();
        }

        // PORTED_RVA: 0x4b71360
        private void UpdateDogActions()
        {
            if (_action != null)
            {
                if (_action.UpdateUntilEnd())
                {
                    _action.Dispose();
                    _action = null;
                }
            }
            else
            {
                switch (Random.Range(0, 2))
                {
                    case 0:
                        _action = new DogEnclosureViewAction(_container, Random.Range(5, 30), 5f, 0f, "Look", "", "");
                        break;
                    case 1:
                        _action = new DogEnclosureViewAction(_container, Random.Range(5, 30), Random.Range(10, 20), 5f, "LickStart", "LickEnd", "");
                        break;
                }
            }
        }

        // PORTED_RVA: 0x4b7187c
        protected override void OnDeactivate()
        {
            _modelView.OnEquipmentChanged -= OnEquipmentChanged;
            _generator.Deactivate();
            base.OnDeactivate();
        }
    }
}
