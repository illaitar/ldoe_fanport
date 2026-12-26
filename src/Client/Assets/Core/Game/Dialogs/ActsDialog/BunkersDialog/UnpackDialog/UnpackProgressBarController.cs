// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.UnpackDialog.UnpackProgressBarController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.Descriptions;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.UnpackDialog
{
    public class UnpackProgressBarController : ControllerBase
    {
        [SerializeField]
        private List<UnpackLine> _unpackLinesList;

        private GameManager _manager;
        private BunkersDescription _description;
        private UnpackBunkersRewardsModelView _modelView;
        private List<UnpackLine> _activeLines;
        private UnpackLine _currentLine;

        // PORTED_RVA: 0x52f8118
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
            InitLines();
            UpdateView();
            Attach();
        }

        // PORTED_RVA: 0x52f9af0
        private void InitLines()
        {
            _activeLines = new List<UnpackLine>();
            int activeIdx = 0;
            for (int i = 0; i < _unpackLinesList.Count && i < _description.RewardsAmounts.Count; i++)
            {
                if (_description.RewardsAmounts[i].Generate(_manager.Player, _manager.EntityContext.Arguments) >= 1.0)
                {
                    _unpackLinesList[activeIdx].Init(_manager, _description.RewardsAmounts[i], i, _description.PreviewRewardsRareLabels[i]);
                    _unpackLinesList[activeIdx].Show();
                    _activeLines.Add(_unpackLinesList[activeIdx]);
                    activeIdx++;
                }
            }
            for (; activeIdx < _unpackLinesList.Count; activeIdx++)
            {
                _unpackLinesList[activeIdx].Hide();
            }
        }

        // PORTED_RVA: 0x52f9e64
        private void UpdateView()
        {
            for (int i = 0; i < _activeLines.Count; i++)
            {
                if (_activeLines[i].CalcAmount() == 0)
                {
                    _activeLines[i].MarkFinished();
                }
                else if (i == 0 || _activeLines[i - 1].CalcAmount() == 0)
                {
                    _activeLines[i].MarkCurrent();
                    _currentLine = _activeLines[i];
                }
            }
        }

        // PORTED_RVA: 0x52fa000
        private void OnRewardsHide()
        {
            if (_currentLine == null)
            {
                return;
            }

            _currentLine.AnimateProgress(UpdateView);
        }

        // PORTED_RVA: 0x52f9f74
        private void Attach()
        {
            _modelView.RewardsHide += OnRewardsHide;
        }

        // PORTED_RVA: 0x52fa0cc
        private void Detach()
        {
            _modelView.RewardsHide -= OnRewardsHide;
        }

        // PORTED_RVA: 0x52fa158
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            Detach();
            foreach (UnpackLine unpackLine in _unpackLinesList)
            {
                unpackLine.Dispose();
            }
        }

        // PORTED_RVA: 0x52fa2a8
        public UnpackProgressBarController()
        {
        }
    }
}
