// PORTED_CLASS: Assets.Core.Models.LocationSpawnPosition.TargetMirrorEdgePosition
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Location;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.LocationSpawnPosition
{
    public class TargetMirrorEdgePosition : EdgeLocationSpawnPosition
    {
        private readonly string _avatarId;
        private readonly float _radius;

        // PORTED_RVA: 0x5cdb98c
        public TargetMirrorEdgePosition(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _radius = descrNode.GetFloat("radius", 0f);
            _avatarId = descrNode.GetString("avatar_id", "");
        }

        // PORTED_RVA: 0x5cdba4c
        public override Vector3 Generate(IEntity player, IEntity location)
        {
            foreach (CharacterModel character in location.Get<Characters.Characters>("characters"))
            {
                if (character.AvatarDescription.Id == _avatarId)
                {
                    return GetMirrorPosition(character, (LocationModel)location);
                }
            }
            return base.Generate(player, location);
        }

        // PORTED_RVA: 0x5cdbe24
        private Vector3 GetMirrorPosition(CharacterModel character, LocationModel location)
        {
            Vector3 charPos = character.Position;
            LocationDescription desc = location.Description;
            float midX = (desc.MinBorderX + desc.MinBorderX + desc.XRange) * 0.5f;
            float midZ = (desc.MinBorderZ + desc.MinBorderZ + desc.ZRange) * 0.5f;
            float offset = Random.Range(0f, _radius);
            float x;
            float z;
            if (charPos.x < midX)
            {
                if (charPos.z < midZ)
                {
                    x = desc.MaxBorderX - offset;
                    z = desc.MaxBorderZ - _border - offset;
                }
                else
                {
                    x = desc.MaxBorderX - offset;
                    z = desc.MinBorderZ + _border + offset;
                }
            }
            else if (charPos.z < midZ)
            {
                x = desc.MinBorderX + offset;
                z = desc.MaxBorderZ - _border - offset;
            }
            else
            {
                x = desc.MinBorderX + offset;
                z = desc.MinBorderZ + _border + offset;
            }
            return new Vector3(x, 0f, z);
        }
    }
}
