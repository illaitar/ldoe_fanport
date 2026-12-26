// PORTED_CLASS: Assets.Core.Models.Builder.Rooms.VoidRoomsModel
using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;

namespace Assets.Core.Models.Builder.Rooms
{
    public class VoidRoomsModel : IRoomsModel, IEnumerable<IRoom>, IEnumerable, IModel, ISerializableObject
    {
        private readonly Awaiter<Unit> _completeAwaiter = new Awaiter<Unit>();

        // PORTED_RVA: 0x5ec2630
        // PORTED_RVA: 0x5ec26cc
        public event Action Changed;

        // PORTED_RVA: 0x5ec25d8
        public static VoidRoomsModel Instance { get; } = new VoidRoomsModel();

        // PORTED_RVA: 0x5ec2768
        public bool IsSerializable => false;

        // PORTED_RVA: 0x5ec2770
        private VoidRoomsModel()
        {
            _completeAwaiter.Complete(Unit.unit);
        }

        // PORTED_RVA: 0x5ec2834
        public IEnumerator<IRoom> GetEnumerator()
        {
            yield break;
        }

        // PORTED_RVA: 0x5ec28b4
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x5ec28b8
        public void Serialize(ISerializeWriter writer)
        {
            throw new NotImplementedException();
        }

        // PORTED_RVA: 0x5ec28f0
        public void Attach()
        {
        }

        // PORTED_RVA: 0x5ec28f4
        public void Detach()
        {
        }

        // PORTED_RVA: 0x5ec28f8
        public IAwaiter<Unit> BuildRooms()
        {
            return _completeAwaiter;
        }

        // PORTED_RVA: 0x5ec2900
        public void DrawDebugRooms()
        {
        }

        // PORTED_RVA: 0x5ec2904
        public IRoom GetRoom(int x, int y)
        {
            return null;
        }
    }
}
