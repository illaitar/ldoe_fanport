// PORTED_CLASS: Assets.Core.Game.Features.StPatrickCauldron.StPatrickCauldronInfoPointsDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Game.Dialogs;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Features.StPatrickCauldron
{
    public class StPatrickCauldronInfoPointsDialog : ModalDialogController
    {
        [SerializeField]
        private StPatrickCauldronInfoPointsDialogContainer _container;
        private List<ItemInfoGroupController> _itemInfoGroupControllers = new List<ItemInfoGroupController>();

        // PORTED_RVA: 0x486511c
        protected override void OnShow()
        {
            var dialogDesc = new StPatrickCauldronInfoPointsDialogDescription(
                string.Empty,
                _manager.References.OverlayDialogs[Id].Params);
            IList<ItemGroupInfo> groups = dialogDesc.GetItemsGroupsInfos(_manager.References);
            _container.Title.text = LocalizationManager.GetTermTranslation(dialogDesc.Title, true);
            ClearGroups();

            for (int i = 0; i < groups.Count; i++)
            {
                var (_, controller) = CreateGroups(_container.GroupsParent, _container.ItemInfoPointsTemplate, groups[i]);
                _itemInfoGroupControllers.Add(controller);
            }
        }

        // PORTED_RVA: 0x48655c0
        private ValueTuple<GameObject, ItemInfoGroupController> CreateGroups(RectTransform root, GameObject groupTemplate, ItemGroupInfo groupInfo)
        {
            GameObject go = UnityEngine.Object.Instantiate(groupTemplate, root, false);
            go.SetActive(true);
            ItemInfoPointsContainer container = go.GetComponent<ItemInfoPointsContainer>();
            ItemInfoGroupController controller = new ItemInfoGroupController(_manager, container, groupInfo);
            controller.Activate();
            return new ValueTuple<GameObject, ItemInfoGroupController>(go, controller);
        }

        // PORTED_RVA: 0x4865710
        protected override void OnNativeReturn()
        {
            CallBackgroundButtonClick();
        }

        // PORTED_RVA: 0x4865720
        protected override IAwaiter<ValueTuple<bool, object>> GetResult()
        {
            return CompletedAwaiter.Default<ValueTuple<bool, object>>();
        }

        // PORTED_RVA: 0x48657b4
        protected override void OnDispose()
        {
            base.OnDispose();
            ClearGroups();
        }

        // PORTED_RVA: 0x4865418
        private void ClearGroups()
        {
            foreach (ItemInfoGroupController controller in _itemInfoGroupControllers)
            {
                controller.Deactivate();
                UnityEngine.Object.Destroy(controller.Container);
            }

            _itemInfoGroupControllers.Clear();
        }

        // PORTED_RVA: 0x48657d0
        public StPatrickCauldronInfoPointsDialog()
        {
        }
    }
}
