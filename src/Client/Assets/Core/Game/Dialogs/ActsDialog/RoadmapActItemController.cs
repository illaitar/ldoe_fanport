// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.RoadmapActItemController
using System;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.ActsDialog.Descriptions;
using Assets.Core.Manager;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.ActsDialog
{
    public sealed class RoadmapActItemController : BaseCoreController, IRoadmapItemController
    {
        private readonly GameManager _manager;
        private readonly RoadmapItemContainer _container;

        // PORTED_RVA: 0x52e22e4
        // PORTED_RVA: 0x52e2394
        public event Action<IRoadmapItemController> SelfClicked;

        // PORTED_RVA: 0x52e22dc
        public IActDescription Description { get; }

        // PORTED_RVA: 0x52e2444
        public RoadmapActItemController(GameManager manager, RoadmapItemContainer container, IActDescription actDescription)
        {
            _manager = manager;
            _container = container;
            Description = actDescription;
        }

        // PORTED_RVA: 0x52e24a4
        protected override void OnActivate()
        {
            _container.Root.SetSafeActive(true);
            bool completed = Description.CompleteRequirement.Check(_manager.Player, _manager.EntityContext.Arguments);
            bool hasAccess = Description.AccessRequirement.Check(_manager.Player, _manager.EntityContext.Arguments);
            _container.RoadState.State = completed ? 1 : 0;
            _container.EnabledState.State = completed ? 2 : (hasAccess ? 1 : 0);
            _container.SelfButton.onClick.AddListener(OnSelfClicked);
            _container.BackgroundImage.sprite = _manager.LoadManager.GetSprite(Description.RoadmapImage);
            _container.IconImage.sprite = _manager.LoadManager.GetSprite(Description.IconImage);
            _container.PhotoText.SetTerm(Description.RoadmapTitleTerm);
            if (_container.PassedRoadGO != null)
            {
                _container.PassedRoadGO.SetSafeActive(hasAccess);
            }
        }

        // PORTED_RVA: 0x52e2a3c
        private void OnSelfClicked()
        {
            SelfClicked?.Invoke(this);
        }

        // PORTED_RVA: 0x52e2a5c
        public Transform GetRootTransform()
        {
            return _container.transform;
        }

        // PORTED_RVA: 0x52e2a74
        protected override void OnDeactivate()
        {
            _container.SelfButton.onClick.RemoveListener(OnSelfClicked);
            _container.Root.SetSafeActive(false);
        }
    }
}
