// PORTED_CLASS: Models.Systems.SpellCast.SpellCastStartProcess.SpellCastStartProcess
using System;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;
using Models.HidingBlockUtils;
using Models.Maths;
using Models.Model.AfkTs;
using Models.Model.CharacterDescription;
using Models.Model.Spell;
using Models.Model.TargetInput;
using Models.Model.Transform;
using Models.Model.Vector2Model;
using Models.SpellCastController;

namespace Models.Systems.SpellCast.SpellCastStartProcess
{
    public abstract class SpellCastStartProcess : ISpellCastStartProcess
    {
        private readonly IHidingBlockUtils _hidingBlockUtils = new HidingBlockUtils.HidingBlockUtils();

        public abstract bool Check(IEntity caster, ISpellDescription spellDescription, ITargetInput targetInput, ISpellCastController spellCastController);

        // PORTED_RVA: 0x8a92aa4
        public void StartSpellCast(IEntity caster, ISpellDescription spellDescription, ITargetInput targetInput, long clientStartTs)
        {
            SetSpellTarget(caster, targetInput);
            SetSpell(caster, spellDescription, caster.Context.Timers.Now, clientStartTs);
            UpdateMovement(caster, spellDescription);
            Vector2D rotatePoint = GetRotatePoint(caster, targetInput);
            RotateToPoint(caster, rotatePoint);
            ClearBubble(caster);
            UpdateAfk(caster);
            UpdateHidingBlock(caster, spellDescription);
        }

        protected abstract void SetSpellTarget(IEntity caster, ITargetInput targetInput);

        protected abstract Vector2D GetRotatePoint(IEntity caster, ITargetInput targetInput);

        // PORTED_RVA: 0x8a92cd8
        private void SetSpell(IEntity caster, ISpellDescription spellDescription, long startTs, long clientStartTs)
        {
            spellDescription.SetSelected(caster, startTs, clientStartTs);
        }

        // PORTED_RVA: 0x8a92f14
        private void RotateToPoint(IEntity entity, Vector2D point)
        {
            ITransformModel transform = GetTransform(entity);
            Vector2D direction = point - transform.Position;
            SetDirection(transform, direction);
        }

        // PORTED_RVA: 0x8a935ec
        private void SetDirection(ITransformModel transform, Vector2D direction)
        {
            if (direction.SqrMagnitude > 1e-05f)
            {
                float angle = Vector2D.DirectionAngle(direction);
                if (Math.Abs(angle - transform.Rotation) > 1e-05f)
                {
                    transform.SetDirection(direction);
                }
            }
        }

        // PORTED_RVA: 0x8a92d98
        private void UpdateMovement(IEntity entity, ISpellDescription spellDescription)
        {
            if (spellDescription.StopMovementOnStart)
            {
                GetVelocity(entity).SetValue(Vector2D.Zero);
            }
        }

        // PORTED_RVA: 0x8a93024
        private void ClearBubble(IEntity entity)
        {
            ICharacterDescription characterDescription = GetCharacterDescription(entity);
            if (characterDescription.IsInBubble(entity))
            {
                characterDescription.ClearBubble(entity);
            }
        }

        // PORTED_RVA: 0x8a93144
        private void UpdateAfk(IEntity caster)
        {
            GetAfkTs(caster).MarkTsChanged(caster.Context.Timers.Now);
        }

        // PORTED_RVA: 0x8a93358
        private void UpdateHidingBlock(IEntity caster, ISpellDescription spellDescription)
        {
            if (spellDescription.IsBlockHiding)
            {
                ICharacterDescription characterDescription = GetCharacterDescription(caster);
                _hidingBlockUtils.UpdateHidingBlock(caster, characterDescription.SpellCastStartHidingBlockDuration);
            }
        }

        // PORTED_RVA: 0x8a93878
        private ICharacterDescription GetCharacterDescription(IEntity entity)
        {
            return entity.Get<ISelectedModel<ICharacterDescription>>("d").Value;
        }

        // PORTED_RVA: 0x8a9351c
        private ITransformModel GetTransform(IEntity entity)
        {
            return entity.Get<ITransformModel>("t");
        }

        // PORTED_RVA: 0x8a937a8
        private IVector2Model GetVelocity(IEntity entity)
        {
            return entity.Get<IVector2Model>("v");
        }

        // PORTED_RVA: 0x8a939c0
        private IAfkTs GetAfkTs(IEntity entity)
        {
            return entity.Get<IAfkTs>("afk_ts");
        }

        // PORTED_RVA: 0x8a90d34
        protected SpellCastStartProcess()
        {
        }
    }
}
