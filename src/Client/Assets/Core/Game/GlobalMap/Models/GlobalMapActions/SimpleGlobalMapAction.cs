// PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.GlobalMapActions.SimpleGlobalMapAction
namespace Assets.Core.Game.GlobalMap.Models.GlobalMapActions
{
    public class SimpleGlobalMapAction : global::Assets.Core.Game.GlobalMap.Models.GlobalMapActions.GlobalMapAction
    {
        // PORTED_RVA: 0x484df2c
        public SimpleGlobalMapAction(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.GlobalMap.Models.GlobalMapActions.Description.IGlobalMapActionDescription action)
            : base(manager, action)
        {
        }

        // PORTED_RVA: 0x484df30
        protected override void OnInit()
        {
            Make();
        }

        // PORTED_RVA: 0x484df34
        protected override void OnUpdate(float deltaTime)
        {
        }

        // PORTED_RVA: 0x484df38
        protected override void OnDispose()
        {
        }
    }
}
