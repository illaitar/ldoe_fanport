// PORTED_CLASS: Assets.LocationEditor.Scripts.LocationViewBuilderCoords
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using UnityEngine;

namespace Assets.LocationEditor.Scripts
{
    [Serializable]
    public class LocationViewBuilderCoords
    {
        public int X;
        public int Y;

        // PORTED_RVA: 0x53cf930
        public LocationViewBuilderCoords(int x, int y)
        {
            X = x;
            Y = y;
        }

        // PORTED_RVA: 0x53cf95c
        public bool Compare(LocationViewBuilderCoords coords)
        {
            return X == coords.X && Y == coords.Y;
        }

        // PORTED_RVA: 0x53cf994
        public Vector2 ToVector2()
        {
            return new Vector2(X, Y);
        }

        // PORTED_RVA: 0x53cf9a4
        public void FromVector2(Vector2 vector2)
        {
            X = (int)vector2.x;
            Y = (int)vector2.y;
        }
    }
}
