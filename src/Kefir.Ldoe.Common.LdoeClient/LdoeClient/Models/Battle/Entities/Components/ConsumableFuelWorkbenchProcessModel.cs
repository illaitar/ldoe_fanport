// PORTED_CLASS: LdoeClient.Models.Battle.Entities.Components.ConsumableFuelWorkbenchProcessModel
using Framework.Legacy.Ecs.Timers;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Fields.Base;
using Models.Model.WorkbenchRecipeDescription;
using Models.Workbench;

namespace LdoeClient.Models.Battle.Entities.Components
{
    public class ConsumableFuelWorkbenchProcessModel : BaseProcessModel, IWorkbenchProcessModel, IProcessModel, IListener
    {
        private readonly IFuelWorkbenchUtils _fuelWorkbenchUtils;
        private readonly ILongField _ts;
        private readonly ILongField _fuelTime;
        private readonly ILongField _processedTime;

        // PORTED_RVA: 0x8a52234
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

                if (_ts.Value > 0)
                {
                    return recipe.Time - (_processedTime.Value + _timers.Now) + _ts.Value;
                }

                return recipe.Time - _processedTime.Value;
            }
        }

        // PORTED_RVA: 0x8a52660
        public IWorkbenchRecipeDescription Recipe
        {
            get
            {
                return _fuelWorkbenchUtils.GetRecipe();
            }
        }

        // PORTED_RVA: 0x8a52704
        public override bool InProgress
        {
            get
            {
                return _ts.Value > 0 && Recipe != null;
            }
        }

        // PORTED_RVA: 0x8a527cc
        public override bool IsProcessStarted
        {
            get
            {
                return _timers.Now < _endTime;
            }
        }

        // PORTED_RVA: 0x8a51a94
        public ConsumableFuelWorkbenchProcessModel(
            ITimers timers,
            IFuelWorkbenchUtils fuelWorkbenchUtils,
            ILongField ts,
            ILongField fuelTime,
            ILongField processedTime)
            : base(timers)
        {
            _fuelWorkbenchUtils = fuelWorkbenchUtils;
            _ts = ts;
            _fuelTime = fuelTime;
            _processedTime = processedTime;
        }

        // PORTED_RVA: 0x8a51f30
        private void OnTsValueChanged(string entityId, long oldValue, long newValue)
        {
            if (newValue <= 0)
            {
                Stop();
                return;
            }

            Start(_fuelTime.Value + newValue);
        }

        // PORTED_RVA: 0x8a52008
        private void OnFuelTimeChanged(string entityId, long oldValue, long newValue)
        {
            if (newValue <= 0)
            {
                Stop();
                return;
            }

            Start(_ts.Value + newValue);
        }

        // PORTED_RVA: 0x8a520e0
        private void OnProcessedTimeChanged(string entityId, long oldValue, long newValue)
        {
            if (InProgress)
            {
                Start(_ts.Value + _fuelTime.Value);
            }
            else
            {
                Stop();
            }
        }

        // PORTED_RVA: 0x8a5287c
        public override void AddListener()
        {
            if (InProgress)
            {
                Start(_ts.Value + _fuelTime.Value);
            }

            _ts.ValueChanged += OnTsValueChanged;
            _fuelTime.ValueChanged += OnFuelTimeChanged;
            _processedTime.ValueChanged += OnProcessedTimeChanged;
        }

        // PORTED_RVA: 0x8a52b8c
        public override void RemoveListener()
        {
            _ts.ValueChanged -= OnTsValueChanged;
            _fuelTime.ValueChanged -= OnFuelTimeChanged;
            _processedTime.ValueChanged -= OnProcessedTimeChanged;
        }
    }
}
