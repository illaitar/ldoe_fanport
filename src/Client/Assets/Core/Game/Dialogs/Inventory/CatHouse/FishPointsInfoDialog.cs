// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CatHouse.FishPointsInfoDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any.Addressable;
using Assets.Core.Manager;
using Assets.Core.Models.Dialogs;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.CatHouse
{
    public class FishPointsInfoDialog : ModalDialogController
    {
        [SerializeField]
        private FishPointsInfoDialogContainer _container;

        private readonly IDictionary<GameObject, FishGroupController> _groups = new Dictionary<GameObject, FishGroupController>();

        // PORTED_RVA: 0x51661cc
        protected override void OnShow()
        {
            OverlayDialogDescription overlayDesc = _manager.References.OverlayDialogs[Id];
            FishPointsInfoDialogDescription description = new FishPointsInfoDialogDescription(string.Empty, overlayDesc.Params);
            List<FishGroupInfoDescription> fishGroups = _manager.Player.CatsModel.GetFishGroups();
            _container.Title.text = LocalizationManager.GetTermTranslation(description.Title, true, 0, true, false, null, null, true);

            BundleLoader loader = _manager.LoadManager.GetLoader(LoaderType.Other);
            FishGroupContainer cellPrefab = loader.Get<GameObject>(description.CellPrefab).GetComponent<FishGroupContainer>();

            for (int i = 0; i < fishGroups.Count; i++)
            {
                FishGroupInfo groupInfo = fishGroups[i].GetFishGroupInfo(_manager.References);
                (GameObject go, FishGroupController controller) = CreateGroups(_container.GroupsParent, cellPrefab, groupInfo);
                _groups[go] = controller;
            }
        }

        // PORTED_RVA: 0x5166598
        private (GameObject, FishGroupController) CreateGroups(RectTransform root, FishGroupContainer cellPrefab, FishGroupInfo groupInfo)
        {
            FishGroupContainer container = Instantiate(cellPrefab, root, false);
            container.gameObject.SetActive(true);
            FishGroupController controller = new FishGroupController(_manager, container, groupInfo);
            controller.Activate();
            return (container.gameObject, controller);
        }

        // PORTED_RVA: 0x51666d8
        protected override void OnNativeReturn()
        {
            OnBackgroundButtonClick();
        }

        // PORTED_RVA: 0x51666e8
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x516677c
        protected override void OnDispose()
        {
            base.OnDispose();
            ClearGroups();
        }

        // PORTED_RVA: 0x5166798
        private void ClearGroups()
        {
            foreach (KeyValuePair<GameObject, FishGroupController> pair in _groups)
            {
                pair.Value.Deactivate();
                Destroy(pair.Key);
            }

            _groups.Clear();
        }

        // PORTED_RVA: 0x5166b14
        public FishPointsInfoDialog()
        {
        }
    }
}
