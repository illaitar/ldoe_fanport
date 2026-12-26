// PORTED_CLASS: Models.Systems.SpellCast.SpellCastStartProcess.PointSpellCastStartProcess
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Utility.Loggers;
using Models.Maths;
using Models.Model.Spell;
using Models.Model.SpellTarget;
using Models.Model.TargetInput;
using Models.SpellCastChecker;
using Models.SpellCastController;

namespace Models.Systems.SpellCast.SpellCastStartProcess
{
    public class PointSpellCastStartProcess : SpellCastStartProcess
    {
        private readonly ISpellCastChecker _checker;

        // PORTED_RVA: 0x8a8b864
        public PointSpellCastStartProcess(ILoggers loggers)
        {
            _checker = new PointSpellCastChecker(loggers.Get("PointSpellCastChecker"));
        }

        // PORTED_RVA: 0x8a92614
        public override bool Check(IEntity caster, ISpellDescription spellDescription, ITargetInput targetInput, ISpellCastController spellCastController)
        {
            if (!_checker.CheckCommon(caster, spellDescription, spellCastController))
            {
                return false;
            }
            return _checker.CheckPoint(caster, spellDescription, targetInput.PointTarget);
        }

        // PORTED_RVA: 0x8a927f8
        protected override void SetSpellTarget(IEntity caster, ITargetInput targetInput)
        {
            GetSpellTarget(caster).SetPointTarget(targetInput.PointTarget);
        }

        // PORTED_RVA: 0x8a92a04
        protected override Vector2D GetRotatePoint(IEntity caster, ITargetInput targetInput)
        {
            return targetInput.PointTarget;
        }

        // PORTED_RVA: 0x8a92934
        private ISpellTarget GetSpellTarget(IEntity entity)
        {
            return entity.Get<ISpellTarget>("st");
        }
    }
}
