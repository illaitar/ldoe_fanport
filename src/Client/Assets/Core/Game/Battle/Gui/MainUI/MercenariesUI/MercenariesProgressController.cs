// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI.MercenariesProgressController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI
{
    public class MercenariesProgressController : ControllerBase
    {
        [SerializeField]
        private MercenariesProgressContainer _container;
        private GameManager _manager;
        private MercenariesProgressPanelDescription _description;
        private Player _player;
        private IArguments _arguments;
        private IResource _progressResource;

        // PORTED_RVA: 0x4cf87cc
        public void Init(GameManager manager, MercenariesProgressPanelDescription description)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _manager = manager;
            _description = description;
            _player = _manager.Player;
            _arguments = _manager.EntityContext.Arguments;
            string progressResourceId = _description.ProgressResourceIdLabel.GetLabel(_player, _arguments);
            _progressResource = _manager.Player.Resources.Get<IResource>(progressResourceId);
            UpdateView();
            _progressResource.AmountChanged += OnProgressChanged;
        }

        // PORTED_RVA: 0x4cf9578
        private void OnProgressChanged(IResource resource, double oldvalue, double newvalue)
        {
            UpdateProgress();
        }

        // PORTED_RVA: 0x4cf9364
        private void UpdateView()
        {
            _container.Title.Term = _description.TitleTermLabel.GetLabel(_player, _arguments);
            _container.Description.Term = _description.DescriptionTermLabel.GetLabel(_player, _arguments);
            _container.SecondDescription.Term = _description.SecondDescriptionTermLabel.GetLabel(_player, _arguments);
            UpdateProgress();
        }

        // PORTED_RVA: 0x4cf957c
        private void UpdateProgress()
        {
            int current = (int)_progressResource.GetAmount();
            int max = (int)_description.MaxProgressAmount.Generate(_player, _arguments);
            _container.ProgressText.text = string.Format("{0}/{1}", current, max);
        }

        // PORTED_RVA: 0x4cf976c
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            _progressResource.AmountChanged -= OnProgressChanged;
        }

        // PORTED_RVA: 0x4cf9884
        public MercenariesProgressController()
        {
        }
    }
}
