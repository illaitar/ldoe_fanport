using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Manager;
using Ldoe.Tests.Harness;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Ldoe.Tests.Tools
{
    public class CatalogExporterTests
    {
        [UnityTest]
        [Explicit("Run via `./scripts/ldoe catalog --refresh` to export real game IDs from References")]
        public IEnumerator ExportGameCatalog()
        {
            yield return LdoeTestSession.EnsureBooted("home", 0);

            GameManager gm = LdoeTestSession.GM;
            var refs = gm.References;
            var gmLocs = refs.GlobalMaps["0"].Locations;

            StringBuilder sb = new StringBuilder(128 * 1024);
            sb.AppendLine("{");
            sb.AppendLine($"  \"exportedAtUtc\": \"{DateTime.UtcNow:O}\",");
            sb.AppendLine($"  \"homeLocationId\": \"{Escape(gm.Player.GlobalMapMovement.HomeLocationId)}\",");

            // Locations
            sb.AppendLine("  \"locations\": [");
            List<string> locKeys = gmLocs.Keys.OrderBy(k => k, StringComparer.OrdinalIgnoreCase).ToList();
            for (int i = 0; i < locKeys.Count; i++)
            {
                string id = locKeys[i];
                GlobalMapLocationDescription desc = gmLocs[id];
                IReadOnlyList<string> levelIds = desc.LevelIds;
                List<string> scenes = new List<string>(levelIds.Count);
                for (int l = 0; l < levelIds.Count; l++)
                {
                    string lid = levelIds[l];
                    string sceneName = refs.LocationsView.TryGetValue(lid, out var lv) ? lv.Scene : string.Empty;
                    scenes.Add(sceneName ?? string.Empty);
                }

                object adapter = ReflectionInspect.TryGet(desc, "ServerLocationAdapter");
                bool isCoop = adapter != null && adapter.GetType().Name.Contains("Coop");

                bool blockedByReq = false;
                if (desc.Requirements != null)
                {
                    foreach (var rkv in desc.Requirements)
                    {
                        if (rkv.Key == "new_base_access" || rkv.Key == "access_denied")
                        {
                            blockedByReq = true;
                            break;
                        }
                    }
                }

                string comma = i + 1 < locKeys.Count ? "," : string.Empty;
                sb.Append("    {\"id\":\"");
                sb.Append(Escape(id));
                sb.Append("\",\"levels\":");
                sb.Append(levelIds.Count);
                sb.Append(",\"levelIds\":[");
                sb.Append(string.Join(",", levelIds.Select(x => "\"" + Escape(x) + "\"")));
                sb.Append("],\"scenes\":[");
                sb.Append(string.Join(",", scenes.Select(x => "\"" + Escape(x) + "\"")));
                sb.Append("],\"isCoop\":");
                sb.Append(isCoop ? "true" : "false");
                sb.Append(",\"disabled\":");
                sb.Append(blockedByReq ? "true" : "false");
                sb.Append("}");
                sb.AppendLine(comma);
            }
            sb.AppendLine("  ],");

            AppendStringArray(sb, "items", refs.InventoryStacks.Keys, trailingComma: true);
            AppendStringArray(sb, "dialogs", refs.Dialogs.Keys, trailingComma: true);
            AppendStringArray(sb, "overlayDialogs", refs.OverlayDialogs.Keys, trailingComma: true);
            AppendStringArray(sb, "avatars", refs.Avatars.Keys, trailingComma: true);
            AppendStringArray(sb, "scenes", refs.SceneViews.Keys, trailingComma: false);
            sb.AppendLine("}");

            string catalogPath = Path.Combine(Application.dataPath, "LdoeDev", "Catalog", "catalog.json");
            Directory.CreateDirectory(Path.GetDirectoryName(catalogPath));
            File.WriteAllText(catalogPath, sb.ToString(), new UTF8Encoding(false));

            Debug.Log($"[CatalogExporterTests] Exported {locKeys.Count} locations, {refs.InventoryStacks.Count} items, {refs.Dialogs.Count} dialogs, {refs.Avatars.Count} avatars -> {catalogPath}");
            Assert.Greater(locKeys.Count, 10, "Expected >10 GlobalMap locations");
            Assert.Greater(refs.InventoryStacks.Count, 100, "Expected >100 inventory items");
        }

        private static void AppendStringArray(StringBuilder sb, string name, IEnumerable<string> keys, bool trailingComma)
        {
            List<string> sorted = keys.OrderBy(k => k, StringComparer.OrdinalIgnoreCase).ToList();
            sb.Append($"  \"{name}\": [");
            for (int i = 0; i < sorted.Count; i++)
            {
                if (i > 0) sb.Append(",");
                sb.Append("\"");
                sb.Append(Escape(sorted[i]));
                sb.Append("\"");
            }
            sb.AppendLine(trailingComma ? "]," : "]");
        }

        private static string Escape(string s)
        {
            if (string.IsNullOrEmpty(s)) return string.Empty;
            return s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "\\r");
        }
    }
}
