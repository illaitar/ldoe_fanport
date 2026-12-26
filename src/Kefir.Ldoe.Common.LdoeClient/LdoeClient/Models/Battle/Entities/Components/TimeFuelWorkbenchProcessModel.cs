// PORTED_CLASS: LdoeClient.Models.Battle.Entities.Components.TimeFuelWorkbenchProcessModel
using System;
using Framework.Legacy.Ecs.Timers;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Fields.Base;
using Models.Model.WorkbenchRecipeDescription;
using Models.Workbench;

namespace LdoeClient.Models.Battle.Entities.Components
{
    public class TimeFuelWorkbenchProcessModel : BaseProcessModel, IWorkbenchProcessModel, IProcessModel, IListener
    {
        private readonly IFuelWorkbenchUtils _fuelWorkbenchUtils;
        private readonly ILongField _ts;
        private readonly ILongField _fuelTs;

        // PORTED_RVA: 0x8a58ab4
        public override long RemainingTime
        {
            get
            {
                IWorkbenchRecipeDescription recipe = _fuelWorkbenchUtils.GetRecipe();
                if (recipe == null)
                {
                    return 0;
                }

                if (!_fuelWorkbenchUtils.CanAddResultItems(recipe))
                {
                    return 0;
                }

                long ts = _ts.Value;
                long fuelTs = _fuelTs.Value;
                if (fuelTs <= _timers.Now)
                {
                    long elapsed = Math.Max(0L, fuelTs - ts);
                    return recipe.Time - elapsed;
                }

                return recipe.Time + ts - _timers.Now;
            }
        }

        // PORTED_RVA: 0x8a58ec4
        public override bool IsProcessStarted
        {
            get
            {
                return _timers.Now < _endTime;
            }
        }

        // PORTED_RVA: 0x8a58f74
        public override bool InProgress
        {
            get
            {
                if (_fuelTs.Value > _timers.Now)
                {
                    return Recipe != null;
                }

                return false;
            }
        }

        // PORTED_RVA: 0x8a590b4
        public IWorkbenchRecipeDescription Recipe
        {
            get
            {
                return _fuelWorkbenchUtils.GetRecipe();
            }
        }

        // PORTED_RVA: 0x8a58610
        public TimeFuelWorkbenchProcessModel(ITimers timers, IFuelWorkbenchUtils fuelWorkbenchUtils, ILongField ts, ILongField fuelTs)
            : base(timers)
        {
            _fuelWorkbenchUtils = fuelWorkbenchUtils;
            _ts = ts;
            _fuelTs = fuelTs;
        }

        // PORTED_RVA: 0x8a589d4
        private void OnTsValueChanged(string entityId, long oldValue, long newValue)
        {
            if (newValue > 0)
            {
                Start(_fuelTs.Value);
            }
            else
            {
                Start(newValue);
            }
        }

        // PORTED_RVA: 0x8a58aa8
        private void OnFuelTsChanged(string entityId, long oldValue, long newValue)
        {
            Start(newValue);
        }

        // PORTED_RVA: 0x8a59158
        public override void AddListener()
        {
            if (InProgress)
            {
                Start(_fuelTs.Value);
            }

            _ts.ValueChanged += OnTsValueChanged;
            _fuelTs.ValueChanged += OnFuelTsChanged;
        }

        // PORTED_RVA: 0x8a5936c
        public override void RemoveListener()
        {
            _ts.ValueChanged -= OnTsValueChanged;
            _fuelTs.ValueChanged -= OnFuelTsChanged;
        }
    }
}
