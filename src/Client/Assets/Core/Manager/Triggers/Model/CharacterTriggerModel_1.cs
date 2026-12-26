// PORTED_CLASS: Assets.Core.Manager.Triggers.Model.CharacterTriggerModel`1
namespace Assets.Core.Manager.Triggers.Model
{
    public abstract class CharacterTriggerModel<TDescritpion> : global::Assets.Core.Manager.Triggers.Model.TriggerModel<TDescritpion> where TDescritpion : global::Assets.Core.Manager.Triggers.Description.TriggerDescription
    {
        protected readonly global::Assets.Core.Models.Characters.CharacterModel _character;

        // PORTED_RVA: 0x814034c
        public CharacterTriggerModel(TDescritpion description, global::Assets.Core.Models.Characters.CharacterModel character)
            : base(description)
        {
            _character = character;
        }
    }
}
