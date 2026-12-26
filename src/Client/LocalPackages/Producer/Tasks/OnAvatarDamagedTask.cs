// PORTED_CLASS: LocalPackages.Producer.Tasks.OnAvatarDamagedTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.Characters;
using Assets.Core.Models.Weapon;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;
using UnityEngine;

namespace LocalPackages.Producer.Tasks
{
    public sealed class OnAvatarDamagedTask : ProducerEventTask<OnAvatarDamagedTaskDescription>
    {
        private const string NodeTypeName = "OnAvatarDamaged";
        private readonly CharacterModelHitHandler _hit;
        private CharacterModel _character;
        private string _trackingKey;

        // PORTED_RVA: 0x47a2930
        public override bool NeedsTick => true;

        // PORTED_RVA: 0x47a2874
        public OnAvatarDamagedTask(OnAvatarDamagedTaskDescription description, IProducerContext context)
            : base(description, context)
        {
            _hit = OnHit;
        }

        // PORTED_RVA: 0x47a2938
        public override string GetRuntimeDisplayValue()
        {
            if (TaskState != ProducerTaskState.Running)
            {
                return null;
            }

            return _character == null ? "Ждёт: нет аватара" : "Ждёт удара";
        }

        // PORTED_RVA: 0x47a29b0
        protected override bool Subscribe()
        {
            _trackingKey = Description.TrackingKey.Read(Values);
            CharacterModel character = ProducerAvatars.Resolve(Context, _trackingKey, Description.Id, NodeTypeName);
            Attach(character);
            return true;
        }

        // PORTED_RVA: 0x47a2bcc
        protected override void Unsubscribe()
        {
            Attach(null);
        }

        // PORTED_RVA: 0x47a2bd4
        protected override void OnUpdate()
        {
            CharacterModel character = ProducerAvatars.Reacquire(_character, Context, _trackingKey, Description.Id, NodeTypeName);
            Attach(character);
        }

        // PORTED_RVA: 0x47a2aa4
        private void Attach(CharacterModel character)
        {
            if (_character == character)
            {
                return;
            }

            if (_character != null)
            {
                _character.OnHit -= _hit;
            }

            _character = character;
            if (_character != null)
            {
                _character.OnHit += _hit;
            }
        }

        // PORTED_RVA: 0x47a2cb4
        private void OnHit(
            CharacterModel character,
            int damage,
            Vector3 sourcePosition,
            WeaponDescription weaponDescription,
            int hitState,
            string avatarId)
        {
            if (damage <= 0)
            {
                return;
            }

            if (Description.From == AvatarDamageSource.PlayerSide &&
                !ProducerAvatarPerception.IsPlayerSide(character.LastHitCharacter))
            {
                return;
            }

            Fire();
        }
    }
}
