// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.PipesChain
using System;
using System.Collections.Generic;
using System.Linq;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models
{
    public class PipesChain
    {
        private readonly Dictionary<int, PipeModel> _pipes = new Dictionary<int, PipeModel>();
        private readonly Dictionary<PipeModel, int> _pipesToCell = new Dictionary<PipeModel, int>();

        // PORTED_RVA: 0x5d386dc
        public Guid Id { get; } = Guid.NewGuid();

        // PORTED_RVA: 0x5d386e8
        public string SupplyId { get; }

        // PORTED_RVA: 0x5d386f0
        // PORTED_RVA: 0x5d386f8
        public double Throughput { get; private set; }

        // PORTED_RVA: 0x5d31ff8
        public int Count => _pipes.Count;

        // PORTED_RVA: 0x5d31e1c
        public IEnumerable<PipeModel> Pipes => _pipes.Values;

        // PORTED_RVA: 0x5d352c0
        public IEnumerable<int> Cells => _pipes.Keys;

        // PORTED_RVA: 0x5d33464
        public PipesChain(string supplyId)
        {
            SupplyId = supplyId;
        }

        // PORTED_RVA: 0x5d38120
        public void Add(PipeModel pipe)
        {
            _pipes[pipe.Index] = pipe;
            _pipesToCell[pipe] = pipe.Index;
            UpdateThroughput();
        }

        // PORTED_RVA: 0x5d3331c
        public void Remove(PipeModel pipe)
        {
            _pipes.Remove(pipe.Index);
            _pipesToCell.Remove(pipe);
            UpdateThroughput();
        }

        // PORTED_RVA: 0x5d38700
        private void UpdateThroughput()
        {
            if (_pipes.Count == 0)
            {
                Throughput = 0;
                return;
            }
            Throughput = _pipes.First().Value.GetThroughput();
            foreach (PipeModel pipe in _pipes.Values)
            {
                double throughput = pipe.GetThroughput();
                if (throughput < Throughput)
                {
                    Throughput = throughput;
                }
            }
        }

        // PORTED_RVA: 0x5d36988
        public bool Contains(IEnumerable<int> cells)
        {
            return cells.Any(key => _pipes.ContainsKey(key));
        }

        // PORTED_RVA: 0x5d381b4
        public bool ContainsPipe(PipeModel pipe)
        {
            return _pipesToCell.ContainsKey(pipe);
        }
    }
}
