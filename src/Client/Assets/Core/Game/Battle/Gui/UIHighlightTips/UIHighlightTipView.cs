// PORTED_CLASS: Assets.Core.Game.Battle.Gui.UIHighlightTips.UIHighlightTipView
namespace Assets.Core.Game.Battle.Gui.UIHighlightTips
{
    public class UIHighlightTipView : global::Assets.Core.Game.Battle.Gui.UIHighlightTips.HighlightTipView<global::Assets.Core.Game.Battle.Gui.UIHighlightTips.UIHighlightTipDescription>
    {
        private readonly global::System.Collections.Generic.Dictionary<global::UnityEngine.Object, global::UnityEngine.GameObject> _gameObjectsTutorial = new global::System.Collections.Generic.Dictionary<global::UnityEngine.Object, global::UnityEngine.GameObject>();
        private readonly global::System.Collections.Generic.Dictionary<global::UnityEngine.UIElements.VisualElement, global::Assets.Core.Game.Dialogs.TutorialHighlightElement> _uiToolkitHighlights = new global::System.Collections.Generic.Dictionary<global::UnityEngine.UIElements.VisualElement, global::Assets.Core.Game.Dialogs.TutorialHighlightElement>();
        private readonly global::Assets.Core.Manager.UiToolkitElementsStorage _uiToolkitElements;
        private global::UnityEngine.GameObject _prefab;

        // PORTED_RVA: 0x4c89128
        public UIHighlightTipView(global::Assets.Core.Game.Battle.Gui.UIHighlightTips.UIHighlightTipDescription highlightDescription, global::Assets.Core.Models.Entity.EntityContext context)
            : base(highlightDescription, context)
        {
            _uiToolkitElements = context.ModelView.UiToolkitElements;
        }

        // PORTED_RVA: 0x4c89250
        // PORTED_RVA: 0x4c89f90
        protected override async void OnShow()
        {
            if (HighlightDescription.UseUIStorage)
            {
                ShowUiToolkitHighlights();
            }

            _prefab = await _context.LoadManager.GetLoader(global::Assets.Core.Manager.LoaderType.Other).GetAsync<global::UnityEngine.GameObject>("prefab_TutorialAnimationButton");
            if (HighlightDescription.UseUIStorage)
            {
                global::System.Collections.Generic.ICollection<global::Assets.Core.Manager.UIElementObject> elements = global::Assets.Core.Manager.UIElementsStorage.Get(HighlightDescription.UIElementId);
                global::Assets.Core.Manager.UIElementsStorage.OnElementsAdd += UIElementsStorageOnElementsAdd;
                global::Assets.Core.Manager.UIElementsStorage.OnElementsRemove += UIElementsStorageOnElementsRemove;
                foreach (global::Assets.Core.Manager.UIElementObject element in elements)
                {
                    AddTutorialObjectToUI(element.gameObject, element.DisableMask);
                }
            }
            else
            {
                AddTutorialObjectToUI(HighlightDescription.CustomContainer, false);
            }
        }

        // PORTED_RVA: 0x4c892f8
        protected override void OnUpdate()
        {
        }

        // PORTED_RVA: 0x4c892fc
        protected override void OnHide()
        {
            global::Assets.Core.Manager.UIElementsStorage.OnElementsAdd -= UIElementsStorageOnElementsAdd;
            global::Assets.Core.Manager.UIElementsStorage.OnElementsRemove -= UIElementsStorageOnElementsRemove;
            _uiToolkitElements.OnElementsAdd -= UiToolkitElementsStorageOnElementsAdd;
            _uiToolkitElements.OnElementsRemove -= UiToolkitElementsStorageOnElementsRemove;
            foreach (global::System.Collections.Generic.KeyValuePair<global::UnityEngine.Object, global::UnityEngine.GameObject> pair in _gameObjectsTutorial)
            {
                global::UnityEngine.Object.Destroy(pair.Value);
            }

            _gameObjectsTutorial.Clear();
            foreach (global::System.Collections.Generic.KeyValuePair<global::UnityEngine.UIElements.VisualElement, global::Assets.Core.Game.Dialogs.TutorialHighlightElement> pair in _uiToolkitHighlights)
            {
                pair.Value.Detach();
            }

            _uiToolkitHighlights.Clear();
        }

