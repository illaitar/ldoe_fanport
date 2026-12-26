// PORTED_CLASS: LdoeClient.Models.Battle.Death.DeathModel
using Framework.Legacy.Ecs.String;
using Models.Model.DeathReason;

namespace LdoeClient.Models.Battle.Death
{
    public class DeathModel : IDeathModel
    {
        private readonly IDeathReason _deathReason;
        private readonly IString _killerName;

        // PORTED_RVA: 0x8a5a434
        public IDeathReasonDescription Reason
        {
            get
            {
                return _deathReason.Value;
            }
        }

        // PORTED_RVA: 0x8a5a4d8
        public string KillerName
        {
            get
            {
                return _killerName.Value;
            }
        }

        // PORTED_RVA: 0x8a5a57c
        public bool HasReason
        {
            get
            {
                return Reason != null;
            }
        }

        // PORTED_RVA: 0x8a5a594
        public bool HasKiller
        {
            get
            {
                return !string.IsNullOrEmpty(KillerName);
            }
        }

        // PORTED_RVA: 0x8a5a3f0
        public DeathModel(IDeathReason deathReason, IString killerName)
        {
            _deathReason = deathReason;
            _killerName = killerName;
        }
    }
}
