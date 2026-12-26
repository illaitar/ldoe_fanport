// PORTED_CLASS: Assets.Core.Manager.LocalCommands.LocalCommand
using System.Collections.Generic;
using Assets.Core.Any;
using Extensions;
using Assets.Core.Models.Entity;
using Assets.Core.Models.SerializableModels;

namespace Assets.Core.Manager.LocalCommands
{
    public abstract class LocalCommand : ILocalCommand, ISerializableObject
    {
        protected readonly double CreationTs;
        protected readonly IEntity Entity;
        protected readonly GameManager Manager;

        // PORTED_RVA: 0x585cfb0
        public bool IsSerializable => true;

        // PORTED_RVA: 0x585cfb8
        public virtual string Type => "local_command";

        // PORTED_RVA: 0x585cff8
        public virtual bool ExecuteOnSceneRestart => false;

        // PORTED_RVA: 0x585a704
        protected LocalCommand(GameManager manager, IDictionary<string, object> initNode)
        {
            CreationTs = initNode.GetDouble("creation_ts", 0.0);
            Manager = manager;
            Entity = manager.Player;
        }

        // PORTED_RVA: 0x585a7d4
        protected LocalCommand(IEntity entity)
        {
            Entity = entity;
            CreationTs = entity.Context.TsNow.Now;
        }

        public abstract void Execute();

        // PORTED_RVA: 0x585d000
        protected virtual void OnExecute()
        {
        }

        protected abstract void OnSerialize(ISerializeWriter writer);

        // PORTED_RVA: 0x585d004
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("type", Type);
            writer.NextValue();
            writer.WriteKeyValue("creation_ts", CreationTs);
            OnSerialize(writer);
            writer.WriteDictionaryEnd();
        }
    }
}
