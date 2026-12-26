// PORTED_CLASS: Models.Components.CarAlarmComponent.CarAlarmComponent
using Models.Model.BoolModel;
using Models.Model.Long;

namespace Models.Components.CarAlarmComponent
{
    public class CarAlarmComponent : ICarAlarmComponent
    {
        private readonly IBoolModel _alarmEnabled;
        private readonly ILong _alarmTs;

        // PORTED_RVA: 0x8c4847c
        public CarAlarmComponent(IBoolModel alarmEnabled, ILong alarmTs)
        {
            _alarmEnabled = alarmEnabled;
            _alarmTs = alarmTs;
        }
    }
}
