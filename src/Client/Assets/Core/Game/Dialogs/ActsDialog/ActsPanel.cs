// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.ActsPanel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Dialogs.ActsDialog.Core;
using Assets.Core.Game.Dialogs.ActsDialog.Descriptions;
using Assets.Core.Manager;
using LdoeClient.Utils;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.ActsDialog
{
    public class ActsPanel : ExpandingItemsCollectionController
    {
        [SerializeField]
        private ActsPanelContainer _container;
        private readonly IList<ActController> _acts = new List<ActController>();
        private ActsRoadmapController _roadmapController;
        private readonly Selection<IActDescription> _actSelection = new Selection<IActDescription>();
        private GameManager _manager;
        private ActsAndBunkersModel _model;
        private List<IActDescription> _actDescriptions;
        private bool _isShow;

        // PORTED_RVA: 0x52d7aa4
        // PORTED_RVA: 0x52d7b58
        public event Action<IActDescription> ActOpened;

        // PORTED_RVA: 0x52d7c0c
        public void Init(GameManager manager, ActsAndBunkersModel model)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _manager = manager;
            _model = model;
            _actSelection.Item = GetOpenAct();

            IList<IActDescription> acts = _manager.References.ActsAndBunkersDialogDescription.ActsDescription.Acts;
            _actDescriptions = acts
                .Where(act => act.ShowInListRequirement.Check(_manager.Player, _manager.EntityContext.Arguments))
                .ToList();

            int count = Math.Min(_container.Acts.Count, _actDescriptions.Count);
            for (int i = 0; i < count; i++)
            {
                ActController controller = new ActController(_container.Acts[i], _manager, _actDescriptions[i], _actSelection);
                controller.Activate();
                controller.ActOpened += OnActOpened;
                controller.ItemExpanded += OnActExpanded;
                _acts.Add(controller);
            }

            _roadmapController = new ActsRoadmapController(
                _container.ActsRoadmap,
                _manager,
                _manager.References.ActsAndBunkersDialogDescription.RoadmapDescription,
                _actSelection);
            _roadmapController.Activate();
            _roadmapController.ItemExpanded += OnActExpanded;
        }

        // PORTED_RVA: 0x52d8590
        private void OnActOpened(IActDescription actDescription)
        {
            _model.ActModel.IsPanelInDefaultState = false;
            ActOpened?.Invoke(actDescription);
        }

        // PORTED_RVA: 0x52d85f0
        private void OnActExpanded(IExpandingActsItem item)
        {
            RunScrollAnimation(item.Rect.localPosition.x, item.Rect.rect.width, false);
        }

        // PORTED_RVA: 0x52d87e0
        public void TryOpenCurrentMission()
        {
            for (int i = _actDescriptions.Count - 1; i >= 0; i--)
            {
                IActDescription act = _actDescriptions[i];
                if (act.AccessRequirement.Check(_manager.Player, _manager.EntityContext.Arguments)
                    && !act.CompleteRequirement.Check(_manager.Player, _manager.EntityContext.Arguments))
                {
                    _manager.Player.ActsAndBunkers.ActModel.IsPanelInDefaultState = false;
                    ActOpened?.Invoke(act);
                    return;
                }
            }
        }

        // PORTED_RVA: 0x52d8b54
        public void Show()
        {
            _actSelection.Item = GetOpenAct();
            foreach (ActController act in _acts)
            {
                act.Show();
            }

            _roadmapController.Show();

            ExpandingActsItemControllerBase<IActDescription> controller = GetControllerByDescription(_actSelection.Item);
            if (controller != null)
            {
                SetScrollToRect(controller.Rect);
            }
        }

        // PORTED_RVA: 0x52d8380
        private IActDescription GetOpenAct()
        {
            return _manager.References.ActsAndBunkersDialogDescription.RoadmapDescription;
        }

        // PORTED_RVA: 0x52d8dc0
        private ExpandingActsItemControllerBase<IActDescription> GetControllerByDescription(IActDescription description)
        {
            if (_roadmapController != null && _roadmapController.Description == description)
            {
                return _roadmapController;
            }

            return _acts.FirstOrDefault(act => act.Description == description);
        }

        // PORTED_RVA: 0x52d8f00
        public void Hide()
        {
            foreach (ActController act in _acts)
            {
                act.Hide();
            }

            _roadmapController.Hide();
        }

        // PORTED_RVA: 0x52d91cc
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            foreach (ActController act in _acts)
            {
                act.ActOpened -= OnActOpened;
                act.ItemExpanded -= OnActExpanded;
                act.Deactivate();
            }

            _acts.Clear();

            if (_roadmapController != null)
            {
                _roadmapController.ItemExpanded -= OnActExpanded;
                _roadmapController.Deactivate();
                _roadmapController = null;
            }
        }

        // PORTED_RVA: 0x52d9638
        public ActsPanel()
        {
        }
    }
}
