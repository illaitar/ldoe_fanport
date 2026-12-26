// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.UseTerminalWatchtowerLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class UseTerminalWatchtowerLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private readonly BattleContext _context;
        private readonly CharacterModel _owner;
        private readonly ILocationObject _target;
        private readonly PrimitiveProperty<bool> _loadingComplete;
        private readonly PrimitiveProperty<bool> _disableUse;

        // PORTED_RVA: 0x45ca1e0
        // PORTED_RVA: 0x45ca27c
        public event Action OnUse;

        public BattleContext Context
        {
            // PORTED_RVA: 0x45ca318
            get => _context;
        }

        public CharacterModel Owner
        {
            // PORTED_RVA: 0x45ca320
            get => _owner;
        }

        public ILocationObject Target
        {
            // PORTED_RVA: 0x45ca328
            get => _target;
        }

        // PORTED_RVA: 0x45ca330
        public UseTerminalWatchtowerLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            _owner = (CharacterModel)owner;
            _target = target;
            _loadingComplete = _target.GetProperty<PrimitiveProperty<bool>>("loading_complete");
            _disableUse = _target.GetProperty<PrimitiveProperty<bool>>("disable_use");
        }

        // PORTED_RVA: 0x45ca584
        protected override void OnInit()
        {
            _owner.States.Deactivate("player_stealth");
        }

        // PORTED_RVA: 0x45ca64c
        protected override void OnStart()
        {
            Use();
            Complete();
        }

        // PORTED_RVA: 0x45ca6fc
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x45ca69c
        private void Use()
        {
            OnUse?.Invoke();
            if (_loadingComplete.Value)
            {
                _disableUse.Value = true;
            }
        }

        // PORTED_RVA: 0x45ca700
        protected override void Disposed()
        {
        }
    }
}
