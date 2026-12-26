// PORTED_CLASS: Models.Systems.SpellCast.SpellCastStartProcess.AirSpellCastStartProcess
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Utility.Loggers;
using Models.Maths;
using Models.Model.Spell;
using Models.Model.SpellTarget;
using Models.Model.TargetInput;
using Models.Model.Transform;
using Models.SpellCastChecker;
using Models.SpellCastController;

namespace Models.Systems.SpellCast.SpellCastStartProcess
{
    public class AirSpellCastStartProcess : SpellCastStartProcess
    {
        private readonly ISpellCastChecker _checker;

        // PORTED_RVA: 0x8a8b644
        public AirSpellCastStartProcess(ILoggers loggers)
        {
            _checker = new AirSpellCastChecker(loggers.Get("AirSpellCastChecker"));
        }

        // PORTED_RVA: 0x8a90da0
        public override bool Check(IEntity caster, ISpellDescription spellDescription, ITargetInput targetInput, ISpellCastController spellCastController)
        {
            if (!_checker.CheckCommon(caster, spellDescription, spellCastController))
            {
                return false;
            }
            return _checker.CheckAir(caster, spellDescription);
        }

        // PORTED_RVA: 0x8a90ef0
        protected override void SetSpellTarget(IEntity caster, ITargetInput targetInput)
        {
            GetSpellTarget(caster).SetAirTarget();
        }

        // PORTED_RVA: 0x8a9106c
        protected override Vector2D GetRotatePoint(IEntity caster, ITargetInput targetInput)
        {
            return GetTransform(caster).Position;
        }

        // PORTED_RVA: 0x8a90f9c
        private ISpellTarget GetSpellTarget(IEntity entity)
        {
            return entity.Get<ISpellTarget>("st");
        }

        // PORTED_RVA: 0x8a91118
        private ITransformModel GetTransform(IEntity entity)
        {
            return entity.Get<ITransformModel>("t");
        }
    }
}
