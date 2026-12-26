// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.BunkerCardsCollectionController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.Descriptions;
using Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.LevelupAnimations;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Resources;
using Assets.Core.Factory;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog
{
    public class BunkerCardsCollectionController : ControllerBase
    {
        [SerializeField]
        private List<BunkerRewardCard> _nextCardsControllers;
        [SerializeField]
        private List<BunkerRewardCard> _receivedCardsControllers;
        [SerializeField]
        private List<NewCardAnimationController> _bigCards;
        [SerializeField]
        private float _timeBetweenFinishCardsMovements;
        [SerializeField]
        private float _shiftTime;
        [SerializeField]
        private List<float> _cardsPositionsX;

        private GameManager _manager;
        private BunkersDescription _description;
        private BunkersDialogModelView _modelView;
        private IExperienceResource _experience;
        private IList<int> _receivedCards;

        // PORTED_RVA: 0x52ed574
        public void Init(GameManager manager, BunkersDescription description, BunkersDialogModelView modelView)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _manager = manager;
            _description = description;
            _modelView = modelView;
            _experience = _description.GetExperienceResource(_manager.Player);
            foreach (BunkerRewardCard nextCard in _nextCardsControllers)
            {
                nextCard.Init(_manager);
                nextCard.CardClicked += OnCardClicked;
            }
            foreach (BunkerRewardCard receivedCard in _receivedCardsControllers)
            {
                receivedCard.Init(_manager);
                receivedCard.CardClicked += OnCardClicked;
            }
            foreach (NewCardAnimationController bigCard in _bigCards)
            {
                bigCard.Init();
                bigCard.Hide();
            }
            UpdateView();
            Attach();
        }

        // PORTED_RVA: 0x52edb54
        private void UpdateView()
        {
            _receivedCards = new List<int>(_description.RewardsAmounts.Count);
            for (int i = 0; i < _description.RewardsAmounts.Count && i < _receivedCardsControllers.Count; i++)
            {
                _receivedCards.Add((int)_description.RewardsAmounts[i].Generate(_manager.Player, _manager.EntityContext.Arguments));
            }
            DrawCards(GetNextCards(), _nextCardsControllers);
            DrawCards(_receivedCards, _receivedCardsControllers);
        }

        // PORTED_RVA: 0x52ee608
        private void OnCardClicked(int rare)
        {
            string poolId = _description.PoolId.GetLabel(_manager.Player, _manager.EntityContext.Arguments);
            RewardsPoolDescription rewardsPool = _description.RewardsPool[poolId];
            if (rewardsPool.Rewards.Count <= rare)
            {
                return;
            }

            IRewardInfo rewardInfo = FactoryManager.Factory.Build<IRewardInfo>(rewardsPool.Rewards[rare].Type, new object[]
            {
                _manager,
                rewardsPool.Rewards[rare]
            });
            Dictionary<string, object> param = new Dictionary<string, object>();
            param.Add("cell_prefab_addressable", _description.PreviewRewardCellAddressable);
            param.Add("reward_info", rewardInfo);
            param.Add("title", LocalizationManager.GetTermTranslation(_description.PreviewRewardsTitle, true));
            param.Add("description", string.Format(LocalizationManager.GetTermTranslation(_description.PreviewRewardsDescription, true), _receivedCards[rare]));
            param.Add("rare_state", rare);
            param.Add("rare_label", LocalizationManager.GetTermTranslation(_description.PreviewRewardsRareLabels[rare], true));
            _manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams("bunker_rewards_preview_dialog", param));
        }

        // PORTED_RVA: 0x52eed48
        private void OnLevelUp(IList<int> addedCards, IList<int> nextCards)
        {
            for (int i = 0; i < _receivedCards.Count; i++)
            {
                _receivedCards[i] += addedCards[i];
            }
            StartCoroutine(AnimateDrawNextCards(nextCards));
            StartCoroutine(AnimateDrawReceivedCards(addedCards));
        }

        // PORTED_RVA: 0x52eef9c
        private IEnumerator AnimateDrawNextCards(IList<int> nextCards)
        {
            yield return HideCards(_nextCardsControllers);
            yield return AddNewCards(nextCards, _nextCardsControllers);
        }

        // PORTED_RVA: 0x52ef0d4
        private IEnumerator HideCards(List<BunkerRewardCard> cards)
        {
            List<Coroutine> coroutines = new List<Coroutine>(cards.Count);
            foreach (BunkerRewardCard card in cards)
            {
                coroutines.Add(StartCoroutine(card.PlayHideCardAnimation()));
            }
            foreach (Coroutine coroutine in coroutines)
            {
                yield return coroutine;
            }
        }

        // PORTED_RVA: 0x52ef184
        private IEnumerator AddNewCards(IList<int> cardsAmounts, List<BunkerRewardCard> cardsControllers)
        {
            for (int i = 0; i < cardsControllers.Count; i++)
            {
                if (i < cardsAmounts.Count && cardsAmounts[i] > 0)
                {
                    cardsControllers[i].Show(i, cardsAmounts[i]);
                    yield return cardsControllers[i].PlayNewCardAnimation();
                }
                else
                {
                    cardsControllers[i].Hide();
                }
            }
        }

        // PORTED_RVA: 0x52edf00
        private IList<int> GetNextCards()
        {
            string poolId = _description.BunkerChestRewardsId.GetLabel(_manager.Player, _manager.EntityContext.Arguments);
            BunkerChestRewardsDescription chestRewards = _description.BunkerChestRewards[poolId];
            if (!_experience.IsMaxLevel && _experience.CurrentLevelIndex < chestRewards.ViewRewardsOfBunkerLevels.Count)
            {
                return chestRewards.ViewRewardsOfBunkerLevels[_experience.CurrentLevelIndex];
            }

            foreach (BunkerRewardCard nextCard in _nextCardsControllers)
            {
                nextCard.Hide();
            }
            return new List<int>();
        }

        // PORTED_RVA: 0x52ef024
        private IEnumerator AnimateDrawReceivedCards(IList<int> addedCards)
        {
            yield return AppearCards(addedCards);
            List<(int, float, float)> newCards = CalcNewBigCardInfo(addedCards);
            List<Coroutine> coroutines = new List<Coroutine>(newCards.Count);
            for (int i = 0; i < newCards.Count; i++)
            {
                if (i > 0)
                {
                    yield return new WaitForSeconds(_timeBetweenFinishCardsMovements + newCards[i].Item3 - newCards[i - 1].Item3);
                }

                int rare = newCards[i].Item1;
                int newAmount = _receivedCards[rare];
                int oldAmount = newAmount - addedCards[rare];
                coroutines.Add(StartCoroutine(MoveCard(rare, newCards[i].Item2, oldAmount, newAmount, newCards[i].Item3)));
            }
            foreach (Coroutine coroutine in coroutines)
            {
                yield return coroutine;
            }
        }

        // PORTED_RVA: 0x52ef288
        private List<(int, float, float)> CalcNewBigCardInfo(IList<int> addedCards)
        {
            List<(int, float, float)> result = new List<(int, float, float)>();
            for (int i = 0; i < addedCards.Count; i++)
            {
                if (addedCards[i] > 0)
                {
                    int receivedCount = _receivedCards.Count(amount => amount > 0);
                    float positionX = _cardsPositionsX[Math.Max(_cardsPositionsX.Count - receivedCount, i)];
                    float duration = _bigCards[i].CalcDuration(positionX);
                    result.Add((i, positionX, duration));
                }
            }
            return result;
        }

        // PORTED_RVA: 0x52ef6ac
        private IEnumerator AppearCards(IList<int> cards)
        {
            List<Coroutine> coroutines = new List<Coroutine>();
            for (int i = 0; i < _bigCards.Count; i++)
            {
                if (i < cards.Count && cards[i] != 0)
                {
                    coroutines.Add(StartCoroutine(_bigCards[i].Appear(i)));
                }
                else
                {
                    _bigCards[i].Hide();
                }
            }
            foreach (Coroutine coroutine in coroutines)
            {
                yield return coroutine;
            }
        }

        // PORTED_RVA: 0x52ef75c
        private IEnumerator MoveCard(int rare, float positionX, int oldAmount, int newAmount, float duration)
        {
            List<Coroutine> coroutines = new List<Coroutine>();
            coroutines.Add(StartCoroutine(_bigCards[rare].MoveTo(positionX, 0f)));
            if (oldAmount == 0)
            {
                coroutines.Add(StartCoroutine(ShowInvisibleCard(rare, duration - _shiftTime)));
            }
            foreach (Coroutine coroutine in coroutines)
            {
                yield return coroutine;
            }

            _receivedCardsControllers[rare].Show(rare, oldAmount < 2 ? 1 : oldAmount);
            _receivedCardsControllers[rare].SetCanvasAlpha(1f);
            coroutines.Clear();
            coroutines.Add(StartCoroutine(_bigCards[rare].AnimationHide()));
            coroutines.Add(StartCoroutine(_receivedCardsControllers[rare].PlayCountAppearAnimation(oldAmount, newAmount)));
            foreach (Coroutine coroutine in coroutines)
            {
                yield return coroutine;
            }
        }

        // PORTED_RVA: 0x52ef830
        private IEnumerator ShowInvisibleCard(int rare, float waitTime)
        {
            yield return new WaitForSeconds(waitTime);
            _receivedCardsControllers[rare].SetCanvasAlpha(0f);
            _receivedCardsControllers[rare].Show(rare, 1);
        }

        // PORTED_RVA: 0x52ee3d4
        private void DrawCards(IList<int> cards, List<BunkerRewardCard> controllers)
        {
            for (int i = 0; i < controllers.Count; i++)
            {
                if (i < cards.Count && cards[i] > 0)
                {
                    controllers[i].Show(i, cards[i]);
                }
                else
                {
                    controllers[i].Hide();
                }
            }
        }

        // PORTED_RVA: 0x52ef9d0
        private void OnNeedViewUpdate()
        {
            UpdateView();
        }

        // PORTED_RVA: 0x52eddec
        private void Attach()
        {
            _modelView.OnLevelUp += OnLevelUp;
            _modelView.ForceViewUpdate += OnNeedViewUpdate;
            _modelView.RewardsUnlocked += OnNeedViewUpdate;
        }

        // PORTED_RVA: 0x52efbbc
        private void Detach()
        {
            _modelView.OnLevelUp -= OnLevelUp;
            _modelView.ForceViewUpdate -= OnNeedViewUpdate;
            _modelView.RewardsUnlocked -= OnNeedViewUpdate;
        }

        // PORTED_RVA: 0x52efeb8
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            Detach();
            StopAllCoroutines();
            foreach (NewCardAnimationController bigCard in _bigCards)
            {
                bigCard.Dispose();
            }
            foreach (BunkerRewardCard nextCard in _nextCardsControllers)
            {
                nextCard.CardClicked -= OnCardClicked;
                nextCard.Dispose();
            }
            foreach (BunkerRewardCard receivedCard in _receivedCardsControllers)
            {
                receivedCard.CardClicked -= OnCardClicked;
                receivedCard.Dispose();
            }
        }

        // PORTED_RVA: 0x52f03c8
        public BunkerCardsCollectionController()
        {
        }
    }
}
