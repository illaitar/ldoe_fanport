// PORTED_CLASS: Assets.Core.Models.Users.ClientResourceAnalyticsObserver
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;

namespace Assets.Core.Models.Users
{
    public class ClientResourceAnalyticsObserver : BaseCoreController
    {
        private readonly EntityContext _context;
        private readonly ClientResourceAnalyticsObserverDescription _description;
        private readonly IResource _resource;

        // PORTED_RVA: 0x5f6f5ac
        public ClientResourceAnalyticsObserver(EntityContext context, ClientResourceAnalyticsObserverDescription description)
        {
            _context = context;
            _description = description;
            _resource = _context.Player.Resources.Get<IResource>(_description.Resource);
        }

        // PORTED_RVA: 0x5f6f6dc
        protected override void OnActivate()
        {
            Attach();
        }

        // PORTED_RVA: 0x5f6f7d0
        protected override void OnDeactivate()
        {
            Detach();
        }

        // PORTED_RVA: 0x5f6f6e0
        private void Attach()
        {
            _resource.AmountChanged += OnChanged;
        }

        // PORTED_RVA: 0x5f6f7d4
        private void Detach()
        {
            _resource.AmountChanged -= OnChanged;
        }

        // PORTED_RVA: 0x5f6f8c8
        private void OnChanged(IResource resource, double oldValue, double newValue)
        {
            if (_description.CheckComparison(oldValue, newValue))
            {
                string category = _description.Category.GetLabel(_context.Player, _context.Arguments);
                string action = _description.Action.GetLabel(_context.Player, _context.Arguments);
                string label = _description.Label.GetLabel(_context.Player, _context.Arguments);
                string sublabel = _description.Sublabel.GetLabel(_context.Player, _context.Arguments);
                int amount = (int)(newValue - oldValue);
                _context.AnalyticsManager.CustomTrack(true, true, category, action, label, amount, sublabel);
            }
        }
    }
}
