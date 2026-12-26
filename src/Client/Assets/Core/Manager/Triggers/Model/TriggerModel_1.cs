// PORTED_CLASS: Assets.Core.Manager.Triggers.Model.TriggerModel`1
namespace Assets.Core.Manager.Triggers.Model
{
    public abstract class TriggerModel<TDescription> : global::Assets.Core.Manager.Triggers.Model.ITrigger, global::Assets.Core.Models.Model.IModel, global::Assets.Core.Models.SerializableModels.ISerializableObject where TDescription : global::Assets.Core.Manager.Triggers.Description.TriggerDescription
    {
        protected readonly TDescription _description;

        // PORTED_RVA: 0x7c7c290
        // PORTED_RVA: 0x7c7c340
        public event global::System.Action<global::Assets.Core.Manager.Triggers.Model.ITrigger> Triggered;

        // PORTED_RVA: 0x7c7c288
        public bool IsSerializable => true;

        // PORTED_RVA: 0x7c7c3f0
        protected TriggerModel(TDescription description)
        {
            _description = description;
        }

        public abstract void Attach();

        public abstract void Detach();

        // PORTED_RVA: 0x7c7c420
        protected void CallTriggered()
        {
            Triggered?.Invoke(this);
        }

        // PORTED_RVA: 0x7c7c440
        public void Serialize(global::Assets.Core.Any.ISerializeWriter writer)
        {
        }
    }
}
