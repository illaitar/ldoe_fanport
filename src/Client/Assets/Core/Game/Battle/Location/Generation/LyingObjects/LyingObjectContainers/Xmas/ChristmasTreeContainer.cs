// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Xmas.ChristmasTreeContainer
using System;
using System.Collections.Generic;
using Assets.Core.Manager;
using Extensions;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Xmas
{
    public class ChristmasTreeContainer : LyingObjectContainer, ILyingObjectTriggerContainer
    {
        public List<XmassToysGrades> XmassToys;
        public ToysCatalog ChristmasToysCatalog;
        [Space]
        public float GradeScale = 1.25f;
        public Material GoldMaterial;
        public Material NormalMaterial;
        public Color GradeColor;
        public ParticleSystem CompleteVFX;
        public float RotateTreeToPhoto = -33f;
        [Space]
        public float ScaleFactor = 2f;
        private MaterialPropertyBlock _toyMaterialPropertyBlock;
        private MaterialPropertyBlock _glowMaterialPropertyBlock;
        private List<ToySettings> _toysCatalog;
        private int[] _grades = new int[7];
        private Quaternion _initRotation;

        // PORTED_RVA: 0x4af2714
        public override void Init(IViewContext viewContext)
        {
            ViewContext = viewContext;
            _toyMaterialPropertyBlock = new MaterialPropertyBlock();
            _glowMaterialPropertyBlock = new MaterialPropertyBlock();
            _toysCatalog = ChristmasToysCatalog.ToyCatalog;
        }

        // PORTED_RVA: 0x4af27d4
        private void UpdateObjectGrades(int slotNumber, int grade)
        {
            int oldGrade = _grades[slotNumber];
            _grades[slotNumber] = grade;
            _grades[6] += grade - oldGrade;
            if (_grades[6] >= 240)
            {
                CompleteVFX.Play();
            }
            else
            {
                CompleteVFX.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
        }

        // PORTED_RVA: 0x4af2844
        public void UpdateSlot(string id, int slotNumber, int grade)
        {
            UpdateObjectGrades(slotNumber, grade);
            ToySettings toySettings = null;
            if (id != string.Empty)
            {
                string intValue = GetIntValue(id);
                toySettings = _toysCatalog.Find(settings => settings.Toy_ID == intValue);
            }

            int gradeTier = float.IsInfinity(grade * 0.1f) ? int.MinValue : (int)(grade * 0.1f);
            List<GameObject> places = XmassToys.Find(grades => grades.SlotNumber == slotNumber).Places;
            foreach (GameObject place in places)
            {
                ChristmasToyContainer component = place.GetComponent<ChristmasToyContainer>();
                if (toySettings == null)
                {
                    component.ChristmasToyMeshFilter.sharedMesh = null;
                    component.ChristmasGlowMeshRenderer.enabled = false;
                    continue;
                }

                float scale;
                if (gradeTier < 2)
                {
                    if (gradeTier == 1)
                    {
                        scale = GradeScale * 0.75f;
                    }
                    else if (gradeTier == 0)
                    {
                        scale = GradeScale * 0.5f;
                    }
                    else
                    {
                        scale = 1f;
                    }
                }
                else
                {
                    scale = GradeScale;
                }

                component.ChristmasGlowMeshFilter.transform.SetGlobalScale(Vector3.one * scale);
                if (slotNumber == 0)
                {
                    scale -= (scale - GradeScale * 0.5f) / ScaleFactor;
                }

                component.ChristmasToyMeshFilter.transform.SetGlobalScale(Vector3.one * scale);
                component.ChristmasToyMeshFilter.sharedMesh = toySettings.Mesh;
                component.ChristmasGlowMeshRenderer.enabled = gradeTier > 2;
                _glowMaterialPropertyBlock.SetColor("_TintColor", toySettings.GlowColor);
                if (gradeTier == 4)
                {
                    component.ChristmasToyMeshRenderer.material = GoldMaterial;
                    _toyMaterialPropertyBlock.SetColor("_Color", GradeColor);
                    _glowMaterialPropertyBlock.SetColor("_TintColor", GradeColor);
                }
                else
                {
                    component.ChristmasToyMeshRenderer.material = NormalMaterial;
                    if (toySettings.RandomColor)
                    {
                        Color color = RandomizeToyColor(toySettings.GlowColor);
                        _toyMaterialPropertyBlock.SetColor("_Color", color);
                        _glowMaterialPropertyBlock.SetColor("_TintColor", color);
                    }
                    else
                    {
                        _toyMaterialPropertyBlock.SetColor("_Color", Color.white);
                    }
                }

                component.ChristmasToyMeshRenderer.SetPropertyBlock(_toyMaterialPropertyBlock);
                component.ChristmasGlowMeshRenderer.SetPropertyBlock(_glowMaterialPropertyBlock);
            }
        }

        // PORTED_RVA: 0x4af2f88
        private string GetIntValue(string str)
        {
            string[] parts = str.Split(new string[] { "_" }, StringSplitOptions.None);
            for (int i = 0; i < parts.Length; i++)
            {
                if (int.TryParse(parts[i], out _))
                {
                    return parts[i];
                }
            }

            return "0";
        }

        // PORTED_RVA: 0x4af30b8
        private Color RandomizeToyColor(Color color)
        {
            switch (Random.Range(1, 4))
            {
                case 1:
                    color.r = 1f;
                    color.g = 0.92156863f;
                    color.b = 0.015686275f;
                    break;
                case 2:
                    color.r = 1f;
                    color.g = 0f;
                    color.b = 0f;
                    break;
                case 3:
                    color.r = 0f;
                    color.g = 0f;
                    color.b = 1f;
                    break;
            }

            return color;
        }

        // PORTED_RVA: 0x4af3134
        public void InitTrigger(bool state)
        {
            _initRotation = transform.rotation;
        }

        // PORTED_RVA: 0x4af3164
        public void UpdateTrigger(bool state)
        {
            if (state)
            {
                transform.RotateAround(transform.position, Vector3.up, RotateTreeToPhoto);
            }
            else
            {
                transform.rotation = _initRotation;
            }
        }

        // PORTED_RVA: 0x4af3244
        public ChristmasTreeContainer()
        {
        }
    }
}
