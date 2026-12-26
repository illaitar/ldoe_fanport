// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.ActsRoadmapController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.ActsDialog.Descriptions;
using Assets.Core.Manager;
using LdoeClient.Utils;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.ActsDialog
{
    public sealed class ActsRoadmapController : ExpandingActsItemControllerBase<IActDescription>, IPointerDownHandler, IEventSystemHandler
    {
        private readonly IList<IRoadmapItemController> _itemControllers;
        private readonly Selection<IRoadmapItemController> _itemSelection;
        private readonly RoadmapTooltipHelper _tooltipHelper;

        // PORTED_RVA: 0x52d97cc
        private ActsRoadmapContainer _roadmapContainer => (ActsRoadmapContainer)_container;

        // PORTED_RVA: 0x52d83b0
        public ActsRoadmapController(
            ExpandingActsItemContainer container,
            GameManager manager,
            IActDescription description,
            Selection<IActDescription> selection)
            : base(container, manager, description, selection)
        {
            _itemSelection = new Selection<IRoadmapItemController>();
            _itemControllers = new List<IRoadmapItemController>(_manager.References.ActsAndBunkersDialogDescription.ActsDescription.Acts.Count);
            _tooltipHelper = new RoadmapTooltipHelper(_manager, _roadmapContainer.TooltipContainer);
        }

        // PORTED_RVA: 0x52d982c
        protected override void OnActivate()
        {
            base.OnActivate();
            IList<IActDescription> acts = _manager.References.ActsAndBunkersDialogDescription.ActsDescription.Acts;
            int count = Math.Min(_roadmapContainer.ItemContainers.Count, acts.Count);
            for (int i = 0; i < count; i++)
            {
                if (acts[i].ShowOnRoadmapRequirement.Check(_manager.Player, _manager.EntityContext.Arguments))
                {
                    RoadmapActItemController item = new RoadmapActItemController(
                        _manager,
                        _roadmapContainer.ItemContainers[i],
                        acts[i]);
                    _itemControllers.Add(item);
                    item.Activate();
                    item.SelfClicked += OnItemClicked;
                }
            }

            for (int i = count; i < _roadmapContainer.ItemContainers.Count; i++)
            {
                _roadmapContainer.ItemContainers[i].gameObject.SetActive(false);
            }
        }

        // PORTED_RVA: 0x52d9d24
        protected override void OnShow()
        {
            _roadmapContainer.TitleText.Term = _description.TitleTerm;
        }

        // PORTED_RVA: 0x52d9e1c
        protected override void OnHide()
        {
            _tooltipHelper.SetActive(false);
        }

        // PORTED_RVA: 0x52d9e38
        protected override void DrawLockItem()
        {
        }

        // PORTED_RVA: 0x52d9e3c
        protected override void DrawOpenItem()
        {
            _roadmapContainer.SetMapInteractable(true);
            if (_tooltipHelper.IsActive)
            {
                _tooltipHelper.SetActive(false);
            }
        }

        // PORTED_RVA: 0x52d9ea8
        protected override void DrawCloseItem()
        {
            _roadmapContainer.SetMapInteractable(false);
            if (_tooltipHelper.IsActive)
            {
                _tooltipHelper.SetActive(false);
            }
        }

        // PORTED_RVA: 0x52d9ffc
        private void OnItemClicked(IRoadmapItemController item)
        {
            if (item.Description.AccessRequirement.Check(_manager.Player, _manager.EntityContext.Arguments))
            {
                _selection.Item = item.Description;
            }
            else
            {
                _itemSelection.Item = item;
            }
        }

        // PORTED_RVA: 0x52da284
        private void OnItemSelected(
            Selection<IRoadmapItemController> self,
            IRoadmapItemController olditem,
            IRoadmapItemController newitem)
        {
            if (newitem != null)
            {
                _tooltipHelper.SetActive(true);
                _tooltipHelper.DrawTooltip(newitem.Description, newitem.GetRootTransform());
            }
        }

        // PORTED_RVA: 0x52da3b4
        protected override void OnAttach()
        {
            _itemSelection.Selected += OnItemSelected;
            foreach (IRoadmapItemController item in _itemControllers)
            {
                item.SelfClicked += OnItemClicked;
            }
        }

        // PORTED_RVA: 0x52da458
        public void OnPointerDown(PointerEventData eventData)
        {
            _tooltipHelper.SetActive(false);
        }

        // PORTED_RVA: 0x52da474
        protected override void OnDetach()
        {
            _itemSelection.Selected -= OnItemSelected;
            foreach (IRoadmapItemController item in _itemControllers)
            {
                item.SelfClicked -= OnItemClicked;
                item.Deactivate();
            }
        }

        // PORTED_RVA: 0x52da8c4
        protected override void OnDeactivate()
        {
            base.OnDeactivate();
            _itemControllers.Clear();
            _tooltipHelper.SetActive(false);
        }
    }
}
