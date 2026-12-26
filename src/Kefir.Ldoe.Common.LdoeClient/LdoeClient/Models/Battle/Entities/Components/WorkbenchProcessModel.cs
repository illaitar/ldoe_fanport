// PORTED_CLASS: LdoeClient.Models.Battle.Entities.Components.WorkbenchProcessModel
using System.Collections.Generic;
using Framework.Legacy.Ecs.Timers;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Fields.Base;
using Models.InventoryInfoAgent;
using Models.Model.InventoryItem;
using Models.Model.WorkbenchRecipeDescription;

namespace LdoeClient.Models.Battle.Entities.Components
{
    public class WorkbenchProcessModel : BaseProcessModel, IWorkbenchProcessModel, IProcessModel, IListener
    {
        private readonly IInventoryInfoAgent _source;
        private readonly IEnumerable<IWorkbenchRecipeDescription> _recipes;
        private readonly ILongField _endTs;

        // PORTED_RVA: 0x8a59708
        public override long RemainingTime
        {
            get
            {
                long remaining = _endTs.Value - _timers.Now;
                if (remaining < 0)
                {
                    remaining = 0;
                }

                IWorkbenchRecipeDescription recipe = Recipe;
                if (recipe != null && remaining >= recipe.Time)
                {
                    return recipe.Time;
                }

                return remaining;
            }
        }

        // PORTED_RVA: 0x8a59920
        public IWorkbenchRecipeDescription Recipe
        {
            get
            {
                foreach (IWorkbenchRecipeDescription recipe in _recipes)
                {
                    if (CanRemoveSourceItems(recipe))
                    {
                        return recipe;
                    }
                }

                return null;
            }
        }

        // PORTED_RVA: 0x8a59fa8
        public override bool IsProcessStarted
        {
            get
            {
                return _timers.Now < _endTime;
            }
        }

        // PORTED_RVA: 0x8a5a058
        public override bool InProgress
        {
            get
            {
                return RemainingTime > 0 && Recipe != null;
            }
        }

        // PORTED_RVA: 0x8a59500
        public WorkbenchProcessModel(
            ITimers timers,
            IInventoryInfoAgent source,
            IEnumerable<IWorkbenchRecipeDescription> recipes,
            ILongField endTs)
            : base(timers)
        {
            _source = source;
            _recipes = recipes;
            _endTs = endTs;
        }

        // PORTED_RVA: 0x8a596fc
        private void OnEndTsChanged(string entityId, long oldValue, long newValue)
        {
            Start(newValue);
        }

        // PORTED_RVA: 0x8a59bd8
        private bool CanRemoveSourceItems(IWorkbenchRecipeDescription recipe)
        {
            foreach (KeyValuePair<IInventoryItemDescription, int> item in recipe.SourceItems)
            {
                if (!_source.CheckRemove(item.Key, item.Value))
                {
                    return false;
                }
            }

            return true;
        }

        // PORTED_RVA: 0x8a5a098
        public override void AddListener()
        {
            if (InProgress)
            {
                Start(_endTs.Value);
            }

            _endTs.ValueChanged += OnEndTsChanged;
            _endTs.AddListener();
        }

        // PORTED_RVA: 0x8a5a284
        public override void RemoveListener()
        {
            _endTs.ValueChanged -= OnEndTsChanged;
            _endTs.RemoveListener();
        }
    }
}
