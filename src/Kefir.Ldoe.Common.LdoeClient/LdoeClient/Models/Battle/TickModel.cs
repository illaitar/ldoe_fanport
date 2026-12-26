// PORTED_CLASS: LdoeClient.Models.Battle.TickModel
using System;

namespace LdoeClient.Models.Battle
{
    public class TickModel : ITickModel
    {
        // PORTED_RVA: 0x8a17850
        public event Action Tick;

        // PORTED_RVA: 0x8a17988
        public void Update()
        {
            Tick?.Invoke();
        }

        // PORTED_RVA: 0x8a179a4
        public TickModel()
        {
        }
    }
}
