// PORTED_CLASS: Assets.Core.Game.Dialogs.Pets.Info.PetStatsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using Assets.Core.Any;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryStack;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Pets.Info
{
    public class PetStatsController : BaseCoreController
    {
        private PetStatsContainer _container;
        private CharacterModel _dogModel;
        private int _currentDamage;
        private float _currentAttackSpeed;
        private int _currentMoveSpeed;

        // PORTED_RVA: 0x4ef39b4
        public PetStatsController(PetStatsContainer container, CharacterModel dogModel)
        {
            _container = container;
            _dogModel = dogModel;
        }

        // PORTED_RVA: 0x4ef39f8
        protected override void OnActivate()
        {
            _container.StartCoroutine(InitStatsAfterLayouts());
            DrawStats(_dogModel, false);
            Attach();
        }

        // PORTED_RVA: 0x4ef3a44
        private IEnumerator InitStatsAfterLayouts()
        {
            yield return new WaitForEndOfFrame();
            _container.DamageStat.InitCache();
            _container.AttackSpeedStat.InitCache();
            _container.MoveSpeedStat.InitCache();
        }

        // PORTED_RVA: 0x4ef3b1c
        private void Attach()
        {
            _dogModel.Equip.InventoryChanged += OnEquipChanged;
        }

        // PORTED_RVA: 0x4ef3c38
        private void OnEquipChanged(IInventories inventories)
        {
            DrawStats(_dogModel, true);
        }

        // PORTED_RVA: 0x4ef3ab0
        private void DrawStats(CharacterModel dogModel, bool isAnimated)
        {
            UpdateDamage(StatsCalculatorHelper.CalculateWeaponDamageWithModifierInt(dogModel), isAnimated);
            UpdateAttackSpeed(StatsCalculatorHelper.GetAttackSpeedCalculated(dogModel), isAnimated);
            UpdateMoveSpeed(StatsCalculatorHelper.GetMoveSpeed(dogModel), isAnimated);
        }

        // PORTED_RVA: 0x4ef3c44
        private void UpdateDamage(int damage, bool isAnimated)
        {
            if (_currentDamage == damage)
            {
                return;
            }

            if (isAnimated)
            {
                _container.DamageStat.SetIntAnimationAmount(damage, _currentDamage < damage);
            }
            else
            {
                _container.DamageStat.SetIntAmount(damage);
            }

            _currentDamage = damage;
        }

        // PORTED_RVA: 0x4ef3cb8
        private void UpdateAttackSpeed(float attackSpeed, bool isAnimated)
        {
            if (Mathf.Approximately(_currentAttackSpeed, attackSpeed))
            {
                return;
            }

            if (isAnimated)
            {
                _container.AttackSpeedStat.SetFloatAnimationAmount(attackSpeed, _currentAttackSpeed < attackSpeed);
            }
            else
            {
                _container.AttackSpeedStat.SetFloatAmount(attackSpeed);
            }

            _currentAttackSpeed = attackSpeed;
        }

        // PORTED_RVA: 0x4ef3da0
        private void UpdateMoveSpeed(int moveSpeed, bool isAnimated)
        {
            if (_currentMoveSpeed == moveSpeed)
            {
                return;
            }

            if (isAnimated)
            {
                _container.MoveSpeedStat.SetIntAnimationAmount(moveSpeed, _currentMoveSpeed < moveSpeed);
            }
            else
            {
                _container.MoveSpeedStat.SetIntAmount(moveSpeed);
            }

            _currentMoveSpeed = moveSpeed;
        }

        // PORTED_RVA: 0x4ef3e14
        private void Detach()
        {
            _dogModel.Equip.InventoryChanged -= OnEquipChanged;
        }

        // PORTED_RVA: 0x4ef3f08
        protected override void OnDeactivate()
        {
            Detach();
            _container.StopCoroutine(InitStatsAfterLayouts());
        }
    }
}
