// PORTED_CLASS: Assets.Core.Game.Dialogs.Base.DialogModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.Dialogs;
using Client.Manager.ModelViews;
using Common.ReactCore;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Base
{
    public abstract class DialogModel : IDialogModel, IShowDialogIntention
    {
        private readonly Trigger _closeDialog = new Trigger();
        private readonly IDictionary<string, object> _params;

        // PORTED_RVA: 0x4dcd468
        public ITrigger Escape { get; } = new Trigger();

        // PORTED_RVA: 0x4dcd470
        Trigger IDialogModel.AnimateHide { get; } = new Trigger();

        // PORTED_RVA: 0x4dcd478
        ITrigger IDialogModel.CloseDialog => _closeDialog;

        // PORTED_RVA: 0x4dcd480
        Property<bool> IDialogModel.IsLoaded { get; } = new Property<bool>(false);

        // PORTED_RVA: 0x4dcd488
        Property<bool> IDialogModel.Animated { get; } = new Property<bool>(false);

        // PORTED_RVA: 0x4dcd490
        public Property<bool> IsShow { get; } = new Property<bool>(false);

        // PORTED_RVA: 0x4dcd498
        public Property<bool> IsHidden { get; } = new Property<bool>(false);

        // PORTED_RVA: 0x4dcd4a0
        public OverlayDialogDescription DialogDescription { get; }

        // PORTED_RVA: 0x4dcd4a8
        public IDictionary<string, object> Params => _params;

        // PORTED_RVA: 0x4dc9180
        protected DialogModel(OverlayDialogDescription description)
        {
            DialogDescription = description;
            _params = description.Params ?? EmptyRaw.Default;
        }

        // PORTED_RVA: 0x4dcd4b0
        void IDialogModel.Show()
        {
            IsShow.Value = true;
            IsHidden.Value = false;
        }

        // PORTED_RVA: 0x4dc8cc8
        public void Hide()
        {
            if (!IsShow.Value)
            {
                return;
            }

            IsShow.Value = false;
            if (((IDialogModel)this).Animated.Value)
            {
                ((IDialogModel)this).AnimateHide.Call();
            }
            else
            {
                ((IDialogModel)this).Close();
            }
        }

        // PORTED_RVA: 0x4dcd518
        void IDialogModel.Close()
        {
            IsHidden.Value = true;
            _closeDialog.Call();
        }

        // PORTED_RVA: 0x4dcd57c
        public void CallEscape()
        {
            ((Trigger)Escape).Call();
        }

        // PORTED_RVA: 0x6615444
        public async IAwaiter<(bool, T)> GetResult<T>()
        {
            (bool ok, object result) = await GetResult();
            return (ok, (T)result);
        }

        // PORTED_RVA: 0x4dcd5fc
        protected virtual IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x6614c10
        public T GetParam<T>(string key, T def = default)
        {
            if (typeof(T) == typeof(string))
            {
                return (T)(object)_params.GetString(key, (string)(object)def);
            }

            if (typeof(T) == typeof(long))
            {
                return (T)(object)_params.GetLong(key, (long)(object)def);
            }

            if (typeof(T) == typeof(int))
            {
                return (T)(object)_params.GetInt(key, (int)(object)def);
            }

            if (typeof(T) == typeof(double))
            {
                return (T)(object)_params.GetDouble(key, (double)(object)def);
            }

            if (typeof(T) == typeof(float))
            {
                return (T)(object)_params.GetFloat(key, (float)(object)def);
            }

            if (typeof(T) == typeof(bool))
            {
                return (T)(object)_params.GetBool(key, (bool)(object)def);
            }

            if (typeof(T) == typeof(IList<object>))
            {
                return (T)(object)_params.GetObjectList(key, (IList<object>)(object)def);
            }

            if (typeof(T) == typeof(IDictionary<string, object>))
            {
                return (T)(object)_params.TryGetNode(key, (IDictionary<string, object>)(object)def);
            }

            if (typeof(T) == typeof(Color32))
            {
                return _params.ContainsKey(key) ? (T)(object)_params.GetColor32(key) : def;
            }

            return _params.ContainsKey(key) ? (T)_params[key] : def;
        }
    }
}
