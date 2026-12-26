// PORTED_CLASS: Assets.Core.Game.Battle.AreaField.TelegraphController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using System.Collections.Generic;
using Assets.Core.Any.Tween;
using Assets.Core.Game.Battle.Location.Generation;
using Assets.Core.GameCache;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.AreaField
{
    public class TelegraphController : BattleSinglePoolItemController, IAreaTelegraph, IPoolItemObject
    {
        public TelegraphContainer Container;
        private static readonly int ZTest;
        private static readonly int TintColor;
        private static readonly int BaseColor;
        private Material _material;
        private Color _defaultColor;
        private Color _defaultBaseColor;
        private bool _hasBaseColor;
        private Color _tintColor;
        private float _opacity;
        private int _defaultZTest;
        private int _defaultRenderQueue;
        private Mesh _mesh;
        private float _minHeight;
        private Transform _followTransform;
        private IPointOfInterest _followPointOfInterest;
        private CharacterModel _characterOwner;
        private bool _isFollowRotation;

        // PORTED_RVA: 0x4c800ec
        Transform IAreaTelegraph.transform
        {
            get => transform;
        }

        // PORTED_RVA: 0x4c7ed28
        public void Init(BattleContext battleContext, Vector3 position, Vector3 rotation, double duration, float radius, float angle, Transform follow = default, string customConfigId = default)
        {
            _followTransform = follow;
            BattleContentInit(battleContext);
            InitTelegraph(position, rotation, duration, radius, angle, customConfigId);
        }

        // PORTED_RVA: 0x4c7ee9c
        public void Init(BattleContext battleContext, double duration, float radius, float angle, IPointOfInterest follow, CharacterModel owner, string customConfigId = default)
        {
            _followPointOfInterest = follow;
            _characterOwner = owner;
            BattleContentInit(battleContext);
            var position = _followPointOfInterest.Generate(BattleContext.Player, BattleContext.LocationModel, _characterOwner);
            InitTelegraph(position, Vector3.zero, duration, radius, angle, customConfigId);
        }

        // PORTED_RVA: 0x4c7f050
        public void Init(BattleContext battleContext, Vector3 position, Vector3 rotation, double duration, Vector2 size, string customConfigId = default)
        {
            BattleContentInit(battleContext);
            InitArrowTelegraph(position, rotation, duration, size, customConfigId);
        }

        // PORTED_RVA: 0x4c7f1c0
        public void SetFollowRotation(CharacterModel characterHolder)
        {
            _characterOwner = characterHolder;
            _isFollowRotation = true;
        }

        // PORTED_RVA: 0x4c7f1d0
        public void StopFollow()
        {
            _followTransform = null;
            _followPointOfInterest = null;
        }

        // PORTED_RVA: 0x4c7f1f8
        public void SetDuration(float duration)
        {
            Container.ScaleAnimation.Duration = duration;
        }

        // PORTED_RVA: 0x4c7f21c
        public void SetRenderQueue(int queue)
        {
            if (_material != null)
            {
                _material.renderQueue = queue;
            }
        }

        // PORTED_RVA: 0x4c7f2b4
        public void SetColor(Color color)
        {
            _tintColor = WithAlpha(color, _defaultColor.a);
            ApplyTint();
        }

        // PORTED_RVA: 0x4c7f448
        public void SetOpacity(float opacity)
        {
            _opacity = opacity;
            ApplyTint();
        }

        // PORTED_RVA: 0x4c7f338
        private void ApplyTint()
        {
            if (_material == null)
            {
                return;
            }
            _material.SetColor(TintColor, WithAlpha(_tintColor, _tintColor.a * _opacity));
            if (_hasBaseColor)
            {
                _material.SetColor(BaseColor, WithAlpha(_defaultBaseColor, _defaultBaseColor.a * _opacity));
            }
        }

        // PORTED_RVA: 0x4c7f450
        public override void Prepare()
        {
            Container.ScaleAnimation.Stop();
            StopAllCoroutines();
            base.Prepare();
            TelegraphRenderQueueSorter.Unregister(this);
            _opacity = 1f;
            _tintColor = _defaultColor;
            if (_material == null)
            {
                return;
            }
            _material.SetColor(TintColor, _defaultColor);
            if (_hasBaseColor)
            {
                _material.SetColor(BaseColor, _defaultBaseColor);
            }
        }

        // PORTED_RVA: 0x4c7f660
        public override void Dispose()
        {
            if (!IsInited)
            {
                return;
            }
            TelegraphRenderQueueSorter.Unregister(this);
            UnityEngine.Object.Destroy(_mesh);
            Container.ScaleAnimation.Stop();
            StopAllCoroutines();
            _isFollowRotation = false;
            _characterOwner = null;
            base.Dispose();
        }

        // PORTED_RVA: 0x4c7eddc
        private void InitTelegraph(Vector3 position, Vector3 rotation, double duration, float radius, float angle, string customConfigId)
        {
            _mesh = ProceduralHelper.GenerateCircleMesh(angle, 0.1f, 1.01f);
            ApplyTelegraph(position, rotation, duration, new Vector3(radius, radius, radius), customConfigId);
        }

        // PORTED_RVA: 0x4c7f0dc
        private void InitArrowTelegraph(Vector3 position, Vector3 rotation, double duration, Vector2 size, string customConfigId)
        {
            _mesh = ProceduralHelper.GenerateArrowMesh(size);
            ApplyTelegraph(position, rotation, duration, Vector3.one, customConfigId);
        }

        // PORTED_RVA: 0x4c7f744
        private void ApplyTelegraph(Vector3 position, Vector3 rotation, double duration, Vector3 rendererLocalScale, string customConfigId)
        {
            IDictionary<string, object> customConfig = null;
            if (!string.IsNullOrEmpty(customConfigId))
            {
                customConfig = BattleContext.References.ContentViews[customConfigId].ParamsNode;
            }
            Container.Filter.sharedMesh = _mesh;
            InitMaterial(customConfig);
            TelegraphRenderQueueSorter.Register(this);
            float yOffset = customConfig != null ? customConfig.GetFloat("y_offset", 0f) : 0f;
            _minHeight = BattleContext.LocationModel.ViewDescription.GroundMarkersMinHeight;
            position.y += yOffset;
            Container.Transform.position = ClampToMinHeight(position);
            Container.Transform.rotation = Quaternion.Euler(rotation);
            Container.TelegraphRenderer.transform.localScale = rendererLocalScale;
            Container.ScaleAnimation.Duration = (float)duration;
            Container.ScaleAnimation.AddOnFinish(OnScaleFinished);
            Container.ScaleAnimation.Play();
        }

        // PORTED_RVA: 0x4c7f9e8
        private void InitMaterial(IDictionary<string, object> customConfigDescription)
        {
            if (_material == null)
            {
                _material = Container.TelegraphRenderer.material;
                _defaultColor = _material.GetColor(TintColor);
                _tintColor = _defaultColor;
                _hasBaseColor = _material.HasProperty(BaseColor);
                if (_hasBaseColor)
                {
                    _defaultBaseColor = _material.GetColor(BaseColor);
                }
                _defaultZTest = _material.GetInt(ZTest);
                _defaultRenderQueue = _material.renderQueue;
            }
            if (customConfigDescription != null)
            {
                _material.SetInt(ZTest, customConfigDescription.GetInt("material_ztest", 0));
                _material.renderQueue = customConfigDescription.GetInt("material_render_queue", 0);
            }
            else
            {
                _material.SetInt(ZTest, _defaultZTest);
                _material.renderQueue = _defaultRenderQueue;
            }
        }

        // PORTED_RVA: 0x4c7fd80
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

        // PORTED_RVA: 0x4c7f330
        private static Color WithAlpha(Color color, float alpha)
        {
            color.a = alpha;
            return color;
        }

        // PORTED_RVA: 0x4c7fd70
        private Vector3 ClampToMinHeight(Vector3 position)
        {
            if (position.y < _minHeight)
            {
                position.y = _minHeight;
            }
            return position;
        }

        // PORTED_RVA: 0x4c7ff50
        private void OnScaleFinished(TweenAnimation _)
        {
            StartCoroutine(Hide());
        }

        // PORTED_RVA: 0x4c7ff70
        private IEnumerator Hide()
        {
            var startColor = _material.GetColor(TintColor);
            var endColor = WithAlpha(startColor, 0f);
            float progress = 0f;
            while (progress < 1f)
            {
                progress += Time.deltaTime * 5f;
                _material.SetColor(TintColor, Color.Lerp(startColor, endColor, progress));
                yield return new WaitForEndOfFrame();
            }
            Dispose();
        }

        // PORTED_RVA: 0x4c80004
        public TelegraphController()
        {
            _opacity = 1f;
            _minHeight = float.MinValue;
        }

        // PORTED_RVA: 0x4c8001c
        static TelegraphController()
        {
            ZTest = Shader.PropertyToID("_ZTest");
            TintColor = Shader.PropertyToID("_TintColor");
            BaseColor = Shader.PropertyToID("_BaseColor");
        }
    }
}
