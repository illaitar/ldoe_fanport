// PORTED_CLASS: Models.Model.SpellTarget.UidSpellTargetDescription
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Utility.Logger;
using Models.BattleAgent;
using Models.EntitiesAgent;
using Models.HidingUtils;
using Models.InventoryInfoAgent;
using Models.Maths;
using Models.Model.CharacterDescription;
using Models.Model.DescriptionModel;
using Models.Model.GatheringResource;
using Models.Model.HidingZoneInfo;
using Models.Model.InventoryInfoAgents;
using Models.Model.Long;
using Models.Model.SelectedBattleAgent;
using Models.Model.SelectedEntitiesAgent;
using Models.Model.Spell;
using Models.Model.Transform;

namespace Models.Model.SpellTarget
{
    public class UidSpellTargetDescription : SpellTargetDescription
    {
        private readonly IHidingUtils _hidingUtils = new HidingUtils.HidingUtils();

        // PORTED_RVA: 0x8b4d978
        public UidSpellTargetDescription(string id, string type)
            : base(id, type)
        {
        }

        // PORTED_RVA: 0x8b4d9fc
        public override bool CheckStartCastUid(IEntity entity, int index, ISpellDescription spell)
        {
            if (!CommonCheck(entity, index, spell))
            {
                return false;
            }
            IEntity targetEntity = entity.Get<ISelectedEntitiesAgent>("entities_agent").Value[index];
            if (!CheckTargetDistance(entity, targetEntity, spell))
            {
                GetLogger(entity).Debug("!CheckTargetDistance()");
                return false;
            }
            if (!CheckInvisibility(entity, targetEntity))
            {
                GetLogger(entity).Debug("!CheckInvisibility()");
                return false;
            }
            if (CheckLockForTime(targetEntity))
            {
                GetLogger(entity).Debug("CheckLockForTime()");
                return false;
            }
            return true;
        }

        // PORTED_RVA: 0x8b4e464
        private bool CheckInvisibility(IEntity entity, IEntity targetEntity)
        {
            if (!GetBattleAgent(entity).BattleDescription.IsPvp)
            {
                return true;
            }
            ICharacterDescription casterDescription = GetCharacterDescription(entity);
            ICharacterDescription targetDescription = GetCharacterDescription(targetEntity);
            if (!casterDescription.IsPlayer || !targetDescription.IsPlayer)
            {
                return true;
            }
            long now = entity.Context.Timers.Now;
            IHidingZoneInfo sourceHidingZoneInfo = GetHidingZoneInfo(entity);
            IHidingZoneInfo targetHidingZoneInfo = GetHidingZoneInfo(targetEntity);
            return _hidingUtils.IsVisible(
                now,
                sourceHidingZoneInfo.IsInside,
                sourceHidingZoneInfo.GroupIndex,
                targetHidingZoneInfo.IsInside,
                targetHidingZoneInfo.GroupIndex,
                targetHidingZoneInfo.BlockOverTs);
        }

        // PORTED_RVA: 0x8b4eaa8
        private bool CheckLockForTime(IEntity targetEntity)
        {
            if (!GetCharacterDescription(targetEntity).IsLockedForTime)
            {
                return false;
            }
            return targetEntity.Context.Timers.Now < GetUnlockTs(targetEntity).Value;
        }

        // PORTED_RVA: 0x8b4f17c
        public override bool CheckCastUid(IEntity entity, int index, ISpellDescription spell)
        {
            return CommonCheck(entity, index, spell);
        }

        // PORTED_RVA: 0x8b4f180
        public override bool CheckStartCastInventorySlotUid(IEntity entity, int index, string inventoryId, string slotId, ISpellDescription spell)
        {
            return false;
        }

        // PORTED_RVA: 0x8b4f188
        public override bool CheckStartCastPoint(IEntity entity, Vector2D point, ISpellDescription spell)
        {
            return false;
        }

        // PORTED_RVA: 0x8b4f190
        public override bool CheckStartCastInventorySlotPoint(IEntity entity, Vector2D point, string inventoryId, string slotId, ISpellDescription spell)
        {
            return false;
        }

        // PORTED_RVA: 0x8b4dda4
        private bool CommonCheck(IEntity entity, int index, ISpellDescription spell)
        {
            IEntitiesAgent agent = entity.Get<ISelectedEntitiesAgent>("entities_agent").Value;
            if (!CheckTargetExist(index, agent))
            {
                GetLogger(entity).Debug("!CheckTargetExist()");
                return false;
            }
            IEntity targetEntity = agent[index];
            if (!spell.CheckTarget(entity, targetEntity))
            {
                GetLogger(entity).Debug("!spell.CheckTarget()");
                return false;
            }
            if (!spell.CheckGatheringResource)
            {
                return true;
            }
            return CheckGatheringResource(entity, targetEntity);
        }

        // PORTED_RVA: 0x8b4f240
        private bool CheckGatheringResource(IEntity entity, IEntity targetEntity)
        {
            IGatheringResourceDescription gatheringResource = GetCharacterDescription(targetEntity).GatheringResource;
            if (gatheringResource == null)
            {
                return false;
            }
            return GetInventoryInfoAgent(entity).CheckAdd(gatheringResource.RewardItem, 1);
        }

        // PORTED_RVA: 0x8b4f198
        private bool CheckTargetExist(int index, IEntitiesAgent agent)
        {
            return agent.Contains(index);
        }

        // PORTED_RVA: 0x8b4e198
        private bool CheckTargetDistance(IEntity entity, IEntity targetEntity, ISpellDescription spell)
        {
            Vector2D position = GetPosition(entity);
            Vector2D targetPosition = GetPosition(targetEntity);
            return Vector2D.SqrDistance(position, targetPosition) <= spell.SqrRange;
        }

        // PORTED_RVA: 0x8b4f560
        private Vector2D GetPosition(IEntity entity)
        {
            return entity.Get<ITransformModel>("t").Position;
        }

        // PORTED_RVA: 0x8b4ee94
        private ICharacterDescription GetCharacterDescription(IEntity entity)
        {
            return entity.Get<IDescriptionModel<ICharacterDescription>>("d").Description;
        }

        // PORTED_RVA: 0x8b4f400
        private IInventoryInfoAgent GetInventoryInfoAgent(IEntity entity)
        {
            return entity.Get<IInventoryInfoAgents>("inventory_info_agents")["inventory_info_agent"];
        }

        // PORTED_RVA: 0x8b4e2bc
        private ILogger GetLogger(IEntity entity)
        {
            return entity.Context.Loggers.Get("UidSpellTargetDescription");
        }

        // PORTED_RVA: 0x8b4efdc
        private IHidingZoneInfo GetHidingZoneInfo(IEntity entity)
        {
            return entity.Get<IHidingZoneInfo>("hiding_zone_info");
        }

        // PORTED_RVA: 0x8b4f0ac
        private ILong GetUnlockTs(IEntity entity)
        {
            return entity.Get<ILong>("unlock_ts");
        }

        // PORTED_RVA: 0x8b4ed50
        private IBattleAgent GetBattleAgent(IEntity entity)
        {
            return entity.Get<ISelectedBattleAgent>("battle_agent").Value;
        }
    }
}
