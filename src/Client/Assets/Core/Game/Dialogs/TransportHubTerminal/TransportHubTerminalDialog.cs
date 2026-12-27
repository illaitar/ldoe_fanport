// PORTED_CLASS: Assets.Core.Game.Dialogs.TransportHubTerminal.TransportHubTerminalDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.TransportHubTerminal
{
    public class TransportHubTerminalDialog : DialogController
    {
        [SerializeField]
        private TransportHubDialogContainer _container;
        private TransportHubDialogDescription _description;
        private TransportHubRewardsController _rewardsController;
        private TransportHubMapController _mapController;
        private Coroutine _loadingAnimationCoroutine;
        private readonly List<TransportHubChestController> _chestsControllers = new List<TransportHubChestController>();
        private readonly Selection<TransportHubChestDescription> _chestSelection = new Selection<TransportHubChestDescription>();

        // PORTED_RVA: 0x4dd1a74
        public override string DialogId => "transport_hub_terminal_dialog";

        // PORTED_RVA: 0x4dd1ab4
        protected override void OnInit()
        {
            _description = new TransportHubDialogDescription(Manager.References.ContentViews["transport_hub_terminal_dialog"].ParamsNode);
        }

        // PORTED_RVA: 0x4dd1b70
        protected override void OnShow()
        {
            _container.Root.SetSafeActive(true);
            _container.SetHeader(_description.HeaderName);
            _loadingAnimationCoroutine = StartCoroutine(PlayLoadingAnimation());
            InitChestControllers();
            InitRewardsController();
            InitMapController();
            SelectFirstChest();
            Attach();
        }

        // PORTED_RVA: 0x4dd1c0c
        // PORTED_RVA: 0x4dd2158
        // PORTED_RVA: 0x4dd27c0
        // PORTED_RVA: 0x4dd27c4
        // PORTED_RVA: 0x4dd28a8
        // PORTED_RVA: 0x4dd28b0
        // PORTED_RVA: 0x4dd28e8
        private IEnumerator PlayLoadingAnimation()
        {
            _container.LoadingState.State = 0;
            _container.LoadingAnimation.PlayFromStart();
            yield return _container.LoadingAnimation.WaitForPlaying();
            _container.LoadingState.State = 1;
            _loadingAnimationCoroutine = null;
        }

        // PORTED_RVA: 0x4dd1f0c
        private void InitMapController()
        {
            _mapController = new TransportHubMapController(Manager, _description.Map, _container.Map, _chestSelection);
            _mapController.Activate();
        }

        // PORTED_RVA: 0x4dd1e74
        private void InitRewardsController()
        {
            _rewardsController = new TransportHubRewardsController(Manager, _container.Rewards, _chestSelection);
            _rewardsController.Activate();
        }

        // PORTED_RVA: 0x4dd1c78
        private void InitChestControllers()
        {
            List<TransportHubChestDescription> chests = _description.GetActiveChests(Manager).ToList();
            for (int i = 0; i < chests.Count; i++)
            {
                if (i >= _container.Chests.Count)
                {
                    break;
                }

                TransportHubChestController controller = new TransportHubChestController(Manager, chests[i], _container.Chests[i], _chestSelection);
                controller.Activate();
                _chestsControllers.Add(controller);
            }
        }

        // PORTED_RVA: 0x4dd1fbc
        private void SelectFirstChest()
        {
            if (_chestsControllers.Count > 0)
            {
                _chestSelection.Item = _chestsControllers[0].Description;
            }
        }

        // PORTED_RVA: 0x4dd2180
        private void DisposeMapController()
        {
            _mapController.Deactivate();
        }

        // PORTED_RVA: 0x4dd2198
        private void DisposeChestsControllers()
        {
            foreach (TransportHubChestController controller in _chestsControllers)
            {
                controller.Deactivate();
            }
            _chestsControllers.Clear();
        }

        // PORTED_RVA: 0x4dd2308
        private void DisposeRewardsController()
        {
            _rewardsController.Deactivate();
        }

        // PORTED_RVA: 0x4dd2320
        private void StopAnimation()
        {
            if (_loadingAnimationCoroutine != null)
            {
                StopCoroutine(_loadingAnimationCoroutine);
            }
            _container.LoadingAnimation.Stop();
            _loadingAnimationCoroutine = null;
        }

        // PORTED_RVA: 0x4dd2060
        private void Attach()
        {
            _container.CloseButton.onClick.AddListener(CloseDialog);
            _container.ClaimButton.onClick.AddListener(OnClaimButton);
        }

        // PORTED_RVA: 0x4dd2378
        private void Detach()
        {
            _container.CloseButton.onClick.RemoveListener(CloseDialog);
            _container.ClaimButton.onClick.RemoveListener(OnClaimButton);
        }

        // PORTED_RVA: 0x4dd2470
        private void OnClaimButton()
        {
            TransportHubChestDescription chest = _chestSelection.Item;
            if (chest == null)
            {
                return;
            }

            if (!chest.UnlockRequirement.Check(Manager.Player, Manager.EntityContext.Arguments))
            {
                return;
            }

            chest.Reward.Award(Manager.Player, Manager.EntityContext.Arguments);
            CloseDialog();
        }

        // PORTED_RVA: 0x4dd264c
        protected override GameObject GetRoot() => _container.Root;

        // PORTED_RVA: 0x4dd2664
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x4dd266c
        protected override void OnHide()
        {
            _container.Root.SetSafeActive(false);
            InnerDispose();
        }

        // PORTED_RVA: 0x4dd269c
        private void InnerDispose()
        {
            Detach();
            StopAnimation();
            DisposeChestsControllers();
            DisposeRewardsController();
            DisposeMapController();
        }

        // PORTED_RVA: 0x4dd26e0
        protected override void OnDispose()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x4dd26e4
        public TransportHubTerminalDialog()
        {
        }
    }
}
