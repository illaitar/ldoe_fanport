using System.Globalization;

namespace Assets.Core.Manager
{
    public class CultureInfoInitializer
    {
        private ThaiBuddhistCalendar _thai;
        private GregorianCalendar _gregorianCalendar;
        private PersianCalendar _persianCalendar;
        private UmAlQuraCalendar _arabivAlQuraCalendar;

        public CultureInfoInitializer()
        {
        }

        public void Init()
        {
            _thai = new ThaiBuddhistCalendar();
            _gregorianCalendar = new GregorianCalendar();
            _persianCalendar = new PersianCalendar();
            _arabivAlQuraCalendar = new UmAlQuraCalendar();
        }

        public void Dispose()
        {
        }
    }
}
