using Utils;

namespace Assets.Core.UI.Common.TimerView.Formatters
{
    public class SimpleTimerViewFormatter : ITimerViewFormatter
    {
        // PORTED_RVA: 0x53e4c00
        public string GetText(double time)
        {
            return TextHelper.ParsTime(time);
        }

        // PORTED_RVA: 0x53e4c64
        public SimpleTimerViewFormatter()
        {
        }
    }
}
