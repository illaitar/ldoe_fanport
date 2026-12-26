// PORTED_CLASS: Assets.Core.Game.Battle.Cats.CatBodyPartsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using UnityEngine;

namespace Assets.Core.Game.Battle.Cats
{
    public class CatBodyPartsController : BaseCoreController
    {
        private EntityContext _context;
        private CharacterModel _model;
        private SkinnedMeshRenderer _renderer;
        private CatGenerationController _generator;
        private bool _isKitten;

        // PORTED_RVA: 0x4be4a20
        public CatBodyPartsController(GameManager manager, CharacterModel model, SkinnedMeshRenderer renderer, bool isKitten = false)
        {
            _context = manager.Player.Context;
            _model = model;
            _renderer = renderer;
            _isKitten = isKitten;
            _generator = new CatGenerationController(manager.LoadManager.GetLoader(LoaderType.CharacterParts));
        }

        // PORTED_RVA: 0x4be4bb8
        protected override void OnActivate()
        {
            _generator.Activate();
            CatViewGenerationData data = CatViewHelper.GetGenerationData(_context, _model);
            if (_isKitten)
            {
                _generator.GenerateKittenBody(_renderer, data);
            }
            else
            {
                _generator.GenerateCatBody(_renderer, data);
            }
        }

        // PORTED_RVA: 0x4be5298
        protected override void OnDeactivate()
        {
            _generator.Deactivate();
        }
    }
}
