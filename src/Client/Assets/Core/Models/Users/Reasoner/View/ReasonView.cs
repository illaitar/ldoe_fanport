// PORTED_CLASS: Assets.Core.Models.Users.Reasoner.View.ReasonView
using Assets.Core.Game.Battle;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.Users.Reasoner.View
{
    public abstract class ReasonView
    {
        protected readonly string _reasonId;
        protected readonly IReasoner _reasoner;
        protected readonly BattleContext _battleContext;

        // PORTED_RVA: 0x60894b0
        public ReasonView(string reasonId, IReasoner reasoner, BattleContext battleContext)
        {
            _reasonId = reasonId;
            _reasoner = reasoner;
            _battleContext = battleContext;
        }

        public abstract void Show(BattleController battleController);
    }
}
