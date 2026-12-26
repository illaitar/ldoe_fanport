// PORTED_CLASS: Assets.Core.Models.Randoms.RandomModels
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Models.Description;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Extensions;

namespace Assets.Core.Models.Randoms
{
    public class RandomModels : DebugDictionary<string, IRandomModel>, IModel, ISerializableObject
    {
        // PORTED_RVA: 0x5c4b0bc
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5c4b0c4
        public RandomModels(Descriptions<RandomModelsDescription> descrNode, IDictionary<string, object> initNode)
        {
            foreach (KeyValuePair<string, RandomModelsDescription> pair in descrNode)
            {
                IRandomModel model = FactoryManager.Factory.Build<IRandomModel>(pair.Value.Type, pair.Key, initNode.GetInt(pair.Key));
                Add(model.Id, model);
            }
        }

        // PORTED_RVA: 0x5c4b47c
        public void ActivateTempState()
        {
            foreach (IRandomModel model in Values)
            {
                if (!(model is SetSinRandomModel))
                {
                    model.ActivateTempState();
                }
            }
        }

        // PORTED_RVA: 0x5c4b674
        public void DeactivateTempState()
        {
            foreach (IRandomModel model in Values)
            {
                if (!(model is SetSinRandomModel))
                {
                    model.DeactivateTempState(false);
                }
            }
        }

        // PORTED_RVA: 0x5c4b870
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            bool hasPrevious = false;
            foreach (KeyValuePair<string, IRandomModel> pair in this)
            {
                if (hasPrevious)
                {
                    writer.NextValue();
                }
                writer.WriteKeyValue(pair.Key, pair.Value.Seed);
                hasPrevious = true;
            }
            writer.WriteDictionaryEnd();
        }
    }
}
