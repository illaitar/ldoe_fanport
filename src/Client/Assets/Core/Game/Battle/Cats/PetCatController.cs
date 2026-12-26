// PORTED_CLASS: Assets.Core.Game.Battle.Cats.PetCatController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace Assets.Core.Game.Battle.Cats
{
    public class PetCatController : global::Assets.Core.Game.Battle.Character.CharacterController
    {
        [SerializeField]
        private bool _isKitten;
        private CatBodyPartsController _bodyPartsController;

        // PORTED_RVA: 0x4bec288
        protected override void OnInit()
        {
            base.OnInit();
            _bodyPartsController = new CatBodyPartsController(_manager, Model, CharacterContainer.MeshRenderer, _isKitten);
            _bodyPartsController.Activate();
        }

        // PORTED_RVA: 0x4bec33c
        public override void Dispose()
        {
            _bodyPartsController.Deactivate();
            base.Dispose();
        }

        // PORTED_RVA: 0x4bec368
        public PetCatController()
        {
        }
    }
}
