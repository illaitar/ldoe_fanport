// PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.GlobalMapActions.GlobalMapAction
namespace Assets.Core.Game.GlobalMap.Models.GlobalMapActions
{
    public abstract class GlobalMapAction : global::Assets.Core.Game.GlobalMap.Models.GlobalMapActions.IGlobalMapAction
    {
        protected readonly global::Assets.Core.Manager.GameManager _manager;
        protected readonly global::Assets.Core.Game.GlobalMap.Models.GlobalMapActions.Description.IGlobalMapActionDescription _action;
        private bool _completed;
        private bool _inited;

        // PORTED_RVA: 0x484dccc
        protected GlobalMapAction(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.GlobalMap.Models.GlobalMapActions.Description.IGlobalMapActionDescription action)
        {
            _manager = manager;
            _action = action;
        }

        // PORTED_RVA: 0x484dedc
        public bool IsCompleted()
        {
            return _completed;
        }

        // PORTED_RVA: 0x484dee4
        public void Init()
        {
            if (!_inited)
            {
                _inited = true;
                OnInit();
            }
        }

        protected abstract void OnInit();
        protected abstract void OnUpdate(float deltaTime);
        protected abstract void OnDispose();

        // PORTED_RVA: 0x484ddd8
        protected void Make()
        {
            _action.Make(_manager.Player, _manager.Player.Context.Arguments);
            _completed = true;
        }

        // PORTED_RVA: 0x484df04
        public void Update(float deltaTime)
        {
            OnUpdate(deltaTime);
        }

        // PORTED_RVA: 0x484df10
        public void Dispose()
        {
            if (_inited)
            {
                _inited = false;
                OnDispose();
            }
        }
    }
}
