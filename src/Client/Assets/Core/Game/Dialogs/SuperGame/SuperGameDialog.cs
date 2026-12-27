// PORTED_CLASS: Assets.Core.Game.Dialogs.SuperGame.SuperGameDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Game.Dialogs.SuperGame.Descriptions;
using Assets.Core.Manager;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.SuperGame
{
    public class SuperGameDialog : ModalDialogController
    {
        public SuperGameDialogContainer Container;
        private bool _isWinner;
        private GameObject _go;
        private GameTable _gameTable;
        private SuperGameSetup _setup;
        private SuperGameViewModel _viewModel;
        private IList<string> _stackIds;
        private IList<string> _rewardAmounts;
        private SuperGameDialogViewDescription _view;

        // PORTED_RVA: 0x4dd9bfc
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x4dd9c00
        protected override void OnShow()
        {
            Container.Root.SetActive(true);
            Container.CloseButton.onClick.AddListener(OnCloseClick);
            string contentViewId = GetParam<string>("content_view");
            _view = new SuperGameDialogViewDescription(_manager.References.ContentViews[contentViewId].ParamsNode);
            _viewModel = new SuperGameViewModel(_manager, _view);
            _stackIds = _viewModel.GetPoolStackIds(4);
            _rewardAmounts = _viewModel.GetPoolRewardAmounts(4);
            for (int i = 0; i < Container.Rewards.Length; i++)
            {
                if (i < _stackIds.Count && i < _rewardAmounts.Count)
                {
                    Container.Rewards[i].gameObject.SetSafeActive(true);
                    Container.Rewards[i].Init(_manager, _stackIds[i], _rewardAmounts[i]);
                }
                else
                {
                    Container.Rewards[i].gameObject.SetSafeActive(false);
                }
            }
            GameObject prefab = _manager.LoadManager.GetLoader(LoaderType.Dialogs).Get<GameObject>("prefab_SuperGameDecor");
            _go = UnityEngine.Object.Instantiate(prefab, new Vector3(1000f, 0f, 0f), Quaternion.identity);
            _gameTable = _go.GetComponent<GameTable>();
            _gameTable.Init(_manager, _viewModel.GetCoins());
            _gameTable.Win += OnWin;
            _gameTable.OpenCoin += OnOpenCoin;
            _setup = new SuperGameSetup(_manager);
            _setup.Init();
            LinkRewardsPositionToGameTable();
            _isWinner = false;
        }

        // PORTED_RVA: 0x4ddbaf0
        private void LinkRewardsPositionToGameTable()
        {
            Vector3 screenPos = _gameTable.Camera.WorldToScreenPoint(_gameTable.ListPoint.position);
            Container.ListRewardsRect.position = new Vector3(screenPos.x, screenPos.y, Container.ListRewardsRect.position.z);
        }

        // PORTED_RVA: 0x4ddbb74
        private void OnOpenCoin(GameCoinType coinType, int count)
        {
            Container.Rewards[(int)coinType].SetOpenedCount(count);
        }

        // PORTED_RVA: 0x4ddbc34
        private void OnWin(GameCoinType coinType, double delay)
        {
            _isWinner = true;
            _viewModel.GetReward();
            float wait = Mathf.Max(0f, (float)(delay - _manager.TsNow.Now));
            StartCoroutine(DelayedRewardDialog(wait));
        }

        // PORTED_RVA: 0x4ddbf3c
        private IEnumerator DelayedRewardDialog(float delay)
        {
            yield return new WaitForSeconds(delay + 3f);
            SuperGameRewardDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<SuperGameRewardDialog>("super_game_reward");
            dialog.AddOnConfirm(OnRewardDialogConfirmed);
            dialog.Setup(_view, _viewModel.GetRewardView());
            dialog.Show();
        }

        // PORTED_RVA: 0x4ddbfe0
        private void OnRewardDialogConfirmed(bool result)
        {
            Hide();
        }

        // PORTED_RVA: 0x4ddbfe8
        protected override void OnHide()
        {
            Container.Root.SetActive(false);
            GetParam<Action>("close_action")?.Invoke();
            _setup.Dispose();
            InnerDispose();
        }

        // PORTED_RVA: 0x4ddc3bc
        protected override IAwaiter<ValueTuple<bool, object>> GetResult()
        {
            return CompletedAwaiter.Default<ValueTuple<bool, object>>();
        }

        // PORTED_RVA: 0x4ddc450
        protected override void OnConfirmButtonClick()
        {
            OnCloseClick();
        }

        // PORTED_RVA: 0x4ddc5ac
        protected override void OnBackgroundButtonClick()
        {
            OnCloseClick();
        }

        // PORTED_RVA: 0x4ddc5b0
        protected override void OnNativeReturn()
        {
            OnCloseClick();
        }

        // PORTED_RVA: 0x4ddc454
        private void OnCloseClick()
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            if (!_isWinner)
            {
                YesNoDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<YesNoDialog>("yes_no");
                if (!dialog.IsShow)
                {
                    dialog.Setup("skip_super_game_dialog");
                    dialog.AddOnConfirm(OnClose);
                    dialog.Show();
                }
            }
        }

        // PORTED_RVA: 0x4ddc5b4
        private void OnClose(bool result)
        {
            if (result)
            {
                _viewModel.SkipReward();
                Hide();
            }
        }

        // PORTED_RVA: 0x4ddc160
        private void InnerDispose()
        {
            StopAllCoroutines();
            Container.CloseButton.onClick.RemoveListener(OnCloseClick);
            if (_gameTable != null)
            {
                _gameTable.Win -= OnWin;
                _gameTable.OpenCoin -= OnOpenCoin;
                _gameTable.Dispose();
                _gameTable = null;
            }
            if (_go != null)
            {
                UnityEngine.Object.Destroy(_go);
            }
            foreach (SuperGameReward reward in Container.Rewards)
            {
                reward.Dispose();
            }
        }

        // PORTED_RVA: 0x4ddc70c
        protected override void OnDispose()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x4ddc710
        public SuperGameDialog()
        {
        }
    }
}
