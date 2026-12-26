// PORTED_CLASS: DigitalOpus.MB.Core.ShaderTextureProperty
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using UnityEngine;

namespace DigitalOpus.MB.Core
{
    [Serializable]
    public class ShaderTextureProperty
    {
        public string name;
        public bool isNormalMap;
        [HideInInspector]
        public bool isNormalDontKnow;

        // PORTED_RVA: 0x8d23f70
        public ShaderTextureProperty(string n, bool norm)
        {
            name = n;
            isNormalMap = norm;
            isNormalDontKnow = false;
        }

        // PORTED_RVA: 0x8d23fb0
        public ShaderTextureProperty(string n, bool norm, bool isNormalDontKnow)
        {
            name = n;
            isNormalMap = norm;
            this.isNormalDontKnow = isNormalDontKnow;
        }

        // PORTED_RVA: 0x8d23ffc
        public override bool Equals(object obj)
        {
            if (!(obj is ShaderTextureProperty))
            {
                return false;
            }
            ShaderTextureProperty b = (ShaderTextureProperty)obj;
            if (!name.Equals(b.name))
            {
                return false;
            }
            if (isNormalMap != b.isNormalMap)
            {
                return false;
            }
            return true;
        }

        // PORTED_RVA: 0x8d240a4
        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        // PORTED_RVA: 0x8d240ac
        public static string[] GetNames(List<ShaderTextureProperty> props)
        {
            string[] ss = new string[props.Count];
            for (int i = 0; i < ss.Length; i++)
            {
                ss[i] = props[i].name;
            }
            return ss;
        }
    }
}
