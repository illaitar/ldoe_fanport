using I2.Loc;

namespace Assets.Core.UI.Common.TimerView.Formatters
{
    public class ConcatenativeTimerViewFormatter : ITimerViewFormatter
    {
        private readonly string _descriptionTerm;
        private readonly ITimerViewFormatter _formatter;

        // PORTED_RVA: 0x53e4928
        public ConcatenativeTimerViewFormatter(string descriptionTerm, ITimerViewFormatter formatter)
        {
            _descriptionTerm = descriptionTerm;
            _formatter = formatter;
        }

        // PORTED_RVA: 0x53e496c
        public string GetText(double time)
        {
            return LocalizationManager.GetTermTranslation(_descriptionTerm) + " " + _formatter.GetText(time);
        }
    }
}
