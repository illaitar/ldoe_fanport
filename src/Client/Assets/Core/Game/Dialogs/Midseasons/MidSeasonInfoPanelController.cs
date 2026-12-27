// PORTED_CLASS: Assets.Core.Game.Dialogs.Midseasons.MidSeasonInfoPanelController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;
using Utils;

namespace Assets.Core.Game.Dialogs.Midseasons
{
    public class MidSeasonInfoPanelController : MidSeasonPanelControllerBase
    {
        private MidSeasonInfoPanelDescription _description;
        private double _endTime;
        private bool _isTimeInited;
        private double _duration;
        [SerializeField]
        private MidSeasonInfoPanelContainer _container;

        private bool IsTimeActive
        {
            // PORTED_RVA: 0x4fbe1f4
            get => _manager.TsNow.Now < _endTime;
        }

        // PORTED_RVA: 0x4fbdccc
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x4fbdcd0
        protected override void OnShow(MidSeasonViewDescription description)
        {
            _description = description.InfoPanelDescription;
            for (int i = 0; i < _container.InfoCards.Count && i < _description.InfoPanelDescriptions.Count; i++)
            {
                _container.InfoCards[i].Init(_manager, _description.InfoPanelDescriptions[i]);
                _container.InfoCards[i].Show();
            }

            _endTime = _manager.Player.Context.References.Amounts[_description.EndTsAmountId].Amount.Generate(_manager.Player);
            SetTime(_endTime - _manager.TsNow.Now);
            _isTimeInited = true;
        }

        // PORTED_RVA: 0x4fbe0d0
        public void Update()
        {
            if (!_inited || !_showed || !_isTimeInited || !IsTimeActive)
            {
                return;
            }

            _duration -= Time.deltaTime;
            if (_duration > 0.0)
            {
                return;
            }

            _duration = 1.0;
            SetTime(_endTime - _manager.TsNow.Now);
        }

        // PORTED_RVA: 0x4fbe044
        private void SetTime(double time)
        {
            _container.TimerText.text = TextHelper.ParsTime(time);
        }

        // PORTED_RVA: 0x4fbe2b4
        protected override void OnHide()
        {
            foreach (MidSeasonInfoCardController card in _container.InfoCards)
            {
                card.Dispose();
            }

            _description = null;
            _isTimeInited = false;
        }

        // PORTED_RVA: 0x4fbe40c
        protected override void OnDispose()
        {
            foreach (MidSeasonInfoCardController card in _container.InfoCards)
            {
                card.Dispose();
            }

            _description = null;
            _isTimeInited = false;
        }

        // PORTED_RVA: 0x4fbe564
        public MidSeasonInfoPanelController()
        {
        }
    }
}
