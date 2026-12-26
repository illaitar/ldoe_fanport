// PORTED_CLASS: Assets.Core.Game.Battle.Location.DogEnclosure.PuppyEnclosureViewController
using System.Collections.Generic;
using Assets.Core.Any.Addressable;
using Assets.Core.Helpers;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.DogEnclosure
{
    public class PuppyEnclosureViewController : DogEnclosureViewController
    {
        private readonly List<Transform> _puppiesPlayPoints;

        // PORTED_RVA: 0x4b74574
        public PuppyEnclosureViewController(GameManager manager, DogEnclosureViewContainer container, DogEnclosureViewRecord record, Transform spawnPoint, Transform instancesContainer, List<Transform> puppiesPlayPoints)
            : base(manager, container, record, spawnPoint, instancesContainer)
        {
            _puppiesPlayPoints = puppiesPlayPoints;
        }

        // PORTED_RVA: 0x4b74ce0
        protected override void InitDog()
        {
            CurrentGenerationData = DogViewHelper.GetPuppyGenerationData(_manager.Player.Context, _record.PetStack);
            CharacterGenerationContainerSO generationContainer = _manager.GameSceneManager.CurrentScene.SceneController.CharacterGeneration.GenerationContainer;
            List<DogMaterialProperties> materialProperties = generationContainer.PuppiesSkinMaterialProperties;
            BundleLoader loader = _manager.LoadManager.GetLoader(LoaderType.Other);
            MaterialPropertyBlock propertyBlock = new MaterialPropertyBlock();
            propertyBlock.SetColor(ColorProperty, generationContainer.DogGenderColors[CurrentGenerationData.Gender]);
            propertyBlock.SetTexture(MainTex, loader.Get<Texture2D>((string)materialProperties[CurrentGenerationData.Color].DogTextureAddressable.RuntimeKey));
            propertyBlock.SetTexture(MaskTex, loader.Get<Texture2D>((string)materialProperties[CurrentGenerationData.Color].MaskTextureAddressable.RuntimeKey));
            _container.InitDogDraw(_parent, _spawnPoint);
            _container.SetMaterialProperties(propertyBlock);
        }

        // PORTED_RVA: 0x4b75018
        public override void UpdateActions()
        {
            UpdatePuppyActions();
        }

        // PORTED_RVA: 0x4b7501c
        private void UpdatePuppyActions()
        {
            if (_movement != null)
            {
                if (_movement.UpdateUntilEnd())
                {
                    _movement.Dispose();
                    _movement = null;
                }
            }

            if (_movement == null)
            {
                if (_action != null)
                {
                    if (_action.UpdateUntilEnd())
                    {
                        _action.Dispose();
                        _action = null;
                    }
                }
                else if (_feed)
                {
                    _feed = false;
                    _movement = new DogEnclosureViewMovement(_container, _feedPosition);
                    _action = new DogEnclosureViewAction(_container, 1f, Random.Range(10, 20), 1f, "EatStart", "EatEnd", "", _feedRotation);
                    return;
                }
                else if (Random.value > 0.5f)
                {
                    Transform playPoint = _puppiesPlayPoints[Random.Range(5, _puppiesPlayPoints.Count)];
                    _movement = new DogEnclosureViewMovement(_container, playPoint.position);
                }
                else
                {
                    switch (Random.Range(0, 9))
                    {
                        case 0:
                            _action = new DogEnclosureViewAction(_container, Random.Range(0, 3), Random.Range(5, 8), 0f, "Wait", "", "");
                            break;
                        case 1:
                            _action = new DogEnclosureViewAction(_container, Random.Range(0, 3), Random.Range(2, 4), 0f, "BarkOnce", "", "sounds_puppy_voice5");
                            break;
                        case 2:
                            _action = new DogEnclosureViewAction(_container, Random.Range(0, 3), Random.Range(2, 4), 0f, "BarkDouble", "", "sounds_puppy_voice6_bark");
                            break;
                        case 3:
                            _action = new DogEnclosureViewAction(_container, Random.Range(1, 4), Random.Range(15, 30), Random.Range(2, 4), "SleepStart", "SleepEnd", "");
                            break;
                        case 4:
                            _action = new DogEnclosureViewAction(_container, Random.Range(1, 4), Random.Range(5, 20), Random.Range(1, 4), "SitStart", "SitEnd", "sounds_puppy_voice1");
                            break;
                        case 5:
                            _action = new DogEnclosureViewAction(_container, Random.Range(1, 4), Random.Range(11, 14), 0f, "ToyPlay0", "", "sounds_puppy_voice4");
                            break;
                        case 6:
                            _action = new DogEnclosureViewAction(_container, Random.Range(1, 4), Random.Range(13, 16), 0f, "ToyPlay1", "", "sounds_puppy_voice2");
                            break;
                        case 7:
                            _action = new DogEnclosureViewAction(_container, Random.Range(1, 4), Random.Range(10, 20), Random.Range(4, 7), "ToyPlay2Start", "ToyPlay2End", "sounds_puppy_voice3");
                            break;
                        case 8:
                            _action = new DogEnclosureViewAction(_container, Random.Range(1, 4), Random.Range(10, 20), Random.Range(5, 8), "ToyPlay3Start", "ToyPlay3End", "sounds_puppy_voice3");
                            break;
                    }
                }
            }

            _container.UpdateAnimatorSpeed();
        }
    }
}
