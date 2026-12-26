// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.FreeSkipModel
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Builder.Workbench
{
    public class FreeSkipModel : BaseCoreController, IModel, ISerializableObject
    {
        private readonly FreeSkipDescription _description;
        private readonly Dictionary<string, int> _recipesToSkip = new Dictionary<string, int>();
        private readonly IRequirementObserver _requirementObserver;
        private FreeSkipState _state;

        // PORTED_RVA: 0x5e7dd10
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5e7dd18
        public string Id => _description.Id;

        // PORTED_RVA: 0x5e7dd30
        public FreeSkipModel(FreeSkipDescription description, Player player, IDictionary<string, object> initNode)
        {
            _description = description;
            _requirementObserver = FactoryManager.Factory.Build<IRequirementObserver>(((ITyped)_description.Requirement).Type, player, _description.Requirement);
            Deserialize(initNode);
        }

        // PORTED_RVA: 0x5e7e334
        protected override void OnActivate()
        {
            if (_state == FreeSkipState.Consumed)
            {
                return;
            }
            UpdateState(_requirementObserver.Check());
            Attach();
        }

        // PORTED_RVA: 0x5e7e44c
        private void Attach()
        {
            _requirementObserver.Changed += OnRequirementChanged;
            _requirementObserver.Attach();
        }

        // PORTED_RVA: 0x5e7e5a4
        private void OnRequirementChanged(IRequirementObserver observer)
        {
            UpdateState(observer.Check());
        }

        // PORTED_RVA: 0x5e7e424
        private void UpdateState(bool requirementSatisfied)
        {
            if (_state == FreeSkipState.Inactive)
            {
                if (requirementSatisfied)
                {
                    ActivateSkips();
                }
            }
            else if (_state == FreeSkipState.Active && !requirementSatisfied)
            {
                DeactivateSkips();
            }
        }

        // PORTED_RVA: 0x5e7e688
        private void ActivateSkips()
        {
            _state = FreeSkipState.Active;
            foreach ((string key, int value) in _description.RecipesToSkip)
            {
                if (!_recipesToSkip.ContainsKey(key))
                {
                    _recipesToSkip[key] = value;
                }
            }
        }

        // PORTED_RVA: 0x5e7e680
        private void DeactivateSkips()
        {
            _state = FreeSkipState.Inactive;
        }

        // PORTED_RVA: 0x5e7e9f0
        public bool SkipAvailable(string recipeId)
        {
            return GetSkipsCount(recipeId) > 0;
        }

        // PORTED_RVA: 0x5e7ea08
        public int GetSkipsCount(string recipeId)
        {
            if (_state != FreeSkipState.Active)
            {
                return 0;
            }
            if (!_recipesToSkip.TryGetValue(recipeId, out int count))
            {
                return 0;
            }
            return count;
        }

        // PORTED_RVA: 0x5e7ea90
        public void ConsumeSkip(string recipeId)
        {
            if (_state != FreeSkipState.Active)
            {
                return;
            }
            if (!_recipesToSkip.TryGetValue(recipeId, out int count))
            {
                return;
            }
            _recipesToSkip[recipeId] = count - 1;
            if (_recipesToSkip.Values.Sum() <= 0)
            {
                SetConsumed();
            }
        }

        // PORTED_RVA: 0x5e7eb80
        private void SetConsumed()
        {
            _state = FreeSkipState.Consumed;
            Detach();
        }

        // PORTED_RVA: 0x5e7df8c
        private void Deserialize(IDictionary<string, object> initNode)
        {
            _state = (FreeSkipState)initNode.GetInt("state");
            foreach ((string key, object value) in initNode.TryGetNode("remaining_skips"))
            {
                _recipesToSkip[key] = Convert.ToInt32(value);
            }
        }

        // PORTED_RVA: 0x5e7ece4
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("state", (int)_state);
            writer.NextValue();
            writer.WriteKey("remaining_skips");
            writer.WriteDictionaryStart();
            int index = 0;
            foreach ((string key, int value) in _recipesToSkip)
            {
                writer.WriteKeyValue(key, value);
                if (index < _recipesToSkip.Count - 1)
                {
                    writer.NextValue();
                }
                index++;
            }
            writer.WriteDictionaryEnd();
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5e7eb8c
        private void Detach()
        {
            _requirementObserver.Changed -= OnRequirementChanged;
            _requirementObserver.Detach();
        }

        // PORTED_RVA: 0x5e7f25c
        protected override void OnDeactivate()
        {
            Detach();
        }
    }
}
