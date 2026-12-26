// PORTED_CLASS: Assets.Core.Game.Battle.Location.Bunker.Traps.PeriodTrapDamageController
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Game.Battle.Target;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Traps;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Bunker.Traps
{
    public class PeriodTrapDamageController : TypedTrapControllerBase<PeriodTrapDescription>
    {
        public PeriodTrapDamageContainer Container;
        private Coroutine _coroutine;
        private Coroutine _soundCoroutine;
        private bool _working;
        private readonly HashSet<CharacterModel> _characters = new HashSet<CharacterModel>();
        private IDictionary<IInventories, bool> _equipFlg;
        private IDictionary<IInventories, IDictionary<string, IInventoryStack>> _characterEquips;
        private Arguments _arguments;

        // PORTED_RVA: 0x4b88504
        public override void Init(GameManager manager, BattleController battleController, LocationModel location, TrapDescription trapDescription, string requirementId)
        {
            base.Init(manager, battleController, location, trapDescription, requirementId);
            _characterEquips = new Dictionary<IInventories, IDictionary<string, IInventoryStack>>();
            _equipFlg = new Dictionary<IInventories, bool>();
            _coroutine = StartCoroutine(TrapProcess());
            _arguments = new Arguments();
            _arguments.Set<IEntity>("player", Manager.Player);
        }

        // PORTED_RVA: 0x4b8873c
        private IEnumerator SoundProcess()
        {
            string soundEffect = Container.SoundEffect;
            Transform soundSource = Container.SoundSource;
            if (string.IsNullOrEmpty(soundEffect) || soundSource == null)
            {
                yield break;
            }
            float num = (float)Manager.References.AudioViews[soundEffect].Length;
            while (true)
            {
                if (_working)
                {
                    Manager.SoundManager.PlaySound(soundEffect, soundSource, true, 0f);
                    double num2 = 0.0;
                    while (num2 <= (double)num)
                    {
                        num2 += (double)Time.deltaTime;
                        yield return new WaitForEndOfFrame();
                    }
                }
                else
                {
                    yield return null;
                }
            }
        }

        // PORTED_RVA: 0x4b886d0
        private IEnumerator TrapProcess()
        {
            while (true)
            {
                float num = 0f;
                while (num < (float)Description.Time)
                {
                    CheckState();
                    yield return new WaitForSeconds((float)Description.Delay);
                    if (_working && _characters.Count > 0)
                    {
                        foreach (CharacterModel character in _characters)
                        {
                            IInventories equip = character.Equip;
                            bool equipFlg = _equipFlg[equip];
                            equipFlg = EquipReceiveDamage(character, Description.EquipReceiveDamage, Description.Equip, _characterEquips[equip], equipFlg);
                            _equipFlg[equip] = equipFlg;
                            if (!equipFlg)
                            {
                                CharacterReceiveDamage(character, (int)Description.Damage.Generate(Location, _arguments), Description.Id);
                            }
                            Description.TargetPeriodReward.Award(character, _arguments);
                        }
                    }
                    num += (float)Description.Delay;
                }
                StopProcess();
                yield return new WaitForSeconds((float)Description.Cooldown);
            }
        }

        // PORTED_RVA: 0x4b887f8
        private void CheckState()
        {
            if (Requirement != null && Requirement.Check(Location))
            {
                if (_working)
                {
                    StopProcess();
                }
            }
            else if (!_working)
            {
                StartProcess();
            }
        }

        // PORTED_RVA: 0x4b888d8
        private void StopProcess()
        {
            foreach (ParticleSystem workEmitter in Container.WorkEmitters)
            {
                workEmitter.Stop();
            }
            _working = false;
            DisposeSoundProcess();
        }

        // PORTED_RVA: 0x4b88a24
        private void StartProcess()
        {
            foreach (ParticleSystem workEmitter in Container.WorkEmitters)
            {
                workEmitter.Play();
            }
            _working = true;
            StartSoundProcess();
        }

        // PORTED_RVA: 0x4b88ba0
        private void StartSoundProcess()
        {
            DisposeSoundProcess();
            _soundCoroutine = StartCoroutine(SoundProcess());
        }

        // PORTED_RVA: 0x4b88b74
        private void DisposeSoundProcess()
        {
            if (_soundCoroutine != null)
            {
                StopCoroutine(_soundCoroutine);
            }
            _soundCoroutine = null;
        }

        // PORTED_RVA: 0x4b88bd8
        private void EquipOnInventoryChanged(IInventories inventories)
        {
            IDictionary<string, IInventoryStack> foundEquips = _characterEquips[inventories];
            _equipFlg[inventories] = CheckEquipToProtect(inventories, Description.Equip, out foundEquips);
            _characterEquips[inventories] = foundEquips;
        }

        // PORTED_RVA: 0x4b88da8
        private void OnTriggerEnter(Collider other)
        {
            DoorTriggerController component = other.GetComponent<DoorTriggerController>();
            if (CheckOnTrigger(component))
            {
                _characters.Add(component.CharacterModel);
                IInventories equip = component.CharacterModel.Equip;
                _equipFlg[equip] = CheckEquipToProtect(equip, Description.Equip, out IDictionary<string, IInventoryStack> foundEquips);
                _characterEquips.Add(equip, foundEquips);
                equip.InventoryChanged += EquipOnInventoryChanged;
            }
        }

        // PORTED_RVA: 0x4b8904c
        private void OnTriggerExit(Collider other)
        {
            DoorTriggerController component = other.GetComponent<DoorTriggerController>();
            if (CheckOnTrigger(component) && _characters.Contains(component.CharacterModel))
            {
                _characters.Remove(component.CharacterModel);
                IInventories equip = component.CharacterModel.Equip;
                _equipFlg.Remove(equip);
                _characterEquips.Remove(equip);
                equip.InventoryChanged -= EquipOnInventoryChanged;
            }
        }

        // PORTED_RVA: 0x4b892f0
        public override void Dispose()
        {
            foreach (CharacterModel character in _characters)
            {
                IInventories equip = character.Equip;
                _equipFlg.Remove(equip);
                _characterEquips.Remove(equip);
                equip.InventoryChanged -= EquipOnInventoryChanged;
            }
            _characters.Clear();
            if (_coroutine != null)
            {
                StopCoroutine(_coroutine);
            }
            _coroutine = null;
            StopProcess();
            StopAllCoroutines();
        }

        // PORTED_RVA: 0x4b89680
        public PeriodTrapDamageController()
        {
        }
    }
}
