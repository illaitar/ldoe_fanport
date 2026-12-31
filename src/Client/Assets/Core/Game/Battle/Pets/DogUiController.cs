// PORTED_CLASS: Assets.Core.Game.Battle.Pets.DogUiController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Helpers;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Characters.Views;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Game.Battle.Pets
{
    public class DogUiController : PetUiController
    {
        private IPetInventoryStack _petStack;
        private DogGenerationController _generator;
        private CharacterModelView _modelView;
        private bool _undefinedGenderColor;

        // PORTED_RVA: 0x4a7e5b4
        protected override string AnimationTriggerName => "";

        // PORTED_RVA: 0x4a7e5f4
        public override void Init(IInventoryStack stack, GameManager manager, bool undefinedGenderColor = false)
        {
            base.Init(stack, manager, false);
            _undefinedGenderColor = undefinedGenderColor;
            _petStack = (IPetInventoryStack)stack;
            _generator = new DogGenerationController(manager.LoadManager.GetLoader(LoaderType.CharacterParts));
            _generator.Activate();
            CharacterModel model = Manager.Player.DogsModel.GetOrCreateUiDogCharacterModel(_petStack);
            _modelView = new CharacterModelView(Manager.Player.Context, model);
            UpdateBodyParts(DogViewHelper.GetGenerationData(Manager.Player.Context, _modelView.Model));
            Attach();
        }

        // PORTED_RVA: 0x4a7e9c4
        private void Attach()
        {
            _modelView.OnEquipmentChanged += OnEquipmentChanged;
        }

        // PORTED_RVA: 0x4a7ea54
        private void OnEquipmentChanged(TagInventoryCell cell)
        {
            UpdateBodyParts(DogViewHelper.GetGenerationData(Manager.Player.Context, _modelView.Model));
        }

        // PORTED_RVA: 0x4a7e980
        private void UpdateBodyParts(DogGenerationData data)
        {
            _generator.GenerateBody(Renderer, data, _undefinedGenderColor);
        }

        // PORTED_RVA: 0x4a7eabc
        public void SetSitAnimation()
        {
            Animator.Play("Sit_Idle");
        }

        // PORTED_RVA: 0x4a7eb10
        public void SetStandAnimation()
        {
            Animator.Play("Movement_Default");
        }

        // PORTED_RVA: 0x4a7eb64
        protected override DogMaterialProperties GetProperties(int propertiesIndex)
        {
            var list = GenerationContainer?.DogsSkinMaterialProperties;
            if (list == null || list.Count == 0)
            {
                return null;
            }

            int safeIndex = propertiesIndex >= 0 && propertiesIndex < list.Count ? propertiesIndex : 0;
            return list[safeIndex];
        }

        // PORTED_RVA: 0x4a7ebc4
        private void Detach()
        {
            _modelView.OnEquipmentChanged -= OnEquipmentChanged;
        }

        // PORTED_RVA: 0x4a7ec54
        public override void Dispose()
        {
            Detach();
            _generator.Deactivate();
            base.Dispose();
        }

        // PORTED_RVA: 0x4a7ec84
        public DogUiController()
        {
        }
    }
}
