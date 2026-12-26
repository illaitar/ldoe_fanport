// PORTED_CLASS: Assets.Core.Game.Battle.Location.BunkerDoorController
using System;
using System.Collections.Generic;
using Assets.Core.Game.Battle.Target;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Model;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Core.Game.Battle.Location
{
    public class BunkerDoorController : MonoBehaviour, IUseTargetController, ITargetController, ILocationObjectTargetController, ILocationObject, IUIdentified
    {
        [SerializeField]
        private Transform _transform;
        [SerializeField]
        private Collider _collider;
        [SerializeField]
        private NavMeshObstacle _obstacle;
        [SerializeField]
        private float _radius;
        [SerializeField]
        private Animation _animation;
        private Dictionary<string, object> _dict;

        // PORTED_RVA: 0x4ab7c30
        public event LocationObjectHandler OnPreEnter;

        // PORTED_RVA: 0x4ab7d68
        public event LocationObjectHandler OnEnter;

        // PORTED_RVA: 0x4ab7ea0
        public event LocationObjectHandler OnStay;

        // PORTED_RVA: 0x4ab7fd8
        public event LocationObjectHandler OnExit;

        // PORTED_RVA: 0x4ab8110
        public event LocationObjectHandler OnUse;

        // PORTED_RVA: 0x4ab8248
        public event LocationObjectHandler OnAttack;

        // PORTED_RVA: 0x4ab8380
        public event Action DataChanged;

        // PORTED_RVA: 0x4ab8594
        public event Action<ITargetController> OnDestroyObject;

        // PORTED_RVA: 0x4ab7b6c
        public ILocationObject LocationObject => this;

        // PORTED_RVA: 0x4ab7b70
        public float Radius => _radius;

        // PORTED_RVA: 0x4ab7b78
        public string ControllerTag => "bunker_door";

        // PORTED_RVA: 0x4ab7bb8
        public Transform Transform => _transform;

        // PORTED_RVA: 0x4ab7bc0
        public bool IsInitialized { get; private set; }

        // PORTED_RVA: 0x4ab7bd0
        public Collider Collider => _collider;

        // PORTED_RVA: 0x4ab7bd8
        public string UId { get; private set; }

        // PORTED_RVA: 0x4ab7bf0
        public string LocationObjectId => "bunker_door";

        // PORTED_RVA: 0x4ab7be8
        public void SetUId(string uid)
        {
            UId = uid;
        }

        // PORTED_RVA: 0x65c4984
        public T GetProperty<T>(string key)
        {
            return (T)_dict[key];
        }

        // PORTED_RVA: 0x65c4cf8
        public bool TryGetProperty<T>(string key, out T property)
        {
            if (_dict.TryGetValue(key, out object value))
            {
                property = (T)value;
                return true;
            }
            property = default;
            return false;
        }

        // PORTED_RVA: 0x65c4b4c
        public T SetProperty<T>(string key, T property) where T : IModel
        {
            _dict[key] = property;
            return property;
        }

        // PORTED_RVA: 0x4ab84b8
        public bool CallPreEnter(ILocationObject owner)
        {
            if (OnPreEnter != null)
            {
                return OnPreEnter(owner);
            }
            return false;
        }

        // PORTED_RVA: 0x4ab84d8
        public bool CallEnter(ILocationObject owner)
        {
            if (OnEnter != null)
            {
                return OnEnter(owner);
            }
            return false;
        }

        // PORTED_RVA: 0x4ab84f8
        public bool CallExit(ILocationObject owner)
        {
            if (OnExit != null)
            {
                return OnExit(owner);
            }
            return false;
        }

        // PORTED_RVA: 0x4ab8518
        public bool CallOnStay(ILocationObject owner)
        {
            if (OnStay != null)
            {
                return OnStay(owner);
            }
            return false;
        }

        // PORTED_RVA: 0x4ab8538
        public bool CallUse(ILocationObject owner)
        {
            if (OnUse != null)
            {
                return OnUse(owner);
            }
            return false;
        }

        // PORTED_RVA: 0x4ab8558
        public bool CallAttack(ILocationObject owner)
        {
            if (OnAttack != null)
            {
                return OnAttack(owner);
            }
            return false;
        }

        // PORTED_RVA: 0x4ab8578
        public void CallDataChanged()
        {
            DataChanged?.Invoke();
        }

        // PORTED_RVA: 0x4ab86f4
        private void Start()
        {
            IsInitialized = true;
            _dict = new Dictionary<string, object>();
            _dict["opened"] = false;
        }

        // PORTED_RVA: 0x4ab87dc
        public bool CheckUse(CharacterModel model = default)
        {
            return true;
        }

        // PORTED_RVA: 0x4ab87e4
        public void Open()
        {
            _animation.Play();
            _dict["opened"] = true;
        }

        // PORTED_RVA: 0x4ab8884
        private void OnDestroy()
        {
            IsInitialized = false;
            OnDestroyObject?.Invoke(this);
        }

        // PORTED_RVA: 0x4ab88a8
        public BunkerDoorController()
        {
        }
    }
}
