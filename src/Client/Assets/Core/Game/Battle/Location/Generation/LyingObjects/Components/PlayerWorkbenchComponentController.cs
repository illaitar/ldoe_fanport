// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.PlayerWorkbenchComponentController
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class PlayerWorkbenchComponentController : LocationObjectModelComponentController<PlayerWorkbenchComponentDescription>
    {
        private readonly IWorkbenchComponentContainer _container;
        private IWorkbench _workbench;

        // PORTED_RVA: 0x4b18178
        public PlayerWorkbenchComponentController(BattleContext context, ILocationObjectContainer container, LocationObjectModel locationObject, PlayerWorkbenchComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
            _container = (IWorkbenchComponentContainer)container;
        }

        // PORTED_RVA: 0x4b18258
        protected override void OnInit()
        {
            if (!_context.References.PlayerWorkbenches.ContainsKey(ComponentDescription.PlayerWorkbenchId))
            {
                return;
            }

            _context.ManagerModelView.SecondsRate.OnTick += OnSecondsRateTick;
            TryBindWorkbench();
            RefreshWorking();
        }

        // PORTED_RVA: 0x4b186c8
        protected override void OnDispose()
        {
            _context.ManagerModelView.SecondsRate.OnTick -= OnSecondsRateTick;
            UnbindWorkbench();
        }

        // PORTED_RVA: 0x4b18994
        private void OnSecondsRateTick()
        {
            if (_workbench == null && !TryBindWorkbench())
            {
                return;
            }

            RefreshWorking();
        }

        // PORTED_RVA: 0x4b18350
        private bool TryBindWorkbench()
        {
            if (!_context.Player.PlayerWorkbenches.TryGetExistingPlayerWorkbench(ComponentDescription.PlayerWorkbenchId, out _workbench))
            {
                return false;
            }

            _workbench.Started += OnWorkbenchChanged;
            _workbench.Stopped += OnWorkbenchChanged;
            _workbench.Changed += OnWorkbenchChanged;
            return true;
        }

        // PORTED_RVA: 0x4b18768
        private void UnbindWorkbench()
        {
            if (_workbench == null)
            {
                return;
            }

            _workbench.Started -= OnWorkbenchChanged;
            _workbench.Stopped -= OnWorkbenchChanged;
            _workbench.Changed -= OnWorkbenchChanged;
            _workbench = null;
        }

        // PORTED_RVA: 0x4b189c4
        private void OnWorkbenchChanged(IWorkbench workbench)
        {
            RefreshWorking();
        }

        // PORTED_RVA: 0x4b18590
        private void RefreshWorking()
        {
            if (_workbench != null && _workbench.UpdateInProcess)
            {
                return;
            }

            _container.SetWorkbenchWorking(IsWorkbenchWorking());
        }

        // PORTED_RVA: 0x4b189c8
        private bool IsWorkbenchWorking()
        {
            return _workbench != null && _workbench.Working && _workbench.IsEnabled && _context.TsNow.Now < _workbench.GetStopTs();
        }
    }
}
