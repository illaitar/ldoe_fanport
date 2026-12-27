// PORTED_CLASS: Assets.Core.Game.Dialogs.Companions.CompanionCardsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Manager;
using Common.ReactCore;
using Common.ReactCoreExtensions.Controllers;

namespace Assets.Core.Game.Dialogs.Companions
{
    internal sealed class CompanionCardsController : ControllersGroupController
    {
        private readonly GameManager _manager;
        private readonly CompanionDialogModel _model;
        private readonly CompanionDialogContainer _view;

        // PORTED_RVA: 0x52ffe28
        public CompanionCardsController(GameManager manager, CompanionDialogModel model, CompanionDialogContainer view)
        {
            _manager = manager;
            _model = model;
            _view = view;
        }

        // PORTED_RVA: 0x52ffe88
        protected override IEnumerable<IController> CreateControllers()
        {
            if (_view.CardTemplate == null)
            {
                yield break;
            }

            foreach (string companionId in _model.CompanionIds)
            {
                CompanionCardContainer card = UiToolkitViewUtils.Clone<CompanionCardContainer>(_view.CardTemplate, _view.CardList);
                card.Build();
                yield return new CompanionCardController(_manager, _model, companionId, card);
            }
        }
    }
}
