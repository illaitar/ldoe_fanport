// PORTED_CLASS: Assets.Core.Sync.Views.Battle.BushesShaker
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Sync.Views.Battle
{
    public class BushesShaker
    {
        private static readonly int MainTexId = global::UnityEngine.Shader.PropertyToID("_MainTex");
        private static readonly int StepTexStId = global::UnityEngine.Shader.PropertyToID("_StepTex_ST");
        private static readonly int StepTexId = global::UnityEngine.Shader.PropertyToID("_StepTex");
        private static readonly int GrassTintColorId = global::UnityEngine.Shader.PropertyToID("_GrassTintColor");
        private static readonly int LocationSizeId = global::UnityEngine.Shader.PropertyToID("_LocationSize");

        // PORTED_RVA: 0x54b1fdc
        public BushesShaker()
        {
        }

        // PORTED_RVA: 0x54b0ec0
        public global::System.ValueTuple<int, int>[] GenerateHashes(int maxCharacters)
        {
            var hashes = new global::System.ValueTuple<int, int>[maxCharacters / 2];
            for (int i = 0; i < hashes.Length; i++)
            {
                int posId = global::UnityEngine.Shader.PropertyToID("_CharPos_" + i.ToString());
                int speedId = global::UnityEngine.Shader.PropertyToID("_CharSpeed_" + i.ToString());
                hashes[i] = (posId, speedId);
            }
            return hashes;
        }

        // PORTED_RVA: 0x54b10a8
        public global::UnityEngine.RenderTexture GenerateRenderTexture(global::UnityEngine.Vector2 size)
        {
            int width = (int)global::System.Math.Ceiling(size.x * 4f);
            int height = (int)global::System.Math.Ceiling(size.y * 4f);
            width--;
            width |= width >> 1;
            width |= width >> 2;
            width |= width >> 4;
            width |= width >> 8;
            width |= width >> 16;
            width++;
            height--;
            height |= height >> 1;
            height |= height >> 2;
            height |= height >> 4;
            height |= height >> 8;
            height |= height >> 16;
            height++;
            var renderTexture = new global::UnityEngine.RenderTexture(width, height, 0);
            renderTexture.name = "BushesShaker.GenerateRenderTexture";
            return renderTexture;
        }

        // PORTED_RVA: 0x54b11cc
        public void SetCharacters(global::System.Collections.Generic.IEnumerable<global::System.ValueTuple<string, global::Models.Maths.Vector2D, float>> characters, global::System.ValueTuple<int, int>[] hashes, global::UnityEngine.Vector2 locationSize, ref global::UnityEngine.RenderTexture renderTexture, ref global::UnityEngine.Material grassMaterial, ref global::UnityEngine.Material stepMaterial, ref global::UnityEngine.Color ggrassMultiplyColor)
        {
            if (grassMaterial == null)
            {
                return;
            }
            using (var enumerator = characters.GetEnumerator())
            {
                for (int i = 0; i < hashes.Length; i++)
                {
                    var (posId, speedId) = hashes[i];
                    var c1 = enumerator.MoveNext()
                        ? (enumerator.Current.Item2, enumerator.Current.Item3)
                        : (new global::Models.Maths.Vector2D(100000f, 100000f), 1f);
                    var c2 = enumerator.MoveNext()
                        ? (enumerator.Current.Item2, enumerator.Current.Item3)
                        : (new global::Models.Maths.Vector2D(100000f, 100000f), 1f);
                    float s1 = global::UnityEngine.Mathf.Clamp(c1.Item2, 0.5f, 1f);
                    float s2 = global::UnityEngine.Mathf.Clamp(c2.Item2, 0.5f, 1f);
                    stepMaterial.SetVector(posId, new global::UnityEngine.Vector4(c1.Item1.x, c1.Item1.y, c2.Item1.x, c2.Item1.y));
                    stepMaterial.SetVector(speedId, new global::UnityEngine.Vector2(s1, s2));
                }
            }
            stepMaterial.SetTexture("_MainTex", renderTexture);
            stepMaterial.SetVector("_StepTex_ST", new global::UnityEngine.Vector4(locationSize.x, locationSize.y, locationSize.x * 0.5f, locationSize.y * 0.5f));
            var temporary = global::UnityEngine.RenderTexture.GetTemporary(renderTexture.width, renderTexture.height);
            global::UnityEngine.Graphics.Blit(renderTexture, temporary, stepMaterial);
            global::UnityEngine.Graphics.Blit(temporary, renderTexture);
            global::UnityEngine.RenderTexture.ReleaseTemporary(temporary);
            grassMaterial.SetTexture("_StepTex", renderTexture);
            grassMaterial.SetColor("_GrassTintColor", ggrassMultiplyColor);
            grassMaterial.SetVector("_LocationSize", locationSize);
        }

        public void UpdateStepTextureSinglePlayer(global::System.Collections.Generic.IReadOnlyList<global::Assets.Core.Models.Characters.CharacterModel> characters, global::System.ValueTuple<int, int>[] hashes, global::UnityEngine.Vector2 locationSize, ref global::UnityEngine.RenderTexture renderTexture, ref global::UnityEngine.Material stepMaterial)
        {
            if (renderTexture == null || stepMaterial == null || hashes == null)
            {
                return;
            }
            int index = 0;
            for (int i = 0; i < hashes.Length; i++)
            {
                var (posId, speedId) = hashes[i];
                float x1, z1, spd1;
                if (index < characters.Count)
                {
                    var c = characters[index++];
                    var pos = c.Position;
                    x1 = pos.x;
                    z1 = pos.z;
                    spd1 = c.CurrentSpeed;
                }
                else
                {
                    x1 = 100000f;
                    z1 = 100000f;
                    spd1 = 1f;
                }
                float x2, z2, spd2;
                if (index < characters.Count)
                {
                    var c = characters[index++];
                    var pos = c.Position;
                    x2 = pos.x;
                    z2 = pos.z;
                    spd2 = c.CurrentSpeed;
                }
                else
                {
                    x2 = 100000f;
                    z2 = 100000f;
                    spd2 = 1f;
                }
                float s1 = global::UnityEngine.Mathf.Clamp(spd1, 0.5f, 1f);
                float s2 = global::UnityEngine.Mathf.Clamp(spd2, 0.5f, 1f);
                stepMaterial.SetVector(posId, new global::UnityEngine.Vector4(x1, z1, x2, z2));
                stepMaterial.SetVector(speedId, new global::UnityEngine.Vector2(s1, s2));
            }
            stepMaterial.SetTexture(MainTexId, renderTexture);
            stepMaterial.SetVector(StepTexStId, new global::UnityEngine.Vector4(locationSize.x, locationSize.y, locationSize.x * 0.5f, locationSize.y * 0.5f));
            var temporary = global::UnityEngine.RenderTexture.GetTemporary(renderTexture.width, renderTexture.height);
            global::UnityEngine.Graphics.Blit(renderTexture, temporary, stepMaterial);
            global::UnityEngine.Graphics.Blit(temporary, renderTexture);
            global::UnityEngine.RenderTexture.ReleaseTemporary(temporary);
        }

        public void BindGrassMaterial(global::UnityEngine.Material grassMaterial, global::UnityEngine.RenderTexture renderTexture, global::UnityEngine.Vector2 locationSize, ref global::UnityEngine.Color grassMultiplyColor)
        {
            if (grassMaterial == null)
            {
                return;
            }
            grassMaterial.SetTexture(StepTexId, renderTexture);
            grassMaterial.SetColor(GrassTintColorId, grassMultiplyColor);
            grassMaterial.SetVector(LocationSizeId, locationSize);
        }

        // PORTED_RVA: 0x54b1a64
        public void SetCharactersSinglePlayer(global::System.Collections.Generic.IReadOnlyList<global::Assets.Core.Models.Characters.CharacterModel> characters, global::System.ValueTuple<int, int>[] hashes, global::UnityEngine.Vector2 locationSize, ref global::UnityEngine.RenderTexture renderTexture, ref global::UnityEngine.Material grassMaterial, ref global::UnityEngine.Material stepMaterial, ref global::UnityEngine.Color grassMultiplyColor)
        {
            if (grassMaterial == null)
            {
                return;
            }
            UpdateStepTextureSinglePlayer(characters, hashes, locationSize, ref renderTexture, ref stepMaterial);
            BindGrassMaterial(grassMaterial, renderTexture, locationSize, ref grassMultiplyColor);
        }
    }
}
