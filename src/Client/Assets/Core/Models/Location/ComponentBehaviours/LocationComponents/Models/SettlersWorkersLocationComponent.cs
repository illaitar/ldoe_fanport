// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.SettlersWorkersLocationComponent
using System;
using System.Collections.Generic;
using System.Globalization;
using Assets.Core.Any;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Descriptions;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.Context;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models
{
    public class SettlersWorkersLocationComponent : LocationComponentBase<SimpleLocationComponentDescription>
    {
        private readonly IDictionary<string, Worker> _workers = new Dictionary<string, Worker>();
        private int _index;

        // PORTED_RVA: 0x5d3a0c4
        // PORTED_RVA: 0x5d3a174
        public event Action<Worker> WorkerAdded;

        // PORTED_RVA: 0x5d3a224
        // PORTED_RVA: 0x5d3a2d4
        public event Action<Worker> WorkerRemoved;

        // PORTED_RVA: 0x5d3a384
        public IEnumerable<Worker> WorkersCollection => _workers.Values;

        // PORTED_RVA: 0x5d3a428
        public SettlersWorkersLocationComponent(SimpleLocationComponentDescription description, LocationModel location, IDictionary<string, object> initNode)
            : base(description, location, initNode)
        {
            _index = initNode.GetInt("index", 0);
            IDictionary<string, object> workersNode = initNode.TryGetNode("workers");
            foreach (string key in workersNode.Keys)
            {
                _workers[key] = new Worker(key, workersNode.GetNode(key));
            }
        }

        // PORTED_RVA: 0x5d3aa48
        public string AddWorker(string settlerUid, string building, string job)
        {
            _index++;
            string uid = _index.ToString(NumberFormatInfo.InvariantInfo);
            Worker worker = new Worker(uid, settlerUid, building, job);
            _workers.Add(uid, worker);
            WorkerAdded?.Invoke(worker);
            return uid;
        }

        // PORTED_RVA: 0x5d3ac80
        public Worker RemoveWorker(string workerUid)
        {
            Worker worker = _workers[workerUid];
            _workers.Remove(workerUid);
            WorkerRemoved?.Invoke(worker);
            return worker;
        }

        // PORTED_RVA: 0x5d3adc0
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("index", _index);
            writer.NextValue();
            writer.WriteKey("items");
            writer.WriteDictionaryStart();
            bool needNext = false;
            foreach (KeyValuePair<string, Worker> kvp in _workers)
            {
                if (needNext)
                {
                    writer.NextValue();
                }
                writer.WriteKeyValue(kvp.Key, kvp.Value);
                needNext = true;
            }
            writer.WriteDictionaryEnd();
            writer.WriteDictionaryEnd();
        }
    }
}
