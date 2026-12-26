// PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.GlobalMapActions.DelayedGlobalMapAction
namespace Assets.Core.Game.GlobalMap.Models.GlobalMapActions
{
    public class DelayedGlobalMapAction : global::Assets.Core.Game.GlobalMap.Models.GlobalMapActions.GlobalMapAction
    {
        private float _timer;

        // PORTED_RVA: 0x484dcc8
        public DelayedGlobalMapAction(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.GlobalMap.Models.GlobalMapActions.Description.IGlobalMapActionDescription action)
            : base(manager, action)
        {
        }

        // PORTED_RVA: 0x484dd10
        protected override void OnInit()
        {
            _timer = _action.DelaySeconds;
        }

        // PORTED_RVA: 0x484ddbc
        protected override void OnUpdate(float deltaTime)
        {
            _timer -= deltaTime;
            if (_timer <= 0f)
            {
                Make();
            }
        }

        // PORTED_RVA: 0x484ded8
        protected override void OnDispose()
        {
        }
    }
}
