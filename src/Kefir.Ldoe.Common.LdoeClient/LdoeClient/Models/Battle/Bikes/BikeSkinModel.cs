// PORTED_CLASS: LdoeClient.Models.Battle.Bikes.BikeSkinModel
using System;
using Models.Model.Skin;

namespace LdoeClient.Models.Battle.Bikes
{
    public class BikeSkinModel : IBikeSkinModel
    {
        private readonly ISkinDescription _description;
        private bool _isTaken;

        // PORTED_RVA: 0x8a5f29c
        // PORTED_RVA: 0x8a5f338
        public event Action Taken;

        // PORTED_RVA: 0x8a5f428
        public bool IsTaken => _isTaken;

        // PORTED_RVA: 0x8a5f430
        public ISkinDescription Description => _description;

        // PORTED_RVA: 0x8a5f3d4
        public BikeSkinModel(ISkinDescription description)
        {
            _description = description;
        }

        // PORTED_RVA: 0x8a5f404
        public void SetTaken()
        {
            _isTaken = true;
            Taken?.Invoke();
        }
    }
}
