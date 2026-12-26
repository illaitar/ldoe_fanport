// PORTED_CLASS: LdoeClient.Models.Battle.Entities.Components.ResourceFieldsModel
using System.Collections.Generic;
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Resource;
using Framework.Legacy.Resource.Renewable;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Fields.Base;
using Models.Entities;

namespace LdoeClient.Models.Battle.Entities.Components
{
    public class ResourceFieldsModel : IResourceFieldsModel, IListener
    {
        private readonly IDictionary<string, IResourceField> _fields = new Dictionary<string, IResourceField>();

        // PORTED_RVA: 0x8a537d8
        public ResourceFieldsModel(IUpdater<IBattleCharacterEntity> updater, IModels<IResource> resources)
        {
            foreach (string key in resources.Keys)
            {
                IResource resource = resources[key];
                IResourceField field;
                if (resource.Description.Type == "renewable")
                {
                    field = new RenewableResourceField(updater, (RenewableResource)resource);
                }
                else
                {
                    field = new ResourceField(updater, resource);
                }

                _fields.Add(key, field);
            }
        }

        // PORTED_RVA: 0x6818284
        public T GetResourceField<T>(string id) where T : IResourceField
        {
            return (T)_fields[id];
        }

        // PORTED_RVA: 0x8a53e34
        public void AddListener()
        {
            foreach (IResourceField field in _fields.Values)
            {
                field.AddListener();
            }
        }

        // PORTED_RVA: 0x8a541b8
        public void RemoveListener()
        {
            foreach (IResourceField field in _fields.Values)
            {
                field.RemoveListener();
            }
        }
    }
}
