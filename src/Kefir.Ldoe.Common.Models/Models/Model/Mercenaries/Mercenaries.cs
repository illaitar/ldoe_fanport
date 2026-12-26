// PORTED_CLASS: Models.Model.Mercenaries.Mercenaries
using System.Collections;
using System.Collections.Generic;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Core.Value;
using Models.Entities;
using Models.Model.Battler.Transport.Data;
using Models.Model.HybridStorageModel;
using Models.Model.Mercenaries.Mercenary;
using Models.Model.Mercenaries.MercenaryContract;
using Models.Model.Mercenaries.Token;

namespace Models.Model.Mercenaries
{
    public class Mercenaries : HybridStorageModel.HybridStorageModel, IMercenaries, IHybridStorageModel, IProperty, IIdentified, IEnumerable<IMercenary>, IEnumerable
    {
        private readonly BattlerTransportCollection _transportCollection;
        private readonly MercenariesCollection _mercenariesCollection;
        private readonly MercenariesTokens _tokens;
        private readonly MercenariesContracts _contracts;
        private readonly BoolProperty _isStartMercenariesAwarded;

        public event UpdatedHandler CollectionUpdated
        {
            // PORTED_RVA: 0x8b8a03c
            add => _mercenariesCollection.Updated += value;
            // PORTED_RVA: 0x8b8a054
            remove => _mercenariesCollection.Updated -= value;
        }

        public event UpdatedHandler TokensUpdated
        {
            // PORTED_RVA: 0x8b8a06c
            add => _tokens.Updated += value;
            // PORTED_RVA: 0x8b8a084
            remove => _tokens.Updated -= value;
        }

        public event UpdatedHandler ContractsUpdated
        {
            // PORTED_RVA: 0x8b8a09c
            add => _contracts.Updated += value;
            // PORTED_RVA: 0x8b8a0b4
            remove => _contracts.Updated -= value;
        }

        public event UpdatedHandler TransportChanged
        {
            // PORTED_RVA: 0x8b8a0cc
            add => _transportCollection.Updated += value;
            // PORTED_RVA: 0x8b8a0e4
            remove => _transportCollection.Updated -= value;
        }

        // PORTED_RVA: 0x8b8a0fc
        public BattlerTransportCollection TransportCollection => _transportCollection;

        // PORTED_RVA: 0x8b8a104
        public IEnumerable<IMercenary> ExistMercenaries => _mercenariesCollection.GetProperties<IMercenary>();

        // PORTED_RVA: 0x8b8a154
        public IEnumerable<IMercenaryToken> MercenaryTokens => _tokens.GetProperties<IMercenaryToken>();

        // PORTED_RVA: 0x8b8a1a4
        public IEnumerable<IMercenaryContract> MercenaryContracts => _contracts.GetProperties<IMercenaryContract>();

        // PORTED_RVA: 0x8b8a1f4
        public Mercenaries(IUserEntity userEntity)
            : base("mercenaries", userEntity)
        {
            _transportCollection = AddProperty(new BattlerTransportCollection("transport_collection", userEntity)).Item2;
            _mercenariesCollection = AddProperty(new MercenariesCollection("mercenaries_collection", userEntity)).Item2;
            _tokens = AddProperty(new MercenariesTokens("tokens", userEntity)).Item2;
            _contracts = AddProperty(new MercenariesContracts("contracts", userEntity)).Item2;
            _isStartMercenariesAwarded = AddProperty(new BoolProperty("start_mercenaries_awarded", false)).Item2;
        }

        // PORTED_RVA: 0x8b8a760
        public IEither<IValue, IMercenary> AddMercenary(string mercenaryId)
        {
            return _mercenariesCollection.AddMercenary(mercenaryId);
        }

        // PORTED_RVA: 0x8b8a9cc
        public IEither<IValue, IMercenary> GetMercenary(string mercenaryId)
        {
            return _mercenariesCollection.GetMercenary(mercenaryId);
        }

        // PORTED_RVA: 0x8b8ab24
        public IEither<IValue, bool> AddTokens(string tokenId, int tokenAmount)
        {
            return _tokens.AddTokens(tokenId, tokenAmount);
        }

        // PORTED_RVA: 0x8b8ae10
        public IEither<IValue, bool> AddContract(string contractId)
        {
            return _contracts.AddContract(contractId, this);
        }

        // PORTED_RVA: 0x8b8b29c
        public IEither<IValue, IMercenaryContract> GetContract(string contractId)
        {
            return _contracts.GetContract(contractId);
        }

        // PORTED_RVA: 0x8b8b4e8
        public IEnumerator<IMercenary> GetEnumerator()
        {
            return ExistMercenaries.GetEnumerator();
        }

        // PORTED_RVA: 0x8b8b590
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
