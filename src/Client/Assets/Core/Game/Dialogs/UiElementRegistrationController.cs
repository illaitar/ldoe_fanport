// PORTED_CLASS: Assets.Core.Game.Dialogs.UiElementRegistrationController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using Common.ReactCore;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class UiElementRegistrationController : IController
    {
        private readonly UiToolkitElementsStorage _storage;
        private readonly string _id;
        private readonly VisualElement _element;

        // PORTED_RVA: 0x4d50224
        public UiElementRegistrationController(UiToolkitElementsStorage storage, string id, VisualElement element)
        {
            _storage = storage;
            _id = id;
            _element = element;
        }

        // PORTED_RVA: 0x4d50284
        public void Activate()
        {
            _storage.Register(_id, _element);
        }

        // PORTED_RVA: 0x4d502a4
        public void Deactivate()
        {
            _storage.UnRegister(_id, _element);
        }
    }
}
