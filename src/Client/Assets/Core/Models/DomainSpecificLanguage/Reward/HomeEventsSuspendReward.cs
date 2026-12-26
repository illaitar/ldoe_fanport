// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.HomeEventsSuspendReward
using System.Collections.Generic;
using Assets.Core.Ecs.System;
using Assets.Core.Game.GlobalMap.Models.GlobalMapEvent;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class HomeEventsSuspendReward : Reward
    {
        private const string LocationEventSystemId = "location_event";
        private const string HordeEventId = "horde";
        private readonly bool _isResume;

        // PORTED_RVA: 0x46f4b48
        public HomeEventsSuspendReward(IDictionary<string, object> descrNode, bool isResume)
            : base(descrNode)
        {
            _isResume = isResume;
        }

        // PORTED_RVA: 0x46f4b6c
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            EntityContext context = entity.Context;
            if (context.Engine != null && context.Engine.TryGetSystem(LocationEventSystemId, out LocationEventSystem locationEventSystem))
            {
                locationEventSystem.Pause(!_isResume);
            }
            if (context.Player.GlobalMapMovement.Events.TryGetValue(HordeEventId, out IGlobalMapEvent hordeEvent))
            {
                if (_isResume)
                {
                    if (hordeEvent.IsPaused)
                    {
                        hordeEvent.Resume();
                    }
                }
                else
                {
                    if (!hordeEvent.IsPaused && hordeEvent.Ts > 0.0)
                    {
                        hordeEvent.Pause(context.Player.TimeNow);
                    }
                }
            }
            return EmptyRewardResult.Instance;
        }
    }
}
