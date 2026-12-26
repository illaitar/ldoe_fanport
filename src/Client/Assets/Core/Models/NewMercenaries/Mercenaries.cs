// PORTED_CLASS: Assets.Core.Models.NewMercenaries.Mercenaries
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Core.Value;
using Models.Model.Battler.Transport.BattlerTransportSlot;
using Models.Model.Battler.Transport.Data;
using Models.Model.Mercenaries;
using Models.Model.Mercenaries.Mercenary;
using Models.Model.Mercenaries.MercenaryContract;
using Models.Model.Mercenaries.Token;

namespace Assets.Core.Models.NewMercenaries
{
    public class Mercenaries : BaseCoreController, IEnumerable<IMercenary>, IEnumerable, IModel, ISerializableObject
    {
        private readonly Player _player;
        private IMercenaries _serverMercenariesCollection;
        private MercenariesTokens _tokens;
        private MercenariesContracts _contracts;

        public event Action Changed;

        public event UpdatedHandler CollectionUpdated
        {
            // PORTED_RVA: 0x5cbf6a8
            add => _serverMercenariesCollection.CollectionUpdated += value;
            // PORTED_RVA: 0x5cbf750
            remove => _serverMercenariesCollection.CollectionUpdated -= value;
        }

        public event UpdatedHandler TokensUpdated
        {
            // PORTED_RVA: 0x5cbf7fc
            add => _serverMercenariesCollection.TokensUpdated += value;
            // PORTED_RVA: 0x5cbf8a8
            remove => _serverMercenariesCollection.TokensUpdated -= value;
        }

        public event UpdatedHandler ContractsUpdated
        {
            // PORTED_RVA: 0x5cbf954
            add => _serverMercenariesCollection.ContractsUpdated += value;
            // PORTED_RVA: 0x5cbfa00
            remove => _serverMercenariesCollection.ContractsUpdated -= value;
        }

        public event UpdatedHandler TransportUpdated
        {
            // PORTED_RVA: 0x5cbfaac
            add => _serverMercenariesCollection.TransportChanged += value;
            // PORTED_RVA: 0x5cbfb58
            remove => _serverMercenariesCollection.TransportChanged -= value;
        }

        public bool IsSerializable
        {
            // PORTED_RVA: 0x5cbfc04
            get => false;
        }

        public IEnumerable<IMercenary> ExistMercenaries
        {
            // PORTED_RVA: 0x5cbfc0c
            get => _serverMercenariesCollection.ExistMercenaries;
        }

        public BattlerTransportCollection Transports
        {
            // PORTED_RVA: 0x5cbfcb0
            get => _serverMercenariesCollection.TransportCollection;
        }

        public IEnumerable<IMercenaryToken> MercenaryTokens
        {
            // PORTED_RVA: 0x5cbfd54
            get => _serverMercenariesCollection.MercenaryTokens;
        }

        public IEnumerable<IMercenaryContract> MercenaryContracts
        {
            // PORTED_RVA: 0x5cbfdf8
            get => _serverMercenariesCollection.MercenaryContracts;
        }

        // PORTED_RVA: 0x5cbfe9c
        public Mercenaries(Player player)
        {
            _player = player;
        }

