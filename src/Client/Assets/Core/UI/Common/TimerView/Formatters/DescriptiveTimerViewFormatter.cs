using I2.Loc;

namespace Assets.Core.UI.Common.TimerView.Formatters
{
    public class DescriptiveTimerViewFormatter : ITimerViewFormatter
    {
        private readonly string _descriptionTerm;
        private readonly ITimerViewFormatter _formatter;

        // PORTED_RVA: 0x53e4aa0
        public DescriptiveTimerViewFormatter(string descriptionTerm, ITimerViewFormatter formatter)
        {
            _descriptionTerm = descriptionTerm;
            _formatter = formatter;
        }

        // PORTED_RVA: 0x53e4ae4
        public string GetText(double time)
        {
            return string.Format(LocalizationManager.GetTermTranslation(_descriptionTerm), _formatter.GetText(time));
        }
    }
}
