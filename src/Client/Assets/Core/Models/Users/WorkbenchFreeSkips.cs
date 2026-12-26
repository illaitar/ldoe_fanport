// PORTED_CLASS: Assets.Core.Models.Users.WorkbenchFreeSkips
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Description;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Extensions;

namespace Assets.Core.Models.Users
{
    public class WorkbenchFreeSkips : BaseCoreController, IModel, ISerializableObject
    {
        private readonly Dictionary<string, IWorkbenchFreeSkipsHandler> _freeSkips = new Dictionary<string, IWorkbenchFreeSkipsHandler>();
        private readonly IWorkbenchFreeSkipsHandler _emptyWorkbenchFreeSkipsHandlerInstance = new EmptyWorkbenchFreeSkipsHandler();

        // PORTED_RVA: 0x5fac168
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5f98d2c
        public WorkbenchFreeSkips(Player player, Descriptions<IWorkbenchDescription> workbenchDescriptions, IDictionary<string, object> initNode)
        {
            foreach (KeyValuePair<string, IWorkbenchDescription> pair in workbenchDescriptions.Where(x => x.Value.FreeSkips.Count > 0))
            {
                _freeSkips.Add(pair.Key, new WorkbenchSkipsHandler(player, pair.Value.FreeSkips, initNode.TryGetNode(pair.Key)));
            }
        }

        // PORTED_RVA: 0x5fac170
        protected override void OnActivate()
        {
            foreach (IWorkbenchFreeSkipsHandler handler in _freeSkips.Values)
            {
                handler.Activate();
            }
        }

        // PORTED_RVA: 0x5fac330
        public IWorkbenchFreeSkipsHandler GetSkipsHandler(string workbenchId)
        {
            return _freeSkips.TryGetValue(workbenchId, out IWorkbenchFreeSkipsHandler handler)
                ? handler
                : _emptyWorkbenchFreeSkipsHandlerInstance;
        }

        // PORTED_RVA: 0x5fac3b0
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            int index = 0;
            foreach ((string key, IWorkbenchFreeSkipsHandler value) in _freeSkips)
            {
                writer.WriteKeyValue(key, (ISerializableObject)value);
                if (index < _freeSkips.Count - 1)
                {
                    writer.NextValue();
                }
                index++;
            }
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5fac720
        protected override void OnDeactivate()
        {
            foreach (IWorkbenchFreeSkipsHandler handler in _freeSkips.Values)
            {
                handler.Deactivate();
            }
        }
    }
}
