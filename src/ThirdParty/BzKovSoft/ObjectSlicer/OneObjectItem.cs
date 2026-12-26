// PORTED_CLASS: BzKovSoft.ObjectSlicer.OneObjectItem
using System.Collections.Generic;
using UnityEngine;

namespace BzKovSoft.ObjectSlicer
{
    public class OneObjectItem
    {
        public int groupNumber;
        public GameObject newObject;
        public bool side;
        public List<OneObjectItemMesh> meshes;

        // PORTED_RVA: 0x959bc00
        public OneObjectItem()
        {
        }
    }
}
