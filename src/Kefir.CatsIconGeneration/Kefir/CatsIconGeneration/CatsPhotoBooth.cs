// PORTED_CLASS: Kefir.CatsIconGeneration.CatsPhotoBooth
using Assets.Core.Any.Addressable;
using Assets.Core.Game.Battle.Cats;
using Kefir.DynamicIcons;
using UnityEngine;

namespace Kefir.CatsIconGeneration
{
    public class CatsPhotoBooth : PhotoBooth<CatViewGenerationData>, IPhotoBoothResolver
    {
        [SerializeField]
        private Transform _placeholder;

        [SerializeField]
        private CatUiController _cat;

        [SerializeField]
        private Material[] _materials;

        [SerializeField]
        private bool _useCatGenerationController = true;

        private CatGenerationController _catGenerator;

        // PORTED_RVA: 0x88a8f60
        public CatsPhotoBooth()
        {
        }

        // PORTED_RVA: 0x65cbb8c
        public IPhotoBooth<T> Get<T>(string id)
        {
            return (IPhotoBooth<T>)this;
        }

        // PORTED_RVA: 0x88a8db8
        private void Start()
        {
            _catGenerator = new CatGenerationController(new BundleLoader(""));
            _catGenerator.Activate();
            _cat.SetSitAnimation();
        }

        // PORTED_RVA: 0x88a8e8c
        public override void Prepare(CatViewGenerationData descriptor)
        {
            _cat.SetSitAnimation();
            if (_useCatGenerationController)
            {
                _cat.Renderer.enabled = false;
                _catGenerator.GenerateCatBody(_cat.Renderer, descriptor);
                _cat.Renderer.enabled = true;
            }
            else
            {
                _cat.Renderer.material = _materials[descriptor.Color];
            }
        }
    }
}
