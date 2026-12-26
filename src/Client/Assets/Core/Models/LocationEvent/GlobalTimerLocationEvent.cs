// PORTED_CLASS: Assets.Core.Models.LocationEvent.GlobalTimerLocationEvent
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.LocationEvent
{
    public sealed class GlobalTimerLocationEvent : LocationEvent<GlobalTimerLocationEventDescription>
    {
        // PORTED_RVA: 0x5ce8938
        public GlobalTimerLocationEvent(Player player, LocationModel location, GlobalTimerLocationEventDescription description)
            : base(player, location, description)
        {
        }

        // PORTED_RVA: 0x5ce89a8
        protected override void OnActivate()
        {
            _player.Context.GlobalTimersModelView.AddCompletionCallback(_description.GlobalTimerId, OnGlobalTimerCompleted);
        }

        // PORTED_RVA: 0x5ce8a58
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x5ce8a5c
        private void OnGlobalTimerCompleted()
        {
            if ((double)Random.Range(0f, 1f) <= _description.Probability.Generate(_player))
            {
                _description.Action.Make(_player, _location, _arguments);
            }
        }

        // PORTED_RVA: 0x5ce8be4
        protected override void OnDeactivate()
        {
            _player.Context.GlobalTimersModelView.RemoveCompletionCallback(_description.GlobalTimerId, OnGlobalTimerCompleted);
        }
    }
}
