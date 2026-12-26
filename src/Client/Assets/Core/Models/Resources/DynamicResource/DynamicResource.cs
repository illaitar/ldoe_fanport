// PORTED_CLASS: Assets.Core.Models.Resources.DynamicResource.DynamicResource
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Model;
using Assets.Core.Models.Resources.Description;
using Assets.Core.Models.SerializableModels;
using Core.Models.Typed;

namespace Assets.Core.Models.Resources.DynamicResource
{
    public sealed class DynamicResource : IResource, IIdentified, ITyped, IModel, ISerializableObject
    {
        private readonly IResource _modifiableResource;
        private readonly IDynamicResourceModifiersExtractor _modifiersExtractor;
        private readonly Dictionary<DynamicResourceModifier.Type, ResourceModifiersCollection> _modifiersInfo;
        private double _baseAmount;

        // PORTED_RVA: 0x5c37e58
        // PORTED_RVA: 0x5c37ef4
        public event ResourceAmountHandler AmountChanged;

        // PORTED_RVA: 0x5c37f90
        // PORTED_RVA: 0x5c3802c
        public event ResourceAmountHandler AmountStartChanging;

        // PORTED_RVA: 0x5c380c8
        public string Id { get; }

        // PORTED_RVA: 0x5c380d0
        public string Type { get; }

        // PORTED_RVA: 0x5c380d8
        public bool IsSerializable => _modifiableResource.IsSerializable;

        // PORTED_RVA: 0x5c38178
        public bool IsDefault => _modifiableResource.IsDefault;

        // PORTED_RVA: 0x5c3821c
        public IEntity Entity => _modifiableResource.Entity;

        // PORTED_RVA: 0x5c382c0
        public double AddedAmount => _modifiableResource.AddedAmount;

        // PORTED_RVA: 0x5c38364
        public DynamicResource(IResource modifiableResource, IDynamicResourceModifiersExtractor modifiersExtractor)
        {
            _modifiersInfo = new Dictionary<DynamicResourceModifier.Type, ResourceModifiersCollection>
            {
                [DynamicResourceModifier.Type.Additive] = new ResourceModifiersCollection(
                    0.0,
                    (totalAmount, operand) => totalAmount + operand,
                    (totalAmount, operand) => totalAmount - operand),
                [DynamicResourceModifier.Type.Multiplicative] = new ResourceModifiersCollection(
                    1.0,
                    (totalAmount, operand) => totalAmount * operand,
                    (totalAmount, operand) => totalAmount / operand)
            };

            Id = modifiableResource.Id;
            Type = modifiableResource.Type;
            _baseAmount = modifiableResource.GetAmount();
            _modifiableResource = modifiableResource;
            _modifiersExtractor = modifiersExtractor;
            modifiableResource.AmountChanged += OnModifiableResourceChanged;
        }

        // PORTED_RVA: 0x5c389cc
        private void OnModifiableResourceChanged(IResource resource, double oldValue, double newValue)
        {
            double oldAmount = GetAmount();
            _baseAmount = _modifiableResource.GetAmount();
            double newAmount = GetAmount();
            CallAmountChanged(oldAmount, newAmount);
        }

        // PORTED_RVA: 0x5c38ba4
        public void SetAmount(double value)
        {
            double diff = value - GetAmount();
            _modifiableResource.AddAmount(diff);
        }

        // PORTED_RVA: 0x5c38bcc
        public void AddAmount(double value)
        {
            _modifiableResource.AddAmount(value);
        }

        // PORTED_RVA: 0x5c38c80
        public void AcceptAddedAmount()
        {
            if (AddedAmount != 0.0)
            {
                _modifiableResource.AcceptAddedAmount();
            }
        }

        // PORTED_RVA: 0x661c48c
        public TDescription GetDescription<TDescription>() where TDescription : IResourceDescription
        {
            return _modifiableResource.GetDescription<TDescription>();
        }

        // PORTED_RVA: 0x5c38aa0
        public double GetAmount()
        {
            double add = _modifiersInfo[DynamicResourceModifier.Type.Additive].TotalAmount;
            double mult = _modifiersInfo[DynamicResourceModifier.Type.Multiplicative].TotalAmount;
            return mult * (add + _baseAmount);
        }

        // PORTED_RVA: 0x5c38d40
        public double GetAmountForUi()
        {
            double add = _modifiersInfo[DynamicResourceModifier.Type.Additive].GetAmountForUi();
            double mult = _modifiersInfo[DynamicResourceModifier.Type.Multiplicative].GetAmountForUi();
            return mult * (add + _baseAmount);
        }

        // PORTED_RVA: 0x5c38fbc
        public double GetAmountExceptExtractor(IDynamicResourceModifiersExtractor extractor)
        {
            double add = _modifiersInfo[DynamicResourceModifier.Type.Additive].TotalAmount;
            double mult = _modifiersInfo[DynamicResourceModifier.Type.Multiplicative].TotalAmount;
            double exceptMult = 0.0;
            double exceptAdd = 0.0;
            foreach (DynamicResourceModifier modifier in extractor.Extract(Id))
            {
                if (modifier.TargetType == DynamicResourceModifier.Type.Additive)
                {
                    exceptAdd += modifier.Amount;
                }
                else if (modifier.TargetType == DynamicResourceModifier.Type.Multiplicative)
                {
                    exceptMult += modifier.Amount;
                }
            }
            return (mult - exceptMult) * ((add + _baseAmount) - exceptAdd);
        }

        // PORTED_RVA: 0x5c3937c
        public void AddModifier(DynamicResourceModifier modifier)
        {
            double oldAmount = GetAmount();
            _modifiersInfo[modifier.TargetType].Add(modifier);
            double newAmount = GetAmount();
            CallAmountChanged(oldAmount, newAmount);
        }

        // PORTED_RVA: 0x5c39538
        public void RemoveModifier(DynamicResourceModifier modifier)
        {
            double oldAmount = GetAmount();
            if (_modifiersInfo[modifier.TargetType].Remove(modifier))
            {
                double newAmount = GetAmount();
                CallAmountChanged(oldAmount, newAmount);
            }
        }

        // PORTED_RVA: 0x5c39724
        public void RestoreModifiers()
        {
            double oldAmount = GetAmount();
            _modifiersInfo.Values.ForEach(modifiersCollection => modifiersCollection.Clear());
            _modifiersExtractor.Extract(Id).ForEach(AddModifier);
            double newAmount = GetAmount();
            CallAmountChanged(oldAmount, newAmount);
        }

        // PORTED_RVA: 0x5c39970
        public IResource Clone()
        {
            DynamicResource clone = new DynamicResource(_modifiableResource.Clone(), _modifiersExtractor);
            clone.RestoreModifiers();
            return clone;
        }

        // PORTED_RVA: 0x5c39a60
        public void Serialize(ISerializeWriter writer)
        {
            _modifiableResource.Serialize(writer);
        }

        // PORTED_RVA: 0x5c38b34
        private void CallAmountChanged(double oldValue, double newValue)
        {
            AmountStartChanging?.Invoke(this, oldValue, newValue);
            AmountChanged?.Invoke(this, oldValue, newValue);
        }
    }
}
