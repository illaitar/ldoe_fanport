// PORTED_CLASS: LdoeClient.Models.Fields.HealthResourceField
namespace LdoeClient.Models.Fields
{
    public class HealthResourceField : ResourceField
    {
        // PORTED_RVA: 0x89abd9c
        public bool IsLive => Value > 0L;

        protected HealthResourceField() : base(null, null)
        {
        }
    }
}
