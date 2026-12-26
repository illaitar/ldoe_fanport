// PORTED_CLASS: Assets.Core.Game.Battle.AreaField.CircleAreaFieldController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using System.Collections.Generic;
using Assets.Core.Any.Tween;
using Assets.Core.Game.Battle.Location.Generation;
using Assets.Core.GameCache;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest;
using Assets.Core.Models.Tuple;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.AreaField
{
    public class CircleAreaFieldController : BattleSinglePoolItemController, IAreaTelegraph, IPoolItemObject
    {
        public CircleAreaFieldContainer Container;
        private bool _materialInitialized;
        private readonly List<Color> _defaultColors;
        private readonly List<Material> _instancedMaterials;
        private Mesh _mesh;
        private Transform _followTransform;
        private IPointOfInterest _followPointOfInterest;
        private CharacterModel _characterOwner;
        private bool _isFollowRotation;
        private float _minHeight;

        // PORTED_RVA: 0x4c7e90c
        Transform IAreaTelegraph.transform
        {
            get => transform;
        }

        // PORTED_RVA: 0x4c7d610
        public void Init(BattleContext battleContext, Vector3 position, Vector3 rotation, double duration, float radius, float angle, Transform follow = default, string customConfigId = default)
        {
            _followTransform = follow;
            BattleContentInit(battleContext);
            _mesh = ProceduralHelper.GenerateCircleMesh(angle, 0.1f, 1.01f);
            InitMeshAndScaleAnimation(position, rotation, duration, Vector3.zero, new Vector3(radius, radius, radius), customConfigId);
        }

        // PORTED_RVA: 0x4c7dea4
        public void Init(BattleContext battleContext, double duration, float radius, float angle, IPointOfInterest follow, CharacterModel owner, string customConfigId = default)
        {
            _followPointOfInterest = follow;
            _characterOwner = owner;
            BattleContentInit(battleContext);
            _mesh = ProceduralHelper.GenerateCircleMesh(angle, 0.1f, 1.01f);
            var position = _followPointOfInterest.Generate(BattleContext.Player, BattleContext.LocationModel, _characterOwner);
            InitMeshAndScaleAnimation(position, Vector3.zero, duration, Vector3.zero, new Vector3(radius, radius, radius), customConfigId);
        }

        // PORTED_RVA: 0x4c7e090
        public void Init(BattleContext battleContext, Vector3 position, Vector3 rotation, double duration, Vector2 size, string customConfigId = default)
        {
            BattleContentInit(battleContext);
            _mesh = ProceduralHelper.GenerateArrowMesh(size);
            InitMeshAndScaleAnimation(position, rotation, duration, new Vector3(1f, 1f, 0f), Vector3.one, customConfigId);
        }

        // PORTED_RVA: 0x4c7e190
        public void SetFollowRotation(CharacterModel characterHolder)
        {
            _characterOwner = characterHolder;
            _isFollowRotation = true;
        }

        // PORTED_RVA: 0x4c7e1a0
        public void StopFollow()
        {
            _followTransform = null;
            _followPointOfInterest = null;
        }

        // PORTED_RVA: 0x4c7e1c8
        public void SetDuration(float duration)
        {
            Container.ScaleAnimation.Duration = duration;
        }

        // PORTED_RVA: 0x4c7d734
        private void InitMeshAndScaleAnimation(Vector3 position, Vector3 rotation, double duration, Vector3 fromScale, Vector3 toScale, string customConfigId = default)
        {
            IDictionary<string, object> customConfig = null;
            if (!string.IsNullOrEmpty(customConfigId))
            {
                customConfig = BattleContext.References.ContentViews[customConfigId].ParamsNode;
            }
            foreach (var filter in Container.Filters)
            {
                filter.sharedMesh = _mesh;
            }
            if (!_materialInitialized)
            {
                foreach (var renderer in Container.Renderers)
                {
                    var material = UnityEngine.Object.Instantiate(renderer.sharedMaterial);
                    renderer.material = material;
                    _instancedMaterials.Add(material);
                    if (customConfig != null)
                    {
                        material.SetInt("_ZTest", customConfig.GetInt("material_ztest", 0));
                        material.renderQueue = customConfig.GetInt("material_render_queue", 0);
                    }
                    _defaultColors.Add(material.GetColor("_TintColor"));
                }
                _materialInitialized = true;
            }
            Container.ScaleAnimation.AddOnFinish(OnFinish);
            float yOffset = customConfig != null ? customConfig.GetFloat("y_offset", 0f) : 0f;
            _minHeight = BattleContext.LocationModel.ViewDescription.GroundMarkersMinHeight;
            position.y += yOffset;
            Container.Transform.position = ClampToMinHeight(position);
            Container.Transform.rotation = Quaternion.Euler(rotation);
            Container.MaxCircleTransform.localScale = toScale;
            Container.ScaleAnimation.Duration = (float)duration;
            Container.ScaleAnimation.From = fromScale;
            Container.ScaleAnimation.To = toScale;
            Container.ScaleAnimation.Play();
        }

        // PORTED_RVA: 0x4c7e1fc
        private void Update()
        {
            if (_followTransform != null)
            {
                Container.Transform.position = ClampToMinHeight(_followTransform.position);
            }
            else if (_followPointOfInterest != null)
            {
                Container.Transform.position = ClampToMinHeight(_followPointOfInterest.Generate(BattleContext.Player, BattleContext.LocationModel, _characterOwner));
            }
            if (_isFollowRotation)
            {
                Container.Transform.rotation = Quaternion.Euler(_characterOwner.Rotation);
            }
        }

        // PORTED_RVA: 0x4c7e1ec
        private Vector3 ClampToMinHeight(Vector3 position)
        {
            if (position.y < _minHeight)
            {
                position.y = _minHeight;
            }
            return position;
        }

        // PORTED_RVA: 0x4c7e3cc
        private void OnFinish(TweenAnimation obj)
        {
            StartCoroutine(Hide());
        }

        // PORTED_RVA: 0x4c7e3ec
        private IEnumerator Hide()
        {
            var renderers = Container.Renderers;
            var colors = new List<CustomTuple<Color, Color>>();
            for (int i = 0; i < _defaultColors.Count; i++)
            {
                var color = _defaultColors[i];
                colors.Add(new CustomTuple<Color, Color>(color, new Color(color.r, color.g, color.b, 0f)));
            }
            float progress = 0f;
            while (progress < 1f)
            {
                progress += Time.deltaTime * 5f;
                for (int i = 0; i < colors.Count; i++)
                {
                    var pair = colors[i];
                    renderers[i].material.SetColor("_TintColor", Color.Lerp(pair.Item1, pair.Item2, progress));
                }
                yield return new WaitForEndOfFrame();
            }
            Dispose();
        }

        // PORTED_RVA: 0x4c7e480
        public override void Prepare()
        {
            Container.ScaleAnimation.Stop();
            StopAllCoroutines();
            base.Prepare();
            var renderers = Container.Renderers;
            for (int i = 0; i < _defaultColors.Count; i++)
            {
                renderers[i].material.SetColor("_TintColor", _defaultColors[i]);
            }
        }

        // PORTED_RVA: 0x4c7e5b8
        public override void Dispose()
        {
            if (!IsInited)
            {
                return;
            }
            UnityEngine.Object.Destroy(_mesh);
            Container.ScaleAnimation.Stop();
            StopAllCoroutines();
            _isFollowRotation = false;
            _characterOwner = null;
            base.Dispose();
        }

        // PORTED_RVA: 0x4c7e670
        protected override void OnDestroying()
        {
            foreach (var material in _instancedMaterials)
            {
                if (material != null)
                {
                    UnityEngine.Object.Destroy(material);
                }
            }
            _instancedMaterials.Clear();
        }

        // PORTED_RVA: 0x4c7e828
        public CircleAreaFieldController()
        {
            _defaultColors = new List<Color>();
            _instancedMaterials = new List<Material>();
            _minHeight = float.MinValue;
        }
    }
}
