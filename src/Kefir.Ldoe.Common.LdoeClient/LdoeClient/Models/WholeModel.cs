// PORTED_CLASS: LdoeClient.Models.WholeModel
using System;

namespace LdoeClient.Models
{
    public class WholeModel : IWholeModel
    {
        // PORTED_RVA: 0x89567e0
        // PORTED_RVA: 0x8956890
        public event Action<bool> Whole;

        // PORTED_RVA: 0x8956940
        public void OnWhole(bool isFirstWhole)
        {
            Whole?.Invoke(isFirstWhole);
        }

        // PORTED_RVA: 0x8956960
        public WholeModel()
        {
        }
    }
}
