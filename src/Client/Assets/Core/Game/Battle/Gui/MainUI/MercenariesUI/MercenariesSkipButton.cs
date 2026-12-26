// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI.MercenariesSkipButton
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Extensions;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI
{
    public class MercenariesSkipButton : ControllerBase
    {
        [SerializeField]
        private GameObject _root;
        [SerializeField]
        private Button _skipButton;
        private GameManager _manager;
        private IReward _skipReward;

        // PORTED_RVA: 0x4cf8a9c
        public void Init(GameManager manager, IReward skipReward)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _manager = manager;
            _skipReward = skipReward;
            _root.SetSafeActive(false);
            _skipButton.onClick.AddListener(OnSkipButtonClicked);
        }

        // PORTED_RVA: 0x4cf98b4
        public void SetEnable(bool state)
        {
            _root.SetSafeActive(state);
        }

        // PORTED_RVA: 0x4cf98c0
        private void OnSkipButtonClicked()
        {
            _skipReward.Award(_manager.Player, _manager.EntityContext.Arguments);
        }

        // PORTED_RVA: 0x4cf99a4
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            _skipButton.onClick.RemoveListener(OnSkipButtonClicked);
        }

        // PORTED_RVA: 0x4cf9a54
        public MercenariesSkipButton()
        {
        }
    }
}
