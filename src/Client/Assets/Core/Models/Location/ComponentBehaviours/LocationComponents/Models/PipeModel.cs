// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.PipeModel
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Grade;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models
{
    public sealed class PipeModel : GradableBuilding
    {
        private readonly HashSet<PipeModel> _neighbours = new HashSet<PipeModel>();

        // PORTED_RVA: 0x5d32334
        // PORTED_RVA: 0x5d37dc0
        public event PipeStatusChanged StatusChanged;

        // PORTED_RVA: 0x5d37e5c
        // PORTED_RVA: 0x5d37e64
        public PipeStatus Status { get; private set; }

        // PORTED_RVA: 0x5d37e6c
        public int Index { get; }

        // PORTED_RVA: 0x5d37e74
        public override int X => Index;

        // PORTED_RVA: 0x5d37e7c
        public override int Y => 0;

        // PORTED_RVA: 0x5d37e84
        public PipeModel(int index, EntityContext context, IGradableBuildingDescription description, IDictionary<string, object> initNode)
            : base(index.ToString(), context, description, initNode)
        {
            Index = index;
            Status = (PipeStatus)initNode.GetInt("status", 0);
        }

        // PORTED_RVA: 0x5d332e8
        public void SetStatus(PipeStatus newPipeStatus)
        {
            PipeStatus oldStatus = Status;
            if (oldStatus != newPipeStatus)
            {
                Status = newPipeStatus;
                StatusChanged?.Invoke(Index, oldStatus, newPipeStatus);
            }
        }

        // PORTED_RVA: 0x5d37f80
        private CommunicationGradeDescription GetCommunicationGradeDescription()
        {
            return (CommunicationGradeDescription)CurrentGradeDescription;
        }

        // PORTED_RVA: 0x5d37fe4
        public double GetThroughput()
        {
            return GetCommunicationGradeDescription().Throughput.Generate(Context.Player, Context.Arguments);
        }

        // PORTED_RVA: 0x5d3304c
        public void AddNeighbour(PipeModel pipe)
        {
            if (pipe != this)
            {
                _neighbours.Add(pipe);
            }
        }

        // PORTED_RVA: 0x5d32ff4
        public void RemoveNeighbour(PipeModel pipe)
        {
            _neighbours.Remove(pipe);
        }

        // PORTED_RVA: 0x5d380c8
        public bool HasNeighbour(PipeModel pipe)
        {
            return _neighbours.Contains(pipe);
        }

        // PORTED_RVA: 0x5d31e6c
        public void FillPipesChain(PipesChain existedPipeChain)
        {
            existedPipeChain.Add(this);
            if (_neighbours.Count > 0)
            {
                foreach (PipeModel neighbour in _neighbours)
                {
                    if (!existedPipeChain.ContainsPipe(neighbour))
                    {
                        existedPipeChain.Add(neighbour);
                        neighbour.FillPipesChain(existedPipeChain);
                    }
                }
            }
        }

        // PORTED_RVA: 0x5d3820c
        public IEnumerable<PipeModel> GetNeighbours()
        {
            return _neighbours;
        }

        // PORTED_RVA: 0x5d38214
        protected override bool OnSerialize(ISerializeWriter writer)
        {
            writer.WriteKeyValue("status", (int)Status);
            return true;
        }
    }
}
