using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Rendering;

public sealed class LdoeShaderVariantStripper : IPreprocessShaders
{
    private sealed class ShaderVariantSpec
    {
        public bool IsPortedGlsl;
        public HashSet<string> DeclaredKeywords;
        public HashSet<string> AllowedBranchKeys;
    }

    private static readonly Dictionary<string, ShaderVariantSpec> Cache =
        new Dictionary<string, ShaderVariantSpec>(StringComparer.Ordinal);

    private static readonly Regex PragmaRegex = new Regex(
        @"^\s*#pragma\s+(?:multi_compile\w*|shader_feature\w*)\s+([^\n\r]+)",
        RegexOptions.Compiled | RegexOptions.Multiline);

    private static readonly Regex BranchRegex = new Regex(
        @"^\s*#(?:if|elif)\s+(.+)$",
        RegexOptions.Compiled | RegexOptions.Multiline);

    private static readonly Regex DefinedRegex = new Regex(
        @"defined\(([^)\s]+)\)",
        RegexOptions.Compiled);

    public int callbackOrder => 1000;

    public void OnProcessShader(Shader shader, ShaderSnippetData snippet, IList<ShaderCompilerData> data)
    {
        if (shader == null || data == null || data.Count <= 64)
        {
            return;
        }

        string assetPath = AssetDatabase.GetAssetPath(shader);
        if (string.IsNullOrEmpty(assetPath) || !assetPath.EndsWith(".shader", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        ShaderVariantSpec spec = GetOrParseSpec(assetPath);
        if (!spec.IsPortedGlsl)
        {
            return;
        }

        int before = data.Count;
        List<string> active = new List<string>(16);

        for (int i = data.Count - 1; i >= 0; i--)
        {
            active.Clear();
            ShaderKeyword[] kws = data[i].shaderKeywordSet.GetShaderKeywords();
            for (int k = 0; k < kws.Length; k++)
            {
                string name = kws[k].name;
                if (!string.IsNullOrEmpty(name) && spec.DeclaredKeywords.Contains(name))
                {
                    active.Add(name);
                }
            }

            string key;
            if (active.Count == 0)
            {
                key = string.Empty;
            }
            else
            {
                active.Sort(StringComparer.Ordinal);
                key = string.Join(",", active);
            }

            if (!spec.AllowedBranchKeys.Contains(key))
            {
                data.RemoveAt(i);
            }
        }

        Debug.Log($"[LdoeShaderVariantStripper] {shader.name} ({snippet.shaderType}, pass='{snippet.passName}'): {before} -> {data.Count} variants");
    }

    private static ShaderVariantSpec GetOrParseSpec(string assetPath)
    {
        if (Cache.TryGetValue(assetPath, out ShaderVariantSpec cached))
        {
            return cached;
        }

        ShaderVariantSpec spec = new ShaderVariantSpec();
        string fullPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", assetPath));
        if (!File.Exists(fullPath))
        {
            Cache[assetPath] = spec;
            return spec;
        }

        string text = File.ReadAllText(fullPath);
        if (text.IndexOf("// PORTED_GLSL:", StringComparison.Ordinal) < 0)
        {
            Cache[assetPath] = spec;
            return spec;
        }

        spec.IsPortedGlsl = true;
        spec.DeclaredKeywords = new HashSet<string>(StringComparer.Ordinal);
        spec.AllowedBranchKeys = new HashSet<string>(StringComparer.Ordinal);

        foreach (Match m in PragmaRegex.Matches(text))
        {
            string rest = m.Groups[1].Value;
            int comment = rest.IndexOf("//", StringComparison.Ordinal);
            if (comment >= 0)
            {
                rest = rest.Substring(0, comment);
            }
            string[] tokens = rest.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < tokens.Length; i++)
            {
                if (tokens[i] != "_" && tokens[i] != "__")
                {
                    spec.DeclaredKeywords.Add(tokens[i]);
                }
            }
        }

        List<string> kws = new List<string>(16);
        foreach (Match m in BranchRegex.Matches(text))
        {
            kws.Clear();
            foreach (Match dm in DefinedRegex.Matches(m.Groups[1].Value))
            {
                string kw = dm.Groups[1].Value;
                if (spec.DeclaredKeywords.Contains(kw))
                {
                    kws.Add(kw);
                }
            }
            if (kws.Count > 0)
            {
                kws.Sort(StringComparer.Ordinal);
                spec.AllowedBranchKeys.Add(string.Join(",", kws));
            }
        }

        spec.AllowedBranchKeys.Add(string.Empty);
        string[] baseGlobalCombos =
        {
            "FOG",
            "ULTRA",
            "_MAIN_LIGHT_SHADOWS",
            "FOG,ULTRA",
            "FOG,_MAIN_LIGHT_SHADOWS",
            "ULTRA,_MAIN_LIGHT_SHADOWS",
            "FOG,ULTRA,_MAIN_LIGHT_SHADOWS"
        };
        foreach (string combo in baseGlobalCombos)
        {
            spec.AllowedBranchKeys.Add(combo);
        }

        Cache[assetPath] = spec;
        return spec;
    }
}
