// PORTED_CLASS: LdoeClient.Models.Battle.Stalls.StallLikesModel
using System;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using Models.Entities;
using Models.Model.Stall;

namespace LdoeClient.Models.Battle.Stalls
{
    public class StallLikesModel : IStallLikesModel
    {
        private readonly GenericField<IStall, long> _likesField;

        // PORTED_RVA: 0x8a253c4
        // PORTED_RVA: 0x8a25460
        public event Action LikesChanged;

        // PORTED_RVA: 0x8a25840
        public long Likes => _likesField.Value;

        // PORTED_RVA: 0x8a254fc
        public StallLikesModel(IUpdater<IBattleWorldEntity> updater, IStall stall)
        {
            // PORTED_RVA: 0x8a2585c
            // PORTED_RVA: 0x8a25908
            // PORTED_RVA: 0x8a259b4
            _likesField = new GenericField<IStall, long>(
                updater,
                handler => stall.LikesChanged += handler,
                handler => stall.LikesChanged -= handler,
                () => stall.Likes);
        }

        // PORTED_RVA: 0x8a256b4
        private void OnLikesChange(string entityid, long oldvalue, long newvalue)
        {
            LikesChanged?.Invoke();
        }

        // PORTED_RVA: 0x8a256d0
        public void AddListener()
        {
            _likesField.AddListener();
            _likesField.ValueChanged += OnLikesChange;
        }

        // PORTED_RVA: 0x8a25788
        public void RemoveListener()
        {
            _likesField.RemoveListener();
            _likesField.ValueChanged -= OnLikesChange;
        }
    }
}
