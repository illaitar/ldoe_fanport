// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.StagesExecutor
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Client.Models.Common;
using Common.ReactCore;

namespace Assets.Core.Models.RegionalEncounters
{
    public abstract class StagesExecutor : BaseCoreController, IStagesExecutor, IController, IUpdated
    {
        private readonly IStageModel[] _firstStageModels;
        private readonly IStageModel[] _secondStageModels;
        private ValueTuple<IStageModel[], IStageModel[]> _stageModels;

        // PORTED_RVA: 0x5e178bc
        // PORTED_RVA: 0x5e17958
        public event Action ModelChanged = delegate { };

        public IStageModel TargetStageModel
        {
            // PORTED_RVA: 0x5e179f4
            get => _stageModels.Item1[_stageModels.Item1.Length - 1];
        }

        public bool IsLastStage
        {
            // PORTED_RVA: 0x5e1733c
            get => _stageModels.Item1[_stageModels.Item1.Length - 1] == _secondStageModels[_secondStageModels.Length - 1];
        }

        protected abstract bool IsDetachPreviousStage { get; }

        // PORTED_RVA: 0x5e174d8
        // PORTED_RVA: 0x5e190c4
        protected StagesExecutor(IStageModel[] firstStageModels, IStageModel[] secondStageModels, bool isFirstStageCompleted)
        {
            _firstStageModels = firstStageModels;
            _secondStageModels = secondStageModels;
            _stageModels = isFirstStageCompleted
                ? new ValueTuple<IStageModel[], IStageModel[]>(secondStageModels, firstStageModels)
                : new ValueTuple<IStageModel[], IStageModel[]>(firstStageModels, secondStageModels);
        }

        // PORTED_RVA: 0x5e17a28
        void IStagesExecutor.Reset()
        {
            foreach (IStageModel stage in GetStageModels())
            {
                stage.Reset();
            }

            _stageModels = new ValueTuple<IStageModel[], IStageModel[]>(_firstStageModels, _secondStageModels);
        }

        // PORTED_RVA: 0x5e17dcc
        void IStagesExecutor.SetDependencies()
        {
            for (int i = 0; i < _stageModels.Item1.Length; i++)
            {
                _stageModels.Item1[i].SetDependencies();
            }
        }

        // PORTED_RVA: 0x5e17eb4
        void IStagesExecutor.ResetDependencies()
        {
            foreach (IStageModel stage in GetStageModels())
            {
                stage.ResetDependencies();
            }
        }

        // PORTED_RVA: 0x5e181cc
        protected override void OnActivate()
        {
            AttachCurrentStage();
            ResetInactiveStagesDependencies();
            foreach (IStageModel stage in GetStageModels())
            {
                stage.Changed += CallModelChanged;
            }
        }

        // PORTED_RVA: 0x5e18634
        private void ResetInactiveStagesDependencies()
        {
            foreach (IStageModel stage in GetStageModels())
            {
                if (!_stageModels.Item1.Contains(stage))
                {
                    stage.ResetDependencies();
                }
            }
        }

        // PORTED_RVA: 0x5e18988
        void IUpdated.Update(double deltaTime)
        {
            for (int i = 0; i < _stageModels.Item1.Length; i++)
            {
                _stageModels.Item1[i].Update(deltaTime);
            }
        }

        // PORTED_RVA: 0x5e17d84
        public IEnumerable<IStageModel> GetStageModels()
        {
            return _firstStageModels.Union(_secondStageModels);
        }

        // PORTED_RVA: 0x5e18a7c
        public virtual void SetNextStage()
        {
            if (IsDetachPreviousStage)
            {
                DetachCurrentStage();
            }

            _stageModels = new ValueTuple<IStageModel[], IStageModel[]>(_stageModels.Item2, _stageModels.Item1);
            StartTargetStageModel();
            AttachCurrentStage();
        }

        // PORTED_RVA: 0x5e18c0c
        public void StartTargetStageModel()
        {
            TargetStageModel.Start();
        }

        // PORTED_RVA: 0x5e18cb8
        private void CallModelChanged()
        {
            ModelChanged();
        }

        // PORTED_RVA: 0x5e1854c
        private void AttachCurrentStage()
        {
            for (int i = 0; i < _stageModels.Item1.Length; i++)
            {
                _stageModels.Item1[i].Attach();
            }
        }

        // PORTED_RVA: 0x5e18b24
        private void DetachCurrentStage()
        {
            for (int i = 0; i < _stageModels.Item1.Length; i++)
            {
                _stageModels.Item1[i].Detach();
            }
        }

        // PORTED_RVA: 0x5e18cd8
        protected override void OnDeactivate()
        {
            foreach (IStageModel stage in GetStageModels())
            {
                stage.Changed -= CallModelChanged;
            }

            DetachCurrentStage();
        }
    }
}
