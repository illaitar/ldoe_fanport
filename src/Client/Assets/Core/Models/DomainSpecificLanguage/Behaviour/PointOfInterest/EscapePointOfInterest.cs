// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.EscapePointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Location;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class EscapePointOfInterest : PointOfInterest
    {
        private readonly List<string> _enemies;
        private readonly float _safeDistance;

        // PORTED_RVA: 0x46ab768
        public EscapePointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _enemies = descrNode.GetStringList("enemies");
            _safeDistance = descrNode.GetFloat("safe_distance", 0f);
        }

        // PORTED_RVA: 0x46ab830
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            CharacterModel playerCharacter = player.Character;
            List<CharacterModel> enemies = new List<CharacterModel>();
            if (_enemies.Contains(playerCharacter.AvatarDescription.Id))
            {
                enemies.Add(playerCharacter);
            }

            foreach (CharacterModel character in location.Characters)
            {
                if (character != owner && !character.IsDead && _enemies.Contains(character.AvatarDescription.Id))
                {
                    enemies.Add(character);
                }
            }

            Vector3 ownerPos = new Vector3(owner.Position.x, 0f, owner.Position.z);
            Vector3 direction;
            if (enemies.Count == 0)
            {
                direction = Quaternion.Euler(0f, Random.Range(0, 360), 0f) * Vector3.forward;
            }
            else
            {
                CharacterModel enemy = enemies[Random.Range(0, enemies.Count)];
                direction = (ownerPos - enemy.Position).normalized;
            }

            if (_safeDistance <= 0f)
            {
                LocationDescription descr = location.Description;
                Bounds bounds = new Bounds(Vector3.zero, new Vector3(descr.ChunkScale * descr.ChunksCountX, 0f, descr.ChunkScale * descr.ChunksCountZ));
                Ray ray = new Ray(ownerPos, direction.normalized);
                bounds.IntersectRay(ray, out float distance);
                Debug.DrawRay(ownerPos, -direction * distance, Color.green, 1000f);
                return ownerPos - direction * distance;
            }

            return ownerPos + direction * _safeDistance;
        }
    }
}
