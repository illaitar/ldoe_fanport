// PORTED_CLASS: LdoeClient.Models.ChangeHomeStateReminder
namespace LdoeClient.Models
{
    public class ChangeHomeStateReminder
    {
        private HomeState _lastState;

        // PORTED_RVA: 0x8943cb0
        public HomeState LastState => _lastState;

        // PORTED_RVA: 0x8943ca8
        public void SetLastState(HomeState lastState)
        {
            _lastState = lastState;
        }

        // PORTED_RVA: 0x8943cb8
        public ChangeHomeStateReminder()
        {
        }
    }
}
