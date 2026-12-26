// PORTED_CLASS: Assets.Core.Models.Cooking.Views.CookingGradeView
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Cooking.Views
{
    public class CookingGradeView
    {
        public string Id { get; private set; }
        public string StarString { get; private set; }
        public Color TextColor { get; private set; }

        // PORTED_RVA: 0x5e32f5c
        public CookingGradeView(string id, IDictionary<string, object> node, Color defaultTextColor)
        {
            Id = id;
            StarString = node.GetString("star", string.Empty);
            TextColor = node.ContainsKey("color") ? (Color)node.GetColor32("color") : defaultTextColor;
        }
    }
}
