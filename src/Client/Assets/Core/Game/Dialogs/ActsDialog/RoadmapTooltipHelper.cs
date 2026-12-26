// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.RoadmapTooltipHelper
using Assets.Core.Game.Dialogs.ActsDialog.Descriptions;
using Assets.Core.Manager;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.ActsDialog
{
    public sealed class RoadmapTooltipHelper
    {
        private readonly GameManager _manager;
        private readonly RoadmapTooltipContainer _container;

        // PORTED_RVA: 0x52e2bb4
        public bool IsActive => _container.Root.activeInHierarchy;

        // PORTED_RVA: 0x52e2bd8
        public RoadmapTooltipHelper(GameManager manager, RoadmapTooltipContainer container)
        {
            _manager = manager;
            _container = container;
        }

        // PORTED_RVA: 0x52e2c1c
        public void DrawTooltip(IActDescription actDescription, Transform posTransform)
        {
            _container.EnabledState.State = 0;
            _container.Root.transform.position = posTransform.position;
            _container.BackgroundImage.sprite = _manager.LoadManager.GetSprite(actDescription.Image);
            _container.GrayScaleState.State = 0;
            _container.IconImage.sprite = _manager.LoadManager.GetSprite(actDescription.IconImage);
            _container.TitleText.SetTerm(actDescription.RoadmapTitleTerm);
            if (actDescription.ShowRoadmapLongTitle)
            {
                _container.DescriptionText.SetTerm(actDescription.LongTitleTerm);
            }

            _container.DescriptionText.gameObject.SetSafeActive(actDescription.ShowRoadmapLongTitle);
            _container.LockedText.text = actDescription.GetLockedDescriptionText(_manager.Player, _manager.EntityContext.Arguments);
        }

        // PORTED_RVA: 0x52e30d4
        public void SetActive(bool isActive)
        {
            _container.Root.SetSafeActive(isActive);
        }
    }
}
