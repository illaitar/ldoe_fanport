// PORTED_CLASS: Assets.Core.Models.PlayerCollections.PlayerCollectionModels
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Model;
using Extensions;

namespace Assets.Core.Models.PlayerCollections
{
    public class PlayerCollectionModels : Entity.Entity, IEnumerable<IBuildingCollection>, IEnumerable
    {
        // PORTED_RVA: 0x5ca85bc
        public PlayerCollectionModels(EntityContext context, Descriptions<IBuildingCollectionDescription> collectionDescriptions, IDictionary<string, object> initNode)
            : base("collections", context)
        {
            foreach (KeyValuePair<string, IBuildingCollectionDescription> kvp in collectionDescriptions)
            {
                AddProperty(kvp.Key, new BuildingCollection(context, kvp.Value, initNode.TryGetNode(kvp.Key)));
            }
        }

        // PORTED_RVA: 0x5ca87c0
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            bool needNext = false;
            foreach (KeyValuePair<string, IModel> kvp in _properties)
            {
                if (needNext)
                {
                    writer.NextValue();
                }
                writer.WriteKeyValue(kvp.Key, kvp.Value);
                needNext = true;
            }
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5ca8c3c
        public IEnumerator<IBuildingCollection> GetEnumerator()
        {
            return _properties.Values.Select(model => (IBuildingCollection)model).GetEnumerator();
        }

        // PORTED_RVA: 0x5ca8e30
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
