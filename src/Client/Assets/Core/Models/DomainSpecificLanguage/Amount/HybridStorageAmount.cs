// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.HybridStorageAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;
using Framework.Legacy.Core.Property;
using Models.Model.HybridStorageModel;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class HybridStorageAmount : Amount
    {
        private readonly string[] _path;

        // PORTED_RVA: 0x47d3864
        public HybridStorageAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _path = descrNode.GetString("path", string.Empty).Split('.');
        }

        // PORTED_RVA: 0x47d3908
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            if (_path.Length == 0)
            {
                return 0.0;
            }

            IProperty current = entity.Context.SyncModels.UserModel.HybridStorageModel;
            foreach (string segment in _path)
            {
                if (!TryGetInnerProperty(current, segment, out current))
                {
                    return 0.0;
                }
            }

            return TryAsDouble(current).Item2;
        }

        // PORTED_RVA: 0x47d3b1c
        private bool TryGetInnerProperty(IProperty property, string propertyId, out IProperty outProperty)
        {
            outProperty = null;
            if (property is OpenDictionaryProperty openDictionary)
            {
                return openDictionary.TryGetProperty(propertyId, out outProperty);
            }
            if (property is IHybridStorageModel hybridStorage)
            {
                return hybridStorage.TryGetProperty(propertyId, out outProperty);
            }
            return false;
        }

        // PORTED_RVA: 0x47d3cf8
        private (bool, double) TryAsDouble(IProperty property)
        {
            switch (property)
            {
                case Framework.Legacy.Core.Property.DoubleProperty doubleProperty:
                    return (true, doubleProperty.Value);
                case FloatProperty floatProperty:
                    return (true, floatProperty.Value);
                case Framework.Legacy.Core.Property.IntProperty intProperty:
                    return (true, intProperty.Value);
                case ByteProperty byteProperty:
                    return (true, byteProperty.Value);
                case BoolProperty boolProperty:
                    return (true, boolProperty.Value ? 1.0 : 0.0);
                case LongProperty longProperty:
                    return (true, longProperty.Value);
                case ShortProperty shortProperty:
                    return (true, shortProperty.Value);
                default:
                    return (false, 0.0);
            }
        }
    }
}