        // PORTED_RVA: 0x4c89724
        protected override void OnDispose()
        {
        }

        // PORTED_RVA: 0x4c89728
        private void UIElementsStorageOnElementsRemove(global::Assets.Core.Manager.UIElementObject element)
        {
            if (_gameObjectsTutorial.Remove(element.gameObject, out global::UnityEngine.GameObject highlight))
            {
                global::UnityEngine.Object.Destroy(highlight);
            }
        }

        // PORTED_RVA: 0x4c897e0
        private void UIElementsStorageOnElementsAdd(global::Assets.Core.Manager.UIElementObject element)
        {
            if (element.Id != HighlightDescription.UIElementId || _gameObjectsTutorial.ContainsKey(element))
            {
                return;
            }

            AddTutorialObjectToUI(element.gameObject, element.DisableMask);
        }

        // PORTED_RVA: 0x4c899fc
        private void ShowUiToolkitHighlights()
        {
            _uiToolkitElements.OnElementsAdd += UiToolkitElementsStorageOnElementsAdd;
            _uiToolkitElements.OnElementsRemove += UiToolkitElementsStorageOnElementsRemove;
            foreach (global::UnityEngine.UIElements.VisualElement element in _uiToolkitElements.Get(HighlightDescription.UIElementId))
            {
                AddHighlightToUiToolkitElement(element);
            }
        }

        // PORTED_RVA: 0x4c89e90
        private void UiToolkitElementsStorageOnElementsAdd(string id, global::UnityEngine.UIElements.VisualElement element)
        {
            if (id == HighlightDescription.UIElementId)
            {
                AddHighlightToUiToolkitElement(element);
            }
        }

        // PORTED_RVA: 0x4c89f10
        private void UiToolkitElementsStorageOnElementsRemove(string id, global::UnityEngine.UIElements.VisualElement element)
        {
            if (_uiToolkitHighlights.Remove(element, out global::Assets.Core.Game.Dialogs.TutorialHighlightElement highlight))
            {
                highlight.Detach();
            }
        }

        // PORTED_RVA: 0x4c89d68
        private void AddHighlightToUiToolkitElement(global::UnityEngine.UIElements.VisualElement element)
        {
            if (element == null || _uiToolkitHighlights.ContainsKey(element))
            {
                return;
            }

            global::Assets.Core.Game.Dialogs.UiToolkitWindowContainer host = element.GetFirstAncestorOfType<global::Assets.Core.Game.Dialogs.UiToolkitWindowContainer>();
            if (host == null)
            {
                return;
            }

            global::Assets.Core.Game.Dialogs.TutorialHighlightElement highlight = new global::Assets.Core.Game.Dialogs.TutorialHighlightElement(HighlightDescription.HighlightType);
            highlight.Attach(host, element);
            _uiToolkitHighlights.Add(element, highlight);
        }

        // PORTED_RVA: 0x4c89890
        private void AddTutorialObjectToUI(global::UnityEngine.GameObject element, bool disableMask)
        {
            if (_gameObjectsTutorial.ContainsKey(element))
            {
                return;
            }

            global::UnityEngine.GameObject highlight = global::UnityEngine.Object.Instantiate(_prefab);
            global::Assets.Core.Game.Battle.Gui.UIHighlightTips.TutorialElementController controller = highlight.GetComponent<global::Assets.Core.Game.Battle.Gui.UIHighlightTips.TutorialElementController>();
            controller.SetParent(element.transform);
            controller.SetViewType((int)HighlightDescription.HighlightType);
            if (disableMask)
            {
                controller.DisableMask();
            }

            _gameObjectsTutorial.Add(element, highlight);
        }
    }
}
