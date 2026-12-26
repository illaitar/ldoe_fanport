// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.FeedbackProcessLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Manager;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class FeedbackProcessLocationActionView : ProcessProxyLocationActionView
    {
        private IUseFeedbackContainer _feedbackContainer;

        // PORTED_RVA: 0x4607a8c
        public FeedbackProcessLocationActionView(GameManager manager, BattleController battleController, ProcessProxyLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x4607a94
        protected override void OnStart()
        {
            base.OnStart();
            _feedbackContainer = (IUseFeedbackContainer)((LyingObjectController)BattleController.LocationController.ObjectsCollection.GetLyingLocationObjectPair((LocationObjectModel)Action.Target).Value).Container;
            _feedbackContainer.PlayFeedback();
        }

        // PORTED_RVA: 0x4607c90
        protected override void OnActionComplete(ILocationAction action)
        {
            base.OnActionComplete(action);
            _feedbackContainer.StopFeedback();
        }
    }
}
