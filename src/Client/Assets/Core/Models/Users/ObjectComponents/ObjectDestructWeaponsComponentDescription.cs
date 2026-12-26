// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.ObjectDestructWeaponsComponentDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class ObjectDestructWeaponsComponentDescription : ObjectComponentDescription
    {
        // PORTED_RVA: 0x5fb52a4
        public Dictionary<string, IntPrivate> DestructWeapons { get; }

        // PORTED_RVA: 0x5fb52ac
        public ObjectDestructWeaponsComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            DestructWeapons = new Dictionary<string, IntPrivate>();
            foreach (object obj in descrNode.GetObjectList("destruct_weapons"))
            {
                IList<object> pair = (IList<object>)obj;
                string weaponId = pair[0].ToString();
                int value = Convert.ToInt32(pair[1]);
                DestructWeapons.Add(weaponId, new IntPrivate(value));
            }
        }

        // PORTED_RVA: 0x5fb57d0
        public override void SetData(LocationModel locationModel, LocationObjectModel objectModel, IDictionary<string, object> itemNode)
        {
        }

        // PORTED_RVA: 0x5fb57d4
        public override void ClearData(LocationModel locationModel, LocationObjectModel objectModel)
        {
        }
    }
}
