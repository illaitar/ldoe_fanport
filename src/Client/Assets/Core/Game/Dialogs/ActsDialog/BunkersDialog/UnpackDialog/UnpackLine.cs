// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.UnpackDialog.UnpackLine
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Any.Tween;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using I2.Loc;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.UnpackDialog
{
    public class UnpackLine : ControllerBase
    {
        [SerializeField]
        private GameObject _root;
        [SerializeField]
        private StateGraphicColor _rareState;
        [SerializeField]
        private StateCustomTextColor _textState;
        [SerializeField]
        private GameObject _checkGO;
        [SerializeField]
        private SpriteFeelAnimation _progressAnimation;
        [SerializeField]
        private CustomText _label;

        private GameManager _manager;
        private IAmount _rewardsAmount;
        private int _startRewardsAmount;

        // PORTED_RVA: 0x52f95d8
        public void Init(GameManager manager, IAmount rewardsAmount, int rare, string labelTerm)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _manager = manager;
            _rewardsAmount = rewardsAmount;
            _startRewardsAmount = CalcAmount();
            _rareState.State = rare;
            _textState.State = rare;
            _label.text = LocalizationManager.GetTermTranslation(labelTerm, true);
        }

        // PORTED_RVA: 0x52f971c
        public int CalcAmount()
        {
            return (int)Math.Round(_rewardsAmount.Generate(_manager.Player, _manager.EntityContext.Arguments));
        }

        // PORTED_RVA: 0x52f98c0
        public void Show()
        {
            if (!_root.activeSelf)
            {
                _root.SetActive(true);
            }
        }

        // PORTED_RVA: 0x52f98d0
        public void MarkCurrent()
        {
            _label.enabled = true;
            if (_checkGO.activeSelf)
            {
                _checkGO.SetActive(false);
            }
        }

        // PORTED_RVA: 0x52f9904
        public void MarkFinished()
        {
            _label.enabled = false;
            _progressAnimation.Progress.fillAmount = 1f;
            if (!_checkGO.activeSelf)
            {
                _checkGO.SetActive(true);
            }
        }

        // PORTED_RVA: 0x52f9954
        public void AnimateProgress(Action actionOnFinish = null)
        {
            _progressAnimation.Stop();
            int curAmount = CalcAmount();
            _progressAnimation.From = _progressAnimation.Progress.fillAmount;
            _progressAnimation.To = (float)(_startRewardsAmount - curAmount) / _startRewardsAmount;
            _progressAnimation.AddOnFinish(_ => actionOnFinish?.Invoke());
            _progressAnimation.Play();
        }

        // PORTED_RVA: 0x52f9a84
        public void Hide()
        {
            if (_root.activeSelf)
            {
                _root.SetActive(false);
            }
        }

        // PORTED_RVA: 0x52f9a94
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            _progressAnimation.StopAndReset();
        }

        // PORTED_RVA: 0x52f9acc
        public UnpackLine()
        {
        }
    }
}
