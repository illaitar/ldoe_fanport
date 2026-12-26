// PORTED_CLASS: LdoeClient.Models.Builder.BuilderSelectorModel
using System;

namespace LdoeClient.Models.Builder
{
    public class BuilderSelectorModel : IBuilderSelectorModel
    {
        private readonly BuilderModel _builderModel;

        // PORTED_RVA: 0x89f1304
        public event Action<string, bool> Shown;

        // PORTED_RVA: 0x89f1464
        public event Action Hidden;

        // PORTED_RVA: 0x89f159c
        public BuilderSelectorModel(BuilderModel builderModel)
        {
            _builderModel = builderModel;
        }

        // PORTED_RVA: 0x89f15cc
        private void OnCreated(bool edit)
        {
            TryAddModelListeners();
            Hide();
            Show();
        }

        // PORTED_RVA: 0x89f1838
        private void OnCleared(bool isRemoved)
        {
            TryRemoveModelListeners();
            Hide();
        }

        // PORTED_RVA: 0x89f15fc
        private void TryAddModelListeners()
        {
            if (_builderModel.BuilderObjectModel is BuilderEditObjectModel editObjectModel)
            {
                editObjectModel.EditModeChanged += OnEditModeChanged;
            }
        }

        // PORTED_RVA: 0x89f1868
        private void TryRemoveModelListeners()
        {
            if (_builderModel.BuilderObjectModel is BuilderEditObjectModel editObjectModel)
            {
                editObjectModel.EditModeChanged -= OnEditModeChanged;
            }
        }

        // PORTED_RVA: 0x89f1980
        private void OnEditModeChanged(bool edit)
        {
            if (edit)
            {
                Hide();
            }
            else
            {
                Show();
            }
        }

        // PORTED_RVA: 0x89f19a4
        private void OnModeChanged(bool isEnable)
        {
            if (isEnable)
            {
                Enable();
            }
            else
            {
                Disable();
            }
        }

        // PORTED_RVA: 0x89f19b0
        private void Enable()
        {
            AddBuilderListeners();
        }

        // PORTED_RVA: 0x89f19b4
        private void Disable()
        {
            TryRemoveModelListeners();
            RemoveBuilderListeners();
            CallHide();
        }

        // PORTED_RVA: 0x89f1730
        private void Show()
        {
            if (_builderModel.BuilderObjectModel is BuilderEntityEditObjectModel entityEditModel)
            {
                CallShown(entityEditModel.EntityId, false);
            }
            else if (_builderModel.BuilderObjectModel is BuilderSlotEditObjectModel slotEditModel)
            {
                CallShown(slotEditModel.EntityId, true);
            }
        }

        // PORTED_RVA: 0x89f1714
        private void Hide()
        {
            CallHide();
        }

        // PORTED_RVA: 0x89f1b8c
        private void CallShown(string entityId, bool isSlot)
        {
            Shown?.Invoke(entityId, isSlot);
        }

        // PORTED_RVA: 0x89f1bac
        private void CallHide()
        {
            Hidden?.Invoke();
        }

        // PORTED_RVA: 0x89f19ec
        private void AddBuilderListeners()
        {
            _builderModel.BuilderObjectCreated += OnCreated;
            _builderModel.BuilderObjectCleared += OnCleared;
        }

        // PORTED_RVA: 0x89f1abc
        private void RemoveBuilderListeners()
        {
            _builderModel.BuilderObjectCreated -= OnCreated;
            _builderModel.BuilderObjectCleared -= OnCleared;
        }

        // PORTED_RVA: 0x89f1bc8
        public void AddListeners()
        {
            _builderModel.ModeChanged += OnModeChanged;
        }

        // PORTED_RVA: 0x89f1c50
        public void RemoveListeners()
        {
            _builderModel.ModeChanged -= OnModeChanged;
            Disable();
        }
    }
}
