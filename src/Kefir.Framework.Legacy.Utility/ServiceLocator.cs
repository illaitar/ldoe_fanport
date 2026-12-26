// PORTED_CLASS: Framework.Legacy.Utility.ServiceLocator.IServiceLocator
// PORTED_CLASS: Framework.Legacy.Utility.ServiceLocator.ServiceLocator
using System.Collections.Generic;

namespace Framework.Legacy.Utility.ServiceLocator
{
    public interface IServiceLocator
    {
    }

    public class ServiceLocator : IServiceLocator
    {
        private readonly IDictionary<string, object> _services = new Dictionary<string, object>();

        // PORTED_RVA: 0x891b16c
        public ServiceLocator()
        {
        }
    }
}
