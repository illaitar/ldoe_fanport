// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.UnpackDialog.UnpackRewardsLineController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.Descriptions;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.UnpackDialog
{
    public class UnpackRewardsLineController : ControllerBase
    {
        [SerializeField]
        private List<BunkerRewardCard> _cards;
        [SerializeField]
        private StateGraphicColor _chestRareState;

        private GameManager _manager;
        private BunkersDescription _description;
        private UnpackBunkersRewardsModelView _modelView;

        // PORTED_RVA: 0x52f819c
        public void Init(GameManager manager, BunkersDescription description, UnpackBunkersRewardsModelView modelView)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _manager = manager;
            _description = description;
            _modelView = modelView;
            foreach (BunkerRewardCard card in _cards)
            {
                card.Init(_manager);
            }
            StartCoroutine(DrawAppearsCards());
            Attach();
        }

        // PORTED_RVA: 0x52fa2b0
        private IEnumerator DrawAppearsCards()
        {
            foreach (BunkerRewardCard card in _cards)
            {
                card.Hide();
            }

            int rare = CalcRare();
            if (rare < 0)
            {
                yield break;
            }

            _chestRareState.State = rare;
            int amount = (int)Math.Round(_description.RewardsAmounts[rare].Generate(_manager.Player, _manager.EntityContext.Arguments));
            _modelView.ChangeLockState(false);
            List<Coroutine> coroutines = new List<Coroutine>();
            for (int i = 0; i < amount && i < _cards.Count; i++)
            {
                _cards[i].Show(rare, 1);
                coroutines.Add(StartCoroutine(_cards[i].PlayAppearAnimation()));
            }
            foreach (Coroutine coroutine in coroutines)
            {
                yield return coroutine;
            }
            _modelView.ChangeLockState(true);
        }

        // PORTED_RVA: 0x52fa458
        private void OnCardsOpened()
        {
            int rare = CalcRare();
            if (rare < 0)
            {
                return;
            }

            int amount = Math.Min((int)_description.RewardsAmounts[rare].Generate(_manager.Player, _manager.EntityContext.Arguments), _cards.Count);
            string poolId = _description.PoolId.GetLabel(_manager.Player, _manager.EntityContext.Arguments);
            RewardsPoolDescription rewardsPool = _description.RewardsPool[poolId];
            List<SingleRewardInfo> rewards = new List<SingleRewardInfo>(amount);
            for (int i = 0; i < amount; i++)
            {
                IReward reward = rewardsPool.Rewards[rare];
                rewards.Add(global::RewardInfoCalculator.GetInfo(reward, _manager).First());
                reward.Award(_manager.Player, _manager.EntityContext.Arguments);
            }
            StartCoroutine(AnimateOpenCardsLine(rewards));
        }

        // PORTED_RVA: 0x52fab84
        private IEnumerator AnimateOpenCardsLine(IList<SingleRewardInfo> rewards)
        {
            _modelView.ChangeLockState(false);
            for (int i = 0; i < _cards.Count && i < rewards.Count; i++)
            {
                _cards[i].SetReward(rewards[i]);
                yield return _cards[i].PlayOpenAnimation();
            }
            _modelView.ChangeLockState(true);
        }

        // PORTED_RVA: 0x52fac34
        private void OnCardsClaimed()
        {
            StartCoroutine(HideRewards());
        }

        // PORTED_RVA: 0x52fac54
        private IEnumerator HideRewards()
        {
            _modelView.ChangeLockState(false);
            List<Coroutine> coroutines = new List<Coroutine>(_cards.Count);
            foreach (BunkerRewardCard card in _cards)
            {
                coroutines.Add(StartCoroutine(card.PlayHideRewardAnimation()));
            }
            foreach (Coroutine coroutine in coroutines)
            {
                yield return coroutine;
            }
            _modelView.ChangeLockState(true);
            _modelView.CallRewardsHide();
        }

        // PORTED_RVA: 0x52face8
        private void OnRewardsHide()
        {
            StartCoroutine(DrawAppearsCards());
        }

        // PORTED_RVA: 0x52fa31c
        private void Attach()
        {
            _modelView.CardsOpened += OnCardsOpened;
            _modelView.CardsClaimed += OnCardsClaimed;
            _modelView.RewardsHide += OnRewardsHide;
        }

        // PORTED_RVA: 0x52fad08
        private void Detach()
        {
            _modelView.CardsOpened -= OnCardsOpened;
            _modelView.CardsClaimed -= OnCardsClaimed;
            _modelView.RewardsHide -= OnRewardsHide;
        }

        // PORTED_RVA: 0x52fa964
        private int CalcRare()
        {
            for (int i = 0; i < _description.RewardsAmounts.Count; i++)
            {
                if (Math.Round(_description.RewardsAmounts[i].Generate(_manager.Player, _manager.EntityContext.Arguments)) > 0.0)
                {
                    return i;
                }
            }
            return -1;
        }

        // PORTED_RVA: 0x52fae1c
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            Detach();
            StopAllCoroutines();
            foreach (BunkerRewardCard card in _cards)
            {
                card.Dispose();
            }
        }

        // PORTED_RVA: 0x52faf70
        public UnpackRewardsLineController()
        {
        }
    }
}
