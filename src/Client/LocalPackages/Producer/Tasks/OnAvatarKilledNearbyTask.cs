// PORTED_CLASS: LocalPackages.Producer.Tasks.OnAvatarKilledNearbyTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;
using UnityEngine;

namespace LocalPackages.Producer.Tasks
{
    public sealed class OnAvatarKilledNearbyTask : ProducerEventTask<OnAvatarKilledNearbyTaskDescription>
    {
        private const string NodeTypeName = "OnAvatarKilledNearby";
        private readonly HashSet<CharacterModel> _watched = new HashSet<CharacterModel>();
        private readonly CharacterModelHandler _died;
        private readonly IndexedCollection<CharacterModel, CharactersContext>.IndexedCollectionHandler _added;
        private readonly IndexedCollection<CharacterModel, CharactersContext>.IndexedCollectionHandler _removed;
        private LocationModel _location;
        private CharacterModel _avatar;
        private string _trackingKey;
        private float _radius;

        // PORTED_RVA: 0x47a2e18
        public OnAvatarKilledNearbyTask(OnAvatarKilledNearbyTaskDescription description, IProducerContext context) : base(description, context)
        {
            _died = OnDied;
            _added = (collection, character) => Watch(character);
            _removed = (collection, character) => Unwatch(character);
        }

        // PORTED_RVA: 0x47a2fc4
        public override string GetRuntimeDisplayValue()
        {
            if (TaskState != ProducerTaskState.Running)
            {
                return null;
            }

            return string.Format("Следит за {0}", _watched.Count);
        }

        // PORTED_RVA: 0x47a3060
        protected override bool Subscribe()
        {
            _location = Context?.Location;
            if (_location == null)
            {
                return false;
            }

            _trackingKey = Description.TrackingKey.Read(Values);
            _radius = Description.Radius.Read(Values);

            foreach (CharacterModel character in _location.Characters)
            {
                Watch(character);
            }

            _location.Characters.Added += _added;
            _location.Characters.Removed += _removed;
            return true;
        }

        // PORTED_RVA: 0x47a3534
        protected override void Unsubscribe()
        {
            foreach (CharacterModel character in _watched)
            {
                character.Died -= _died;
            }

            _watched.Clear();
            _avatar = null;
            if (_location == null)
            {
                return;
            }

            _location.Characters.Added -= _added;
            _location.Characters.Removed -= _removed;
            _location = null;
        }

        // PORTED_RVA: 0x47a3488
        private void Watch(CharacterModel character)
        {
            if (character != null && !character.IsDead && !character.IsDisposed && HasTag(character) && _watched.Add(character))
            {
                character.Died += _died;
            }
        }

        // PORTED_RVA: 0x47a38b8
        private void Unwatch(CharacterModel character)
        {
            if (_watched.Remove(character))
            {
                character.Died -= _died;
            }
        }

        // PORTED_RVA: 0x47a3720
        private bool HasTag(CharacterModel character)
        {
            HashSet<string> tags = character.AvatarDescription?.Tags;
            if (tags == null)
            {
                return false;
            }

            foreach (string tag in Description.Tags)
            {
                if (tags.Contains(tag))
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x47a3934
        private void OnDied(CharacterModel character)
        {
            Unwatch(character);
            _avatar = ProducerAvatars.Reacquire(_avatar, Context, _trackingKey, Description.Id, NodeTypeName);
            if (_avatar == null || _avatar == character)
            {
                return;
            }

            Vector3 diff = character.Position - _avatar.Position;
            if (diff.sqrMagnitude > _radius * _radius)
            {
                return;
            }

            Fire();
        }
    }
}
