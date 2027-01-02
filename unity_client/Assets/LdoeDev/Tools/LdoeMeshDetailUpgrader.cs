using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ldoe.Dev
{
    /// <summary>
    /// Watertight crease-preserving PN-Triangles subdivision + optional organic height displacement
    /// for upgrading low-poly static and skinned Unity Mesh .asset files in-place.
    /// Always backs up original .asset files into ../superseded/original_meshes_backup/ first.
    /// </summary>
    public static class LdoeMeshDetailUpgrader
    {
        private struct UpgradeSpec
        {
            public string MeshFileName;
            public int Levels;
            public float CreaseAngleDeg;
            public float Curvature;
            public string DisplaceTextureAssetPath;
            public float DisplaceMeters;
        }

        private readonly struct PosKey : IEquatable<PosKey>
        {
            public readonly int X, Y, Z;
            public PosKey(Vector3 v)
            {
                X = Mathf.RoundToInt(v.x * 10000f);
                Y = Mathf.RoundToInt(v.y * 10000f);
                Z = Mathf.RoundToInt(v.z * 10000f);
            }
            public bool Equals(PosKey other) => X == other.X && Y == other.Y && Z == other.Z;
            public override bool Equals(object obj) => obj is PosKey pk && Equals(pk);
            public override int GetHashCode() => (X * 73856093) ^ (Y * 19349663) ^ (Z * 83492791);
        }

        private readonly struct PosEdgeKey : IEquatable<PosEdgeKey>
        {
            public readonly PosKey A, B;
            public PosEdgeKey(PosKey a, PosKey b)
            {
                if (Compare(a, b) <= 0) { A = a; B = b; }
                else { A = b; B = a; }
            }
            private static int Compare(PosKey a, PosKey b)
            {
                if (a.X != b.X) return a.X.CompareTo(b.X);
                if (a.Y != b.Y) return a.Y.CompareTo(b.Y);
                return a.Z.CompareTo(b.Z);
            }
            public bool Equals(PosEdgeKey o) => A.Equals(o.A) && B.Equals(o.B);
            public override bool Equals(object obj) => obj is PosEdgeKey k && Equals(k);
            public override int GetHashCode() => (A.GetHashCode() * 397) ^ B.GetHashCode();
        }

        private readonly struct IdxEdgeKey : IEquatable<IdxEdgeKey>
        {
            public readonly int A, B;
            public IdxEdgeKey(int a, int b)
            {
                if (a < b) { A = a; B = b; } else { A = b; B = a; }
            }
            public bool Equals(IdxEdgeKey o) => A == o.A && B == o.B;
            public override bool Equals(object obj) => obj is IdxEdgeKey k && Equals(k);
            public override int GetHashCode() => (A * 73856093) ^ (B * 19349663);
        }

        private static readonly UpgradeSpec[] HeroSpecs =
        {
            // Ultra-low-poly limestone boulders & rubble (197 tris -> ~3152 sculpted tris with gentle rock relief!)
            new UpgradeSpec { MeshFileName = "Resource.asset", Levels = 2, CreaseAngleDeg = 55f, Curvature = 0.72f, DisplaceTextureAssetPath = "Assets/Content/Models/Resource/Basic/Mats/rock0.png", DisplaceMeters = 0.042f },
            new UpgradeSpec { MeshFileName = "Remains.asset",  Levels = 2, CreaseAngleDeg = 55f, Curvature = 0.70f, DisplaceTextureAssetPath = "Assets/Content/Models/Resource/Basic/Mats/rock0.png", DisplaceMeters = 0.025f },

            // Ultra-low-poly 49-tri octagonal tree stumps -> smooth rounded organic stumps
            new UpgradeSpec { MeshFileName = "Spruce_0_Remain.asset", Levels = 2, CreaseAngleDeg = 42f, Curvature = 0.68f },
            new UpgradeSpec { MeshFileName = "Spruce_2_Remain.asset", Levels = 2, CreaseAngleDeg = 42f, Curvature = 0.68f },
            new UpgradeSpec { MeshFileName = "Spruce_3_Remain.asset", Levels = 2, CreaseAngleDeg = 42f, Curvature = 0.68f },
            new UpgradeSpec { MeshFileName = "Spruce_6_remain.asset", Levels = 1, CreaseAngleDeg = 42f, Curvature = 0.65f },

            // Broken turquoise pickup truck at Home Base spawn (crease-preserving: smooth curves, sharp crates/frames!)
            new UpgradeSpec { MeshFileName = "pickup_car.asset",   Levels = 1, CreaseAngleDeg = 36f, Curvature = 0.60f },
            new UpgradeSpec { MeshFileName = "pickup_car_0.asset", Levels = 1, CreaseAngleDeg = 36f, Curvature = 0.60f },

            // Core Home Base workbenches (crease-preserving 4x detail)
            new UpgradeSpec { MeshFileName = "Smeltery.asset",         Levels = 1, CreaseAngleDeg = 38f, Curvature = 0.60f },
            new UpgradeSpec { MeshFileName = "Firepit.asset",          Levels = 1, CreaseAngleDeg = 42f, Curvature = 0.65f },
            new UpgradeSpec { MeshFileName = "Wood_Workbench_0.asset", Levels = 1, CreaseAngleDeg = 36f, Curvature = 0.55f },
            new UpgradeSpec { MeshFileName = "Stone_Workbench.asset",  Levels = 1, CreaseAngleDeg = 38f, Curvature = 0.58f },

            // Player Survivor Skinned Meshes (140-tri blocky head -> 560 smooth tris; torso/legs/boots 4x smoother!)
            new UpgradeSpec { MeshFileName = "ManSurvivor0_Head.asset",      Levels = 1, CreaseAngleDeg = 48f, Curvature = 0.62f },
            new UpgradeSpec { MeshFileName = "ManSurvivor0_Head_0.asset",    Levels = 1, CreaseAngleDeg = 48f, Curvature = 0.62f },
            new UpgradeSpec { MeshFileName = "ManSurvivor0_Head_1.asset",    Levels = 1, CreaseAngleDeg = 48f, Curvature = 0.62f },
            new UpgradeSpec { MeshFileName = "ManSurvivor0_Head_1_0.asset",  Levels = 1, CreaseAngleDeg = 48f, Curvature = 0.62f },
            new UpgradeSpec { MeshFileName = "ManSurvivor0_Torso.asset",     Levels = 1, CreaseAngleDeg = 42f, Curvature = 0.55f },
            new UpgradeSpec { MeshFileName = "ManSurvivor0_Torso_0.asset",   Levels = 1, CreaseAngleDeg = 42f, Curvature = 0.55f },
            new UpgradeSpec { MeshFileName = "ManSurvivor0_Torso_1.asset",   Levels = 1, CreaseAngleDeg = 42f, Curvature = 0.55f },
            new UpgradeSpec { MeshFileName = "ManSurvivor0_Torso_1_0.asset", Levels = 1, CreaseAngleDeg = 42f, Curvature = 0.55f },
            new UpgradeSpec { MeshFileName = "ManSurvivor0_Legs.asset",      Levels = 1, CreaseAngleDeg = 42f, Curvature = 0.55f },
            new UpgradeSpec { MeshFileName = "ManSurvivor0_Legs_0.asset",    Levels = 1, CreaseAngleDeg = 42f, Curvature = 0.55f },
            new UpgradeSpec { MeshFileName = "ManSurvivor0_Legs_1.asset",    Levels = 1, CreaseAngleDeg = 42f, Curvature = 0.55f },
            new UpgradeSpec { MeshFileName = "ManSurvivor0_Legs_1_0.asset",  Levels = 1, CreaseAngleDeg = 42f, Curvature = 0.55f },
            new UpgradeSpec { MeshFileName = "ManSurvivor0_Feet.asset",      Levels = 1, CreaseAngleDeg = 40f, Curvature = 0.55f },
            new UpgradeSpec { MeshFileName = "ManSurvivor0_Feet_0.asset",    Levels = 1, CreaseAngleDeg = 40f, Curvature = 0.55f },
            new UpgradeSpec { MeshFileName = "ManSurvivor0_Feet_1.asset",    Levels = 1, CreaseAngleDeg = 40f, Curvature = 0.55f },
            new UpgradeSpec { MeshFileName = "ManSurvivor0_Feet_2.asset",    Levels = 1, CreaseAngleDeg = 40f, Curvature = 0.55f },

            // Core Zombie Skinned Meshes (Roaming / Fast Biter / Bloater / Frenzied Giant)
            new UpgradeSpec { MeshFileName = "Zombie_Cut.asset",   Levels = 1, CreaseAngleDeg = 44f, Curvature = 0.55f },
            new UpgradeSpec { MeshFileName = "Zombie_Cut_0.asset", Levels = 1, CreaseAngleDeg = 44f, Curvature = 0.55f },
            new UpgradeSpec { MeshFileName = "Zombie_Cut_1.asset", Levels = 1, CreaseAngleDeg = 44f, Curvature = 0.55f },
            new UpgradeSpec { MeshFileName = "Zombie_Cut_2.asset", Levels = 1, CreaseAngleDeg = 44f, Curvature = 0.55f },
            new UpgradeSpec { MeshFileName = "Zombie_Fat.asset",   Levels = 1, CreaseAngleDeg = 44f, Curvature = 0.55f },
            new UpgradeSpec { MeshFileName = "Zombie_Fat_0.asset", Levels = 1, CreaseAngleDeg = 44f, Curvature = 0.55f },
            new UpgradeSpec { MeshFileName = "Zombie_Fat_1.asset", Levels = 1, CreaseAngleDeg = 44f, Curvature = 0.55f },
            new UpgradeSpec { MeshFileName = "TankCut.asset",      Levels = 1, CreaseAngleDeg = 44f, Curvature = 0.55f },
        };

        private static string BackupDir => Path.GetFullPath(Path.Combine(Application.dataPath, "../../superseded/original_meshes_backup"));

        [MenuItem("LDOE/Meshes/Upgrade Hero Meshes (PN-Triangles)")]
        public static void UpgradeHeroMeshesBatch()
        {
            Directory.CreateDirectory(BackupDir);
            int upgraded = 0, skipped = 0;

            foreach (UpgradeSpec spec in HeroSpecs)
            {
                string assetPath = "Assets/Mesh/" + spec.MeshFileName;
                string fullPath = Path.GetFullPath(Path.Combine(Application.dataPath, "Mesh", spec.MeshFileName));
                if (!File.Exists(fullPath))
                {
                    Debug.Log($"[LdoeMeshDetailUpgrader] SKIP missing: {assetPath}");
                    skipped++;
                    continue;
                }

                // Restore from backup if re-running so subdivision is always idempotent!
                string backupPath = Path.Combine(BackupDir, spec.MeshFileName);
                if (!File.Exists(backupPath))
                {
                    File.Copy(fullPath, backupPath, false);
                }
                else
                {
                    File.Copy(backupPath, fullPath, true);
                    AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport);
                }

                Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(assetPath);
                if (mesh == null)
                {
                    Debug.LogWarning($"[LdoeMeshDetailUpgrader] Failed to load Mesh: {assetPath}");
                    skipped++;
                    continue;
                }
                if (mesh.blendShapeCount > 0)
                {
                    Debug.Log($"[LdoeMeshDetailUpgrader] SKIP has blendShapes ({mesh.blendShapeCount}): {spec.MeshFileName}");
                    skipped++;
                    continue;
                }

                int origVerts = mesh.vertexCount;
                int origTris = CountTris(mesh);

                if (origTris > 8000)
                {
                    Debug.Log($"[LdoeMeshDetailUpgrader] SKIP already high-poly ({origTris} tris): {spec.MeshFileName}");
                    skipped++;
                    continue;
                }

                for (int lv = 0; lv < spec.Levels; lv++)
                {
                    if (!SubdividePNOnce(mesh, spec.CreaseAngleDeg, spec.Curvature))
                    {
                        Debug.LogWarning($"[LdoeMeshDetailUpgrader] Subdivide aborted at lv {lv} for {spec.MeshFileName}");
                        break;
                    }
                }

                if (!string.IsNullOrEmpty(spec.DisplaceTextureAssetPath) && spec.DisplaceMeters > 0.0001f)
                {
                    ApplyHeightDisplacement(mesh, spec.DisplaceTextureAssetPath, spec.DisplaceMeters, spec.CreaseAngleDeg);
                }

                mesh.RecalculateBounds();
                EditorUtility.SetDirty(mesh);
                upgraded++;
                Debug.Log($"[LdoeMeshDetailUpgrader] OK {spec.MeshFileName}: {origVerts}v/{origTris}t -> {mesh.vertexCount}v/{CountTris(mesh)}t (skinned={mesh.boneWeights.Length > 0})");
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[LdoeMeshDetailUpgrader] DONE: upgraded={upgraded}, skipped={skipped}, backup={BackupDir}");
        }

        [MenuItem("LDOE/Meshes/Revert All Upgraded Meshes")]
        public static void RevertAllUpgradedMeshes()
        {
            if (!Directory.Exists(BackupDir))
            {
                Debug.Log("[LdoeMeshDetailUpgrader] No backup directory found.");
                return;
            }
            int restored = 0;
            foreach (string bak in Directory.GetFiles(BackupDir, "*.asset"))
            {
                string fn = Path.GetFileName(bak);
                string dst = Path.GetFullPath(Path.Combine(Application.dataPath, "Mesh", fn));
                File.Copy(bak, dst, true);
                restored++;
            }
            AssetDatabase.Refresh();
            Debug.Log($"[LdoeMeshDetailUpgrader] Reverted {restored} meshes from {BackupDir}");
        }

        private static int CountTris(Mesh m)
        {
            int t = 0;
            for (int s = 0; s < m.subMeshCount; s++)
            {
                if (m.GetTopology(s) == MeshTopology.Triangles)
                    t += (int)m.GetIndexCount(s) / 3;
            }
            return t;
        }

        private static bool SubdividePNOnce(Mesh mesh, float creaseAngleDeg, float curvature)
        {
            Vector3[] verts = mesh.vertices;
            int nVerts = verts.Length;
            if (nVerts == 0) return false;

            Vector3[] norms = mesh.normals;
            bool hasNorms = norms != null && norms.Length == nVerts;
            Vector4[] tangs = mesh.tangents;
            bool hasTangs = tangs != null && tangs.Length == nVerts;
            Vector2[] uv0 = mesh.uv;
            bool hasUv0 = uv0 != null && uv0.Length == nVerts;
            Vector2[] uv1 = mesh.uv2;
            bool hasUv1 = uv1 != null && uv1.Length == nVerts;
            Color32[] cols = mesh.colors32;
            bool hasCols = cols != null && cols.Length == nVerts;
            BoneWeight[] weights = mesh.boneWeights;
            bool hasWeights = weights != null && weights.Length == nVerts;
            Matrix4x4[] bindposes = mesh.bindposes;

            int subCount = mesh.subMeshCount;
            int[][] subTris = new int[subCount][];
            int totalTris = 0;
            for (int s = 0; s < subCount; s++)
            {
                if (mesh.GetTopology(s) != MeshTopology.Triangles)
                    return false;
                subTris[s] = mesh.GetTriangles(s);
                totalTris += subTris[s].Length / 3;
            }

            if (nVerts + totalTris * 2 > 62000 && mesh.indexFormat == IndexFormat.UInt16)
            {
                mesh.indexFormat = IndexFormat.UInt32;
            }

            // 1. Weld positions and compute welded face-averaged normals + edge adjacency (crease detection)
            PosKey[] posKeys = new PosKey[nVerts];
            for (int i = 0; i < nVerts; i++) posKeys[i] = new PosKey(verts[i]);

            var weldedNormals = new Dictionary<PosKey, Vector3>(nVerts);
            var edgeFaceNormals = new Dictionary<PosEdgeKey, List<Vector3>>(totalTris * 2);

            for (int s = 0; s < subCount; s++)
            {
                int[] tris = subTris[s];
                for (int t = 0; t < tris.Length; t += 3)
                {
                    int i0 = tris[t], i1 = tris[t + 1], i2 = tris[t + 2];
                    Vector3 fn = Vector3.Cross(verts[i1] - verts[i0], verts[i2] - verts[i0]);
                    float mag = fn.magnitude;
                    if (mag < 1e-10f) continue;
                    Vector3 fnNorm = fn / mag;

                    PosKey k0 = posKeys[i0], k1 = posKeys[i1], k2 = posKeys[i2];
                    AccumNormal(weldedNormals, k0, fn);
                    AccumNormal(weldedNormals, k1, fn);
                    AccumNormal(weldedNormals, k2, fn);

                    AddEdgeFace(edgeFaceNormals, new PosEdgeKey(k0, k1), fnNorm);
                    AddEdgeFace(edgeFaceNormals, new PosEdgeKey(k1, k2), fnNorm);
                    AddEdgeFace(edgeFaceNormals, new PosEdgeKey(k2, k0), fnNorm);
                }
            }

            var normKeys = new List<PosKey>(weldedNormals.Keys);
            foreach (PosKey k in normKeys)
            {
                Vector3 n = weldedNormals[k];
                weldedNormals[k] = n.sqrMagnitude > 1e-12f ? n.normalized : Vector3.up;
            }

            float cosCrease = Mathf.Cos(creaseAngleDeg * Mathf.Deg2Rad);
            var smoothEdges = new HashSet<PosEdgeKey>();
            foreach (var kv in edgeFaceNormals)
            {
                List<Vector3> list = kv.Value;
                if (list.Count == 2 && Vector3.Dot(list[0], list[1]) >= cosCrease)
                {
                    smoothEdges.Add(kv.Key);
                }
            }

            // 2. Build subdivided vertex arrays (original verts + edge midpoints)
            var outVerts = new List<Vector3>(verts);
            var outNorms = hasNorms ? new List<Vector3>(norms) : null;
            var outTangs = hasTangs ? new List<Vector4>(tangs) : null;
            var outUv0 = hasUv0 ? new List<Vector2>(uv0) : null;
            var outUv1 = hasUv1 ? new List<Vector2>(uv1) : null;
            var outCols = hasCols ? new List<Color32>(cols) : null;
            var outWeights = hasWeights ? new List<BoneWeight>(weights) : null;

            var edgeMidCache = new Dictionary<IdxEdgeKey, int>(totalTris * 2);

            int GetMidpoint(int a, int b)
            {
                var ik = new IdxEdgeKey(a, b);
                if (edgeMidCache.TryGetValue(ik, out int idx)) return idx;

                Vector3 p0 = verts[a];
                Vector3 p1 = verts[b];
                PosKey ka = posKeys[a];
                PosKey kb = posKeys[b];
                var pek = new PosEdgeKey(ka, kb);

                Vector3 pMid = 0.5f * (p0 + p1);
                if (smoothEdges.Contains(pek) &&
                    weldedNormals.TryGetValue(ka, out Vector3 n0) &&
                    weldedNormals.TryGetValue(kb, out Vector3 n1))
                {
                    // Exact watertight PN-Triangle / cubic Hermite curved midpoint:
                    // Depends ONLY on (p0, p1, weldedN0, weldedN1) -> zero UV seam cracks!
                    Vector3 d01 = p1 - p0;
                    Vector3 offset = (-0.25f * curvature) * (Vector3.Dot(d01, n0) * n0 + Vector3.Dot(-d01, n1) * n1);
                    // Safety clamp: never displace more than 18% of edge length
                    float maxOff = d01.magnitude * 0.18f;
                    if (offset.magnitude > maxOff && offset.sqrMagnitude > 1e-12f)
                        offset = offset.normalized * maxOff;
                    pMid += offset;
                }

                idx = outVerts.Count;
                outVerts.Add(pMid);

                if (hasNorms)
                {
                    Vector3 nm = norms[a] + norms[b];
                    outNorms.Add(nm.sqrMagnitude > 1e-10f ? nm.normalized : Vector3.up);
                }
                if (hasTangs)
                {
                    Vector3 tg = new Vector3(tangs[a].x + tangs[b].x, tangs[a].y + tangs[b].y, tangs[a].z + tangs[b].z);
                    tg = tg.sqrMagnitude > 1e-10f ? tg.normalized : Vector3.right;
                    outTangs.Add(new Vector4(tg.x, tg.y, tg.z, tangs[a].w));
                }
                if (hasUv0) outUv0.Add(0.5f * (uv0[a] + uv0[b]));
                if (hasUv1) outUv1.Add(0.5f * (uv1[a] + uv1[b]));
                if (hasCols) outCols.Add(Color32.Lerp(cols[a], cols[b], 0.5f));
                if (hasWeights) outWeights.Add(LerpBoneWeight(weights[a], weights[b]));

                edgeMidCache[ik] = idx;
                return idx;
            }

            int[][] outSubTris = new int[subCount][];
            for (int s = 0; s < subCount; s++)
            {
                int[] tris = subTris[s];
                int[] nt = new int[tris.Length * 4];
                int o = 0;
                for (int t = 0; t < tris.Length; t += 3)
                {
                    int i0 = tris[t], i1 = tris[t + 1], i2 = tris[t + 2];
                    int m01 = GetMidpoint(i0, i1);
                    int m12 = GetMidpoint(i1, i2);
                    int m20 = GetMidpoint(i2, i0);

                    nt[o++] = i0;  nt[o++] = m01; nt[o++] = m20;
                    nt[o++] = m01; nt[o++] = i1;  nt[o++] = m12;
                    nt[o++] = m20; nt[o++] = m12; nt[o++] = i2;
                    nt[o++] = m01; nt[o++] = m12; nt[o++] = m20;
                }
                outSubTris[s] = nt;
            }

            mesh.Clear(false);
            if (outVerts.Count > 65000) mesh.indexFormat = IndexFormat.UInt32;
            mesh.SetVertices(outVerts);
            if (hasNorms) mesh.SetNormals(outNorms);
            if (hasTangs) mesh.SetTangents(outTangs);
            if (hasUv0) mesh.SetUVs(0, outUv0);
            if (hasUv1) mesh.SetUVs(1, outUv1);
            if (hasCols) mesh.SetColors(outCols);
            if (hasWeights)
            {
                mesh.boneWeights = outWeights.ToArray();
                mesh.bindposes = bindposes;
            }
            mesh.subMeshCount = subCount;
            for (int s = 0; s < subCount; s++)
            {
                mesh.SetTriangles(outSubTris[s], s, false);
            }

            // Recompute smooth/creased normals only on static meshes (keep carefully baked normals on skinned or softly smooth)
            if (!hasWeights)
            {
                RecalculateCreasedNormals(mesh, creaseAngleDeg);
                if (hasTangs) mesh.RecalculateTangents();
            }

            return true;
        }

        private static void ApplyHeightDisplacement(Mesh mesh, string texAssetPath, float meters, float creaseAngleDeg)
        {
            string fullTexPath = Path.GetFullPath(Path.Combine(Application.dataPath, texAssetPath.Substring("Assets/".Length)));
            if (!File.Exists(fullTexPath)) return;

            byte[] pngBytes = File.ReadAllBytes(fullTexPath);
            var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            if (!tex.LoadImage(pngBytes))
            {
                UnityEngine.Object.DestroyImmediate(tex);
                return;
            }

            Vector3[] verts = mesh.vertices;
            Vector2[] uvs = mesh.uv;
            if (uvs == null || uvs.Length != verts.Length)
            {
                UnityEngine.Object.DestroyImmediate(tex);
                return;
            }

            // Compute welded position normals & average UV-sampled height across welded position groups (watertight!)
            var keyNorm = new Dictionary<PosKey, Vector3>(verts.Length);
            var keyHeightSum = new Dictionary<PosKey, float>(verts.Length);
            var keyCount = new Dictionary<PosKey, int>(verts.Length);
            PosKey[] keys = new PosKey[verts.Length];

            for (int i = 0; i < verts.Length; i++)
            {
                keys[i] = new PosKey(verts[i]);
                Color c = tex.GetPixelBilinear(uvs[i].x, uvs[i].y);
                float h = c.r * 0.299f + c.g * 0.587f + c.b * 0.114f;
                if (!keyHeightSum.ContainsKey(keys[i])) { keyHeightSum[keys[i]] = 0f; keyCount[keys[i]] = 0; }
                keyHeightSum[keys[i]] += h;
                keyCount[keys[i]]++;
            }

            for (int s = 0; s < mesh.subMeshCount; s++)
            {
                int[] tris = mesh.GetTriangles(s);
                for (int t = 0; t < tris.Length; t += 3)
                {
                    Vector3 fn = Vector3.Cross(verts[tris[t + 1]] - verts[tris[t]], verts[tris[t + 2]] - verts[tris[t]]);
                    AccumNormal(keyNorm, keys[tris[t]], fn);
                    AccumNormal(keyNorm, keys[tris[t + 1]], fn);
                    AccumNormal(keyNorm, keys[tris[t + 2]], fn);
                }
            }

            // Keep base vertices (bottom 8% Y) anchored to ground so rocks never float!
            Bounds b = mesh.bounds;
            float baseY = b.min.y + b.size.y * 0.08f;

            for (int i = 0; i < verts.Length; i++)
            {
                if (verts[i].y <= baseY) continue;
                PosKey k = keys[i];
                if (!keyNorm.TryGetValue(k, out Vector3 n) || n.sqrMagnitude < 1e-12f) continue;
                float avgH = keyHeightSum[k] / Mathf.Max(1, keyCount[k]);
                float fade = Mathf.Clamp01((verts[i].y - baseY) / Mathf.Max(0.05f, b.size.y * 0.15f));
                verts[i] += n.normalized * ((avgH - 0.5f) * meters * fade);
            }

            mesh.vertices = verts;
            RecalculateCreasedNormals(mesh, creaseAngleDeg);
            mesh.RecalculateTangents();
            UnityEngine.Object.DestroyImmediate(tex);
        }

        private static void RecalculateCreasedNormals(Mesh mesh, float creaseAngleDeg)
        {
            Vector3[] verts = mesh.vertices;
            int n = verts.Length;
            PosKey[] keys = new PosKey[n];
            for (int i = 0; i < n; i++) keys[i] = new PosKey(verts[i]);

            var faceList = new Dictionary<PosKey, List<Vector3>>(n);
            var vertTriNormal = new Vector3[n];
            for (int s = 0; s < mesh.subMeshCount; s++)
            {
                int[] tris = mesh.GetTriangles(s);
                for (int t = 0; t < tris.Length; t += 3)
                {
                    int i0 = tris[t], i1 = tris[t + 1], i2 = tris[t + 2];
                    Vector3 fn = Vector3.Cross(verts[i1] - verts[i0], verts[i2] - verts[i0]);
                    if (fn.sqrMagnitude < 1e-12f) continue;
                    Vector3 fnn = fn.normalized;
                    vertTriNormal[i0] += fnn;
                    vertTriNormal[i1] += fnn;
                    vertTriNormal[i2] += fnn;
                    AddPosFace(faceList, keys[i0], fnn);
                    AddPosFace(faceList, keys[i1], fnn);
                    AddPosFace(faceList, keys[i2], fnn);
                }
            }

            float cosThresh = Mathf.Cos(creaseAngleDeg * Mathf.Deg2Rad);
            var outNorms = new Vector3[n];
            for (int i = 0; i < n; i++)
            {
                Vector3 refN = vertTriNormal[i].sqrMagnitude > 1e-10f ? vertTriNormal[i].normalized : Vector3.up;
                Vector3 sum = Vector3.zero;
                if (faceList.TryGetValue(keys[i], out List<Vector3> fl))
                {
                    for (int j = 0; j < fl.Count; j++)
                    {
                        if (Vector3.Dot(refN, fl[j]) >= cosThresh)
                            sum += fl[j];
                    }
                }
                outNorms[i] = sum.sqrMagnitude > 1e-10f ? sum.normalized : refN;
            }
            mesh.normals = outNorms;
        }

        private static void AccumNormal(Dictionary<PosKey, Vector3> dict, PosKey k, Vector3 fn)
        {
            if (dict.TryGetValue(k, out Vector3 cur)) dict[k] = cur + fn;
            else dict[k] = fn;
        }

        private static void AddEdgeFace(Dictionary<PosEdgeKey, List<Vector3>> dict, PosEdgeKey k, Vector3 fn)
        {
            if (!dict.TryGetValue(k, out List<Vector3> list))
            {
                list = new List<Vector3>(2);
                dict[k] = list;
            }
            list.Add(fn);
        }

        private static void AddPosFace(Dictionary<PosKey, List<Vector3>> dict, PosKey k, Vector3 fn)
        {
            if (!dict.TryGetValue(k, out List<Vector3> list))
            {
                list = new List<Vector3>(6);
                dict[k] = list;
            }
            list.Add(fn);
        }

        private static BoneWeight LerpBoneWeight(BoneWeight a, BoneWeight b)
        {
            var map = new Dictionary<int, float>(8);
            void Add(int bi, float w)
            {
                if (w <= 0f) return;
                if (map.TryGetValue(bi, out float cur)) map[bi] = cur + w;
                else map[bi] = w;
            }
            Add(a.boneIndex0, a.weight0 * 0.5f);
            Add(a.boneIndex1, a.weight1 * 0.5f);
            Add(a.boneIndex2, a.weight2 * 0.5f);
            Add(a.boneIndex3, a.weight3 * 0.5f);
            Add(b.boneIndex0, b.weight0 * 0.5f);
            Add(b.boneIndex1, b.weight1 * 0.5f);
            Add(b.boneIndex2, b.weight2 * 0.5f);
            Add(b.boneIndex3, b.weight3 * 0.5f);

            var sorted = new List<KeyValuePair<int, float>>(map);
            sorted.Sort((x, y) => y.Value.CompareTo(x.Value));

            float sum = 0f;
            int cnt = Mathf.Min(4, sorted.Count);
            for (int i = 0; i < cnt; i++) sum += sorted[i].Value;
            float inv = sum > 1e-6f ? 1f / sum : 1f;

            var res = new BoneWeight();
            if (cnt > 0) { res.boneIndex0 = sorted[0].Key; res.weight0 = sorted[0].Value * inv; }
            if (cnt > 1) { res.boneIndex1 = sorted[1].Key; res.weight1 = sorted[1].Value * inv; }
            if (cnt > 2) { res.boneIndex2 = sorted[2].Key; res.weight2 = sorted[2].Value * inv; }
            if (cnt > 3) { res.boneIndex3 = sorted[3].Key; res.weight3 = sorted[3].Value * inv; }
            return res;
        }
    }
}
