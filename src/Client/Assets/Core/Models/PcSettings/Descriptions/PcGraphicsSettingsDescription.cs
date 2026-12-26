// PORTED_CLASS: Assets.Core.Models.PcSettings.Descriptions.PcGraphicsSettingsDescription
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.PcSettings.Descriptions
{
    public class PcGraphicsSettingsDescription : global::Assets.Core.Models.Description.Description
    {
        private Vector2Int[] _supportedResolutions;
        private Vector2Int[] _customResolutions;

        // PORTED_RVA: 0x5cbecac
        public FullScreenMode DefaultFullScreenMode { get; }

        // PORTED_RVA: 0x5cbc234
        public Vector2Int[] SupportedResolutions => _supportedResolutions ??= FillSupportedResolutions();

        // PORTED_RVA: 0x5cbed90
        public bool UseCustomResolutions { get; }

        // PORTED_RVA: 0x5cbed98
        public PcGraphicsSettingsDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            DefaultFullScreenMode = FullScreenModeExtensions.StringToFullScreenMode(descrNode.GetString("default_fullscreen_mode", string.Empty));
            UseCustomResolutions = descrNode.GetBool("use_custom_resolutions", false);
            _customResolutions = descrNode.GetVector2IntList("custom_resolutions").ToArray();
        }

        // PORTED_RVA: 0x5cbecb4
        private Vector2Int[] FillSupportedResolutions()
        {
            List<Vector2Int> list = new List<Vector2Int>();
            if (UseCustomResolutions)
            {
                list.AddRange(_customResolutions);
                ExcludeNativelyUnsupportedResolutions(list);
            }
            else
            {
                SetDefaultResolutions(list);
            }
            return list.Count == 0 ? Array.Empty<Vector2Int>() : list.ToArray();
        }

        // PORTED_RVA: 0x5cbeec4
        private static void ExcludeNativelyUnsupportedResolutions(List<Vector2Int> descriptionResolutions)
        {
            for (int i = descriptionResolutions.Count - 1; i >= 0; i--)
            {
                Vector2Int target = descriptionResolutions[i];
                if (!Screen.resolutions.Any(resolution => resolution.width == target.x && resolution.height == target.y))
                {
                    descriptionResolutions.Remove(target);
                }
            }
        }

        // PORTED_RVA: 0x5cbf030
        private void SetDefaultResolutions(List<Vector2Int> resolutionsList)
        {
            resolutionsList.AddRange(RemoveDuplicatesWithDifferentRefreshRate(Screen.resolutions));
        }

        // PORTED_RVA: 0x5cbf09c
        private List<Vector2Int> RemoveDuplicatesWithDifferentRefreshRate(Resolution[] nativeResolutions)
        {
            List<Vector2Int> result = new List<Vector2Int>();
            foreach (Resolution resolution in nativeResolutions)
            {
                if (!result.Any(res => res.x == resolution.width && res.y == resolution.height))
                {
                    result.Add(new Vector2Int(resolution.width, resolution.height));
                }
            }
            return result;
        }
    }
}
