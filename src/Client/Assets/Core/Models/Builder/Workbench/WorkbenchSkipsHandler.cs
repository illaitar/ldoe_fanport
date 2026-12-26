// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.WorkbenchSkipsHandler
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users;
using Common.ReactCore;
using Extensions;

namespace Assets.Core.Models.Builder.Workbench
{
    public class WorkbenchSkipsHandler : BaseCoreController, IWorkbenchFreeSkipsHandler, IController, IModel, ISerializableObject
    {
        private readonly List<FreeSkipModel> _skips;

        // PORTED_RVA: 0x5ea8360
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5ea8368
        public WorkbenchSkipsHandler(
            Player player,
            IDictionary<string, FreeSkipDescription> freeSkips,
            IDictionary<string, object> initNode)
        {
            _skips = new List<FreeSkipModel>();
            foreach (KeyValuePair<string, FreeSkipDescription> kvp in freeSkips)
            {
                IDictionary<string, object> skipNode = initNode.TryGetNode(kvp.Key);
                _skips.Add(new FreeSkipModel(kvp.Value, player, skipNode));
            }
        }

        // PORTED_RVA: 0x5ea8784
        protected override void OnActivate()
        {
            foreach (FreeSkipModel skip in _skips)
            {
                skip.Activate();
            }
        }

        // PORTED_RVA: 0x5ea88b4
        public bool FreeSkipAvailable(string recipeId)
        {
            return _skips.Any(skip => skip.GetSkipsCount(recipeId) > 0);
        }

        // PORTED_RVA: 0x5ea89a4
        public int GetFreeSkipsCount(string recipeId)
        {
            return _skips.Sum(skip => skip.GetSkipsCount(recipeId));
        }

        // PORTED_RVA: 0x5ea8a94
        public void ConsumeSkip(string recipeId)
        {
            ConsumeFirstAvailableSkip(recipeId);
        }

        // PORTED_RVA: 0x5ea8a98
        private void ConsumeFirstAvailableSkip(string recipeId)
        {
            foreach (FreeSkipModel skip in _skips)
            {
                if (skip.SkipAvailable(recipeId))
                {
                    skip.ConsumeSkip(recipeId);
                    return;
                }
            }
        }

        // PORTED_RVA: 0x5ea8bf0
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            for (int i = 0; i < _skips.Count; i++)
            {
                FreeSkipModel skip = _skips[i];
                writer.WriteKeyValue(skip.Id, skip);
                if (i < _skips.Count - 1)
                {
                    writer.NextValue();
                }
            }

            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5ea8e3c
        protected override void OnDeactivate()
        {
            foreach (FreeSkipModel skip in _skips)
            {
                skip.Deactivate();
            }
        }
    }
}
