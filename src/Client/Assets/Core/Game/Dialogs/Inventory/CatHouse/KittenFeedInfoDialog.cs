// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CatHouse.KittenFeedInfoDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any.Addressable;
using Assets.Core.Manager;
using Assets.Core.Models.Dialogs;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.CatHouse
{
    public class KittenFeedInfoDialog : ModalDialogController
    {
        [SerializeField]
        private KittenFeedInfoDialogContainer _container;

        private readonly IDictionary<GameObject, KittenFeedGroupController> _groups = new Dictionary<GameObject, KittenFeedGroupController>();

        // PORTED_RVA: 0x5167420
        protected override void OnShow()
        {
            OverlayDialogDescription overlayDesc = _manager.References.OverlayDialogs[Id];
            KittenFeedInfoDialogDescription description = new KittenFeedInfoDialogDescription(string.Empty, overlayDesc.Params);
            Dictionary<string, IAmount> feedStacks = _manager.Player.CatsModel.GetKittenFeedStacks();
            _container.Title.text = LocalizationManager.GetTermTranslation(description.Title, true, 0, true, false, null, null, true);

            BundleLoader loader = _manager.LoadManager.GetLoader(LoaderType.Other);
            KittenFeedGroupContainer cellPrefab = loader.Get<GameObject>(description.CellPrefab).GetComponent<KittenFeedGroupContainer>();

            foreach (KeyValuePair<string, IAmount> pair in feedStacks)
            {
                KittenFeedGroupContainer container = Instantiate(cellPrefab, _container.GroupsParent, false);
                container.gameObject.SetActive(true);
                KittenFeedGroupController controller = new KittenFeedGroupController(_manager, container, pair.Key, pair.Value);
                controller.Activate();
                _groups[container.gameObject] = controller;
            }
        }

        // PORTED_RVA: 0x5167984
        protected override void OnHide()
        {
            base.OnHide();
            ClearGroups();
        }

        // PORTED_RVA: 0x5167d1c
        protected override void OnNativeReturn()
        {
            OnBackgroundButtonClick();
        }

        // PORTED_RVA: 0x5167d2c
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x5167dc0
        protected override void OnDispose()
        {
            base.OnDispose();
            ClearGroups();
        }

        // PORTED_RVA: 0x51679a0
        private void ClearGroups()
        {
            foreach (KeyValuePair<GameObject, KittenFeedGroupController> pair in _groups)
            {
                pair.Value.Deactivate();
                Destroy(pair.Key);
            }

            _groups.Clear();
        }

        // PORTED_RVA: 0x5167ddc
        public KittenFeedInfoDialog()
        {
        }
    }
}