        // PORTED_RVA: 0x5cbfecc
        public bool CheckMercenaryLevelUpAvailable(string mercenaryId)
        {
            IEither<IValue, IMercenary> mercenaryEither = GetMercenary(mercenaryId);
            if (mercenaryEither.IsLeft)
            {
                return false;
            }

            IMercenary mercenary = mercenaryEither.AsRight;
            if (mercenary.ExperienceResource.IsOnMaximum)
            {
                return false;
            }

            IEnumerable<Fraction> fractions = mercenary.Description.Fractions;
            foreach (IMercenaryToken token in MercenaryTokens)
            {
                if (fractions.Intersect(token.Description.Fractions).Any() && CheckMercenaryLevelUp(mercenary, token))
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x5cc059c
        private static bool CheckMercenaryLevelUp(IMercenary mercenary, IMercenaryToken token)
        {
            long tokenExp = token.Amount * token.Description.ExperienceAmount;
            int needed = mercenary.ExperienceResource.Description.Levels[mercenary.ExperienceResource.CurrentLevel].ExperienceAmount;
            return needed - mercenary.ExperienceResource.Amount <= tokenExp;
        }

        // PORTED_RVA: 0x5cc084c
        public bool CheckMercenaryEvolveAvailable(string mercenaryId)
        {
            foreach (IMercenaryContract contract in MercenaryContracts)
            {
                if (contract.Description.Mercenary.Id != mercenaryId)
                {
                    continue;
                }

                IEither<IValue, IMercenary> mercenaryEither = GetMercenary(contract.Description.Mercenary.Id);
                if (mercenaryEither.IsLeft)
                {
                    return false;
                }

                IMercenary mercenary = mercenaryEither.AsRight;
                bool canGrade = mercenary.Description.Grades[mercenary.Grade.Value].Check(_player.Context.SyncModels.UserEntities.UserEntity)
                    && mercenary.Grade.Value < mercenary.Description.Grades.Length - 1
                    && mercenary.ExperienceResource.IsOnMaximum;
                return canGrade && contract.Amount >= mercenary.Description.Grades[mercenary.Grade.Value].ContractsAmount;
            }

            return false;
        }

        // PORTED_RVA: 0x5cc1294
        protected override void OnActivate()
        {
            _serverMercenariesCollection = _player.Context.SyncModels.UserEntities.UserEntity.Mercenaries;
            _tokens = _serverMercenariesCollection.GetProperty<MercenariesTokens>("tokens").Item2;
            _contracts = _serverMercenariesCollection.GetProperty<MercenariesContracts>("contracts").Item2;
            _serverMercenariesCollection.Changed += OnChanged;
            _serverMercenariesCollection.Updated += OnUpdated;
        }

        // PORTED_RVA: 0x5cc0458
        public IEither<IValue, IMercenary> GetMercenary(string mercenaryId)
        {
            if (!_inited)
            {
                return new Left<IValue, IMercenary>(new StringValue("Not inited"));
            }

            return _serverMercenariesCollection.GetMercenary(mercenaryId);
        }

        // PORTED_RVA: 0x5cc173c
        public List<IMercenary> GetMercenariesInCar()
        {
            List<IMercenary> result = new List<IMercenary>();
            IEither<IValue, IBattlerTransport> current = _serverMercenariesCollection.TransportCollection.GetCurrent();
            if (!current.IsRight)
            {
                return result;
            }

            foreach (IBattlerTransportSlot slot in current.AsRight)
            {
                IEither<IValue, IMercenary> mercenaryEither = GetMercenary(slot.MercenaryId);
                if (!mercenaryEither.IsLeft && slot.Description.Type == BattlerTransportSlotType.Common)
                {
                    result.Add(mercenaryEither.AsRight);
                }
            }

            return result;
        }

        // PORTED_RVA: 0x5cc1e58
        public IEither<IValue, IMercenaryToken> GetMercenaryToken(string mercenaryTokenId)
        {
            if (!_inited)
            {
                return new Left<IValue, IMercenaryToken>(new StringValue("Not inited"));
            }

            if (_tokens.TryGetProperty(mercenaryTokenId, out IMercenaryToken token))
            {
                return new Right<IValue, IMercenaryToken>(token);
            }

            return new Left<IValue, IMercenaryToken>(new StringValue("No such token " + mercenaryTokenId));
        }

        // PORTED_RVA: 0x5cc1fe4
        public IEither<IValue, IMercenaryContract> GetMercenaryContractById(string mercenaryContractId)
        {
            if (!_inited)
            {
                return new Left<IValue, IMercenaryContract>(new StringValue("Not inited"));
            }

            if (_contracts.TryGetProperty(mercenaryContractId, out IMercenaryContract contract))
            {
                return new Right<IValue, IMercenaryContract>(contract);
            }

            return new Left<IValue, IMercenaryContract>(new StringValue("No such contract " + mercenaryContractId));
        }

        // PORTED_RVA: 0x5cc2170
        public IEnumerable<IMercenaryToken> GetMercenaryTokensByPredicate(Func<IMercenaryToken, bool> predicate)
        {
            return _tokens.GetConditionedProperties(predicate);
        }

        // PORTED_RVA: 0x5cc21c8
        public IEnumerable<MercenaryTokenDescription> GetAllPossibleTokensByMercenary(IMercenary mercenary)
        {
            HashSet<MercenaryTokenDescription> result = new HashSet<MercenaryTokenDescription>();
            foreach (MercenaryTokenDescription token in MercenaryTokenDescription.Enum)
            {
                foreach (Fraction fraction in token.Fractions)
                {
                    if (mercenary.Description.Fractions.Contains(fraction) && !result.Contains(token))
                    {
                        result.Add(token);
                    }
                }
            }

            return result;
        }

        // PORTED_RVA: 0x5cc2860
        public IEither<IValue, IMercenaryContract> GetMercenaryContract(string mercenaryId)
        {
            if (!_inited)
            {
                return new Left<IValue, IMercenaryContract>(new StringValue("Not inited"));
            }

            if (_contracts.TryGetProperty(mercenaryId, out IMercenaryContract contract))
            {
                return new Right<IValue, IMercenaryContract>(contract);
            }

            return new Left<IValue, IMercenaryContract>(new StringValue("No such contract " + mercenaryId));
        }

        // PORTED_RVA: 0x5cc29ec
        public IEnumerator<IMercenary> GetEnumerator()
        {
            return _serverMercenariesCollection.GetEnumerator();
        }

        // PORTED_RVA: 0x5cc2a8c
        IEnumerator IEnumerable.GetEnumerator()
        {
            return _serverMercenariesCollection.GetEnumerator();
        }

        // PORTED_RVA: 0x5cc2a90
        private void OnUpdated()
        {
            CallChanged();
        }

        // PORTED_RVA: 0x5cc2ac8
        private void OnChanged(IProperty property)
        {
            CallChanged();
        }

        // PORTED_RVA: 0x5cc2aac
        private void CallChanged()
        {
            Changed?.Invoke();
        }

        // PORTED_RVA: 0x5cc2ae4
        protected override void OnDeactivate()
        {
            _serverMercenariesCollection.Changed -= OnChanged;
            _serverMercenariesCollection.Updated -= OnUpdated;
        }

        // PORTED_RVA: 0x5cc2c98
        public void Serialize(ISerializeWriter writer)
        {
            throw new NotImplementedException();
        }
    }
}
