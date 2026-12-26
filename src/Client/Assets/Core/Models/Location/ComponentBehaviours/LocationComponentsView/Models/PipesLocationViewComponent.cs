// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models.PipesLocationViewComponent
using System;
using System.Collections.Generic;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Descriptions;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models
{
    public class PipesLocationViewComponent : LocationComponentViewBase<SimpleLocationComponentViewDescription>
    {
        private bool _enable;
        private PipeViewStatus[] _pipes;

        // PORTED_RVA: 0x5d2970c
        // PORTED_RVA: 0x5d29ef0
        public event Action EnableChanged;

        // PORTED_RVA: 0x5d297a8
        // PORTED_RVA: 0x5d29f8c
        public event Action<int> ConnectedChanged;

        // PORTED_RVA: 0x5d2965c
        // PORTED_RVA: 0x5d29e40
        public event Action<int> TypeChanged;

        // PORTED_RVA: 0x5d295ac
        // PORTED_RVA: 0x5d29d90
        public event Action<int> SelectedChanged;

        // PORTED_RVA: 0x5d294fc
        // PORTED_RVA: 0x5d29ce0
        public event Action<int> BrokenChanged;

        // PORTED_RVA: 0x5d29858
        // PORTED_RVA: 0x5d2a03c
        public event Action<int> GradeChanged;

        // PORTED_RVA: 0x5d2d5e0
        // PORTED_RVA: 0x5d2d5e8
        public string SupplyId { get; private set; }

        public bool Enable
        {
            // PORTED_RVA: 0x5d2d5f0
            get => _enable;
            // PORTED_RVA: 0x5d2d5f8
            set
            {
                if (_enable != value)
                {
                    _enable = value;
                    EnableChanged?.Invoke();
                    CallChanged();
                }
            }
        }

        // PORTED_RVA: 0x5d2d678
        // PORTED_RVA: 0x5d2d680
        public int Count { get; private set; }

        // PORTED_RVA: 0x5d2d688
        public PipesLocationViewComponent(SimpleLocationComponentViewDescription description, LocationModelView location)
            : base(description, location)
        {
        }

        // PORTED_RVA: 0x5d225e4
        public IEnumerable<int> GetExistIndexes()
        {
            for (int i = 0; i < _pipes.Length; i++)
            {
                if (_pipes[i].Type != PipeType.None)
                {
                    yield return i;
                }
            }
        }

        // PORTED_RVA: 0x5d2d71c
        public void InitPipesArray(BuilderPipesLocationComponent pipesComponent, int pipeCount)
        {
            SupplyId = pipesComponent.Description.SupplyId;
            Count = pipeCount;
            _pipes = new PipeViewStatus[pipeCount];
        }

        // PORTED_RVA: 0x5d2d7b4
        public void DeletePipe(int index)
        {
            _pipes[index].Broken = false;
            _pipes[index].Selected = false;
            _pipes[index].Type = PipeType.None;
            TypeChanged?.Invoke(index);
            CallChanged();
        }

        // PORTED_RVA: 0x5d2d858
        public void SetPipeType(int index, PipeType type)
        {
            if (_pipes[index].Type != type)
            {
                _pipes[index].Type = type;
                TypeChanged?.Invoke(index);
                CallChanged();
            }
        }

        // PORTED_RVA: 0x5d2d918
        public void SetPipeConnected(int index, bool connected)
        {
            if (_pipes[index].Connected != connected)
            {
                _pipes[index].Connected = connected;
                ConnectedChanged?.Invoke(index);
                CallChanged();
            }
        }

        // PORTED_RVA: 0x5d2d9ec
        public void SetPipeBroken(int index, bool broken)
        {
            _pipes[index].Broken = broken;
            BrokenChanged?.Invoke(index);
            CallChanged();
        }

        // PORTED_RVA: 0x5d2da8c
        public void SetPipeGrade(int index, int grade)
        {
            _pipes[index].Grade = grade;
            GradeChanged?.Invoke(index);
            CallChanged();
        }

        // PORTED_RVA: 0x5d2db28
        public void SetPipeSelected(int index, bool selected)
        {
            _pipes[index].Selected = selected;
            SelectedChanged?.Invoke(index);
            CallChanged();
        }

        // PORTED_RVA: 0x5d227ec
        public PipeType GetPipeType(int index)
        {
            return _pipes[index].Type;
        }

        // PORTED_RVA: 0x5d22aa4
        public bool GetPipeBroken(int index)
        {
            return _pipes[index].Broken;
        }

        // PORTED_RVA: 0x5d22a08
        public bool GetPipeSelected(int index)
        {
            return _pipes[index].Selected;
        }

        // PORTED_RVA: 0x5d23f9c
        public int GetPipeGrade(int index)
        {
            return _pipes[index].Grade;
        }

        // PORTED_RVA: 0x5d2dbc8
        public bool GetPipeConnected(int index)
        {
            return _pipes[index].Connected;
        }

        // PORTED_RVA: 0x5d22fa8
        public void DisposePipesArray()
        {
            _pipes = null;
            Count = 0;
        }
    }
}
