// PORTED_CLASS: Models.Systems.SpellCast.SpellCastStartProcess.UidSpellCastStartProcess
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Utility.Loggers;
using Models.EntitiesAgent;
using Models.Maths;
using Models.Model.SelectedEntitiesAgent;
using Models.Model.Spell;
using Models.Model.SpellTarget;
using Models.Model.TargetInput;
using Models.Model.Transform;
using Models.SpellCastChecker;
using Models.SpellCastController;

namespace Models.Systems.SpellCast.SpellCastStartProcess
{
    public class UidSpellCastStartProcess : SpellCastStartProcess
    {
        private readonly ISpellCastChecker _checker;

        // PORTED_RVA: 0x8a8b754
        public UidSpellCastStartProcess(ILoggers loggers)
        {
            _checker = new UidSpellCastChecker(loggers.Get("UidSpellCastChecker"));
        }

        // PORTED_RVA: 0x8a93a90
        public override bool Check(IEntity caster, ISpellDescription spellDescription, ITargetInput targetInput, ISpellCastController spellCastController)
        {
            if (!_checker.CheckCommon(caster, spellDescription, spellCastController))
            {
                return false;
            }
            return _checker.CheckUid(caster, spellDescription, targetInput.IndexTarget);
        }

        // PORTED_RVA: 0x8a93c60
        protected override void SetSpellTarget(IEntity caster, ITargetInput targetInput)
        {
            GetSpellTarget(caster).SetUidTarget(targetInput.IndexTarget);
        }

        // PORTED_RVA: 0x8a93e5c
        protected override Vector2D GetRotatePoint(IEntity caster, ITargetInput targetInput)
        {
            IEntity entityByIndex = GetEntityByIndex(caster, targetInput.IndexTarget);
            return GetTransform(entityByIndex).Position;
        }

        // PORTED_RVA: 0x8a93d8c
        private ISpellTarget GetSpellTarget(IEntity entity)
        {
            return entity.Get<ISpellTarget>("st");
        }

        // PORTED_RVA: 0x8a93f9c
        private IEntity GetEntityByIndex(IEntity entity, int index)
        {
            return GetEntitiesAgent(entity)[index];
        }

        // PORTED_RVA: 0x8a94120
        private IEntitiesAgent GetEntitiesAgent(IEntity entity)
        {
            return entity.Get<ISelectedEntitiesAgent>("entities_agent").Value;
        }

        // PORTED_RVA: 0x8a94050
        private ITransformModel GetTransform(IEntity entity)
        {
            return entity.Get<ITransformModel>("t");
        }
    }
}
