// PORTED_CLASS: Models.Entities.PartyRoom.UserParty
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Strategy;
using Framework.Legacy.Utility.Custom;
using Models.Model.HybridStorageModel;

namespace Models.Entities.PartyRoom
{
    public class UserParty : HybridStorageModel
    {
        private Action InPartyServerChanged;
        private readonly StringProperty _partyId = new StringProperty("p");
        private readonly IntProperty _inParty = new IntProperty("i");
        private static readonly IStrategy _strategy;

        // PORTED_RVA: 0x8c45554
        public event Action<bool> InPartyClientChanged;

        // PORTED_RVA: 0x8c456b4
        public string PartyId => _partyId.Value;

        // PORTED_RVA: 0x8c456fc
        public bool InParty => _inParty.Value == 1;

        // PORTED_RVA: 0x8c4580c
        static UserParty()
        {
            _strategy = new DefinitionsStrategy(
                new Dictionary<Definition, IStrategy>
                {
                    { Definition.Database, AllKeysStrategy.Instance },
                    {
                        Definition.Client,
                        EnvironmentVariables.IsCheatEnabled
                            ? (IStrategy)AllKeysStrategy.Instance
                            : new ExceptStrategy(new string[] { "p" })
                    }
                },
                AllKeysStrategy.Instance);
        }

        // PORTED_RVA: 0x8c3cdd0
        public UserParty(IEntity entity)
            : base("party", entity, null, _strategy)
        {
            AddProperty(_partyId);
            AddProperty(_inParty);
            Updated += InPartyUpdated;
            _data.SetOnFromAction(InnerLeaveParty);
        }

        // PORTED_RVA: 0x8c4574c
        private void InPartyUpdated()
        {
            InPartyClientChanged?.Invoke(InParty);
        }

        // PORTED_RVA: 0x8c45780
        private void InnerLeaveParty()
        {
            _partyId.Value = string.Empty;
            _inParty.Value = 2;
        }
    }
}
