// PORTED_CLASS: Assets.Core.Game.Battle.Gui.SlotMachine.CombinationsVariantsDialog
namespace Assets.Core.Game.Battle.Gui.SlotMachine
{
    public class CombinationsVariantsDialog : global::Assets.Core.Game.Dialogs.ModalDialogController
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Battle.Gui.SlotMachine.CombinationsVariantsContainer _container;
        private global::Assets.Core.Game.Battle.Gui.SlotMachine.CombinationsVariantsDescription _description;
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Gui.SlotMachine.CombinationVariantController> _combinationControllers =
            new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Gui.SlotMachine.CombinationVariantController>();

        // PORTED_RVA: 0x4c9a9ac
        protected override void OnInit()
        {
            _description = new global::Assets.Core.Game.Battle.Gui.SlotMachine.CombinationsVariantsDescription(_manager.References.ContentViews["slot_machine_combinations"].ParamsNode);
        }

        // PORTED_RVA: 0x4c9aa68
        protected override void OnShow()
        {
            base.OnShow();
            CreateCombinations();
            _container.Scroll.verticalNormalizedPosition = 1f;
        }

        // PORTED_RVA: 0x4c9aaa4
        private void CreateCombinations()
        {
            _combinationControllers.Clear();
            foreach (global::Assets.Core.Game.Battle.Gui.SlotMachine.CombinationVariantDescription variant in _description.CombinationVariants)
            {
                global::Assets.Core.Game.Battle.Gui.SlotMachine.CombinationVariantController controller =
                    global::UnityEngine.Object.Instantiate(_container.Prefab, _container.Content)
                        .GetComponent<global::Assets.Core.Game.Battle.Gui.SlotMachine.CombinationVariantController>();
                controller.Init(_manager, variant);
                _combinationControllers.Add(controller);
            }
        }

        // PORTED_RVA: 0x4c9ad64
        protected override void OnNativeReturn()
        {
            Hide();
        }

        // PORTED_RVA: 0x4c9ad6c
        protected override void OnDispose()
        {
            foreach (global::Assets.Core.Game.Battle.Gui.SlotMachine.CombinationVariantController controller in _combinationControllers)
            {
                controller.Dispose();
                global::UnityEngine.Object.Destroy(controller.gameObject);
            }
            _combinationControllers.Clear();
        }

        // PORTED_RVA: 0x4c9af20
        protected override global::Framework.Legacy.Core.Awaiter.IAwaiter<global::System.ValueTuple<bool, object>> GetResult()
        {
            return global::Framework.Legacy.Core.Awaiter.CompletedAwaiter.Default<global::System.ValueTuple<bool, object>>();
        }

        // PORTED_RVA: 0x4c9afb4
        public CombinationsVariantsDialog()
        {
        }
    }
}
