// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.LocationTriggeringRequirementEnableStatusChecker
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.Arguments;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers
{
    public class LocationTriggeringRequirementEnableStatusChecker : global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.EnableStatusChecker<global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.LocationTriggeringRequirementEnableStatusDescription>
    {
        private global::Assets.Core.Models.Users.LocationModel _location;
        private global::Assets.Core.Models.Users.Player _player;
        private global::Assets.Core.Models.Arguments.Arguments _args;
        private bool _state;

        // PORTED_RVA: 0x4d1a98c
        protected override void OnInit()
        {
            _player = Manager.Player;
            _location = Manager.LocationsManager.Current;
            _args = new Arguments();
            _args.AddEntity("player", _player);
            _args.AddEntity("location", _location);
            _args.AddEntity("character", _player.Character);
            _state = Description.Requirement.Check(_player, _args);
            _location.TriggerChanged += OnTriggered;
        }

        // PORTED_RVA: 0x4d1abd4
        private void OnTriggered(string triggerid, bool value)
        {
            _state = Description.Requirement.Check(_player, _args);
            Enabled = _state;
        }

        // PORTED_RVA: 0x4d1acc4
        public override void CheckStatus()
        {
            Enabled = _state;
        }

        // PORTED_RVA: 0x4d1ad10
        public override void Dispose()
        {
            _location.TriggerChanged -= OnTriggered;
            _location = null;
            _player = null;
            _args = null;
        }

        // PORTED_RVA: 0x4d1add4
        public LocationTriggeringRequirementEnableStatusChecker()
        {
        }
    }
}
