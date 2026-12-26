// PORTED_CLASS: Assets.Core.Game.Battle.Pets.DogBodyPartsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Helpers;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Characters.Views;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryCell;
using UnityEngine;

namespace Assets.Core.Game.Battle.Pets
{
    public class DogBodyPartsController : BaseCoreController
    {
        private EntityContext _context;
        private CharacterModel _model;
        private SkinnedMeshRenderer _renderer;
        private CharacterModelView _modelView;
        private DogGenerationController _generator;

        // PORTED_RVA: 0x4a7bd68
        public DogBodyPartsController(GameManager manager, CharacterModel model, SkinnedMeshRenderer renderer)
        {
            _context = manager.Player.Context;
            _model = model;
            _renderer = renderer;
            _modelView = new CharacterModelView(_context, model);
            _generator = new DogGenerationController(manager.LoadManager.GetLoader(LoaderType.CharacterParts));
        }

        // PORTED_RVA: 0x4a7bf38
        protected override void OnActivate()
        {
            _generator.Activate();
            UpdateBodyParts(DogViewHelper.GetGenerationData(_context, _model));
            Attach();
        }

        // PORTED_RVA: 0x4a7bfdc
        private void Attach()
        {
            _modelView.OnEquipmentChanged += OnEquipmentChanged;
        }

        // PORTED_RVA: 0x4a7c06c
        private void OnEquipmentChanged(TagInventoryCell cell)
        {
            UpdateBodyParts(DogViewHelper.GetGenerationData(_context, _model));
        }

        // PORTED_RVA: 0x4a7bf98
        private void UpdateBodyParts(DogGenerationData data)
        {
            _generator.GenerateBody(_renderer, data);
        }

        // PORTED_RVA: 0x4a7c74c
        private void Detach()
        {
            _modelView.OnEquipmentChanged -= OnEquipmentChanged;
        }

        // PORTED_RVA: 0x4a7c7dc
        protected override void OnDeactivate()
        {
            Detach();
            _generator.Deactivate();
        }
    }
}
