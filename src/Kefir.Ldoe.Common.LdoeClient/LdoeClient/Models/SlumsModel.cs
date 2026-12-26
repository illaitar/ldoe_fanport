// PORTED_CLASS: LdoeClient.Models.SlumsModel
using System;
using LdoeClient.Models.Battle.Updater;
using Models.Entities;
using Models.Model.BoolModel;
using Models.Model.SlumTask;

namespace LdoeClient.Models
{
    public class SlumsModel : ISlumsModel
    {
        private readonly IUpdater<IUserEntity> _userUpdater;

        // PORTED_RVA: 0x8948d1c
        public event Action TasksChanged;

        // PORTED_RVA: 0x8948e84
        public IBoolModel IsSlums => _userUpdater.Entity.IsSlums;

        // PORTED_RVA: 0x8948fa0
        public ISlumTask SlumTask => _userUpdater.Entity.SlumTask;

        // PORTED_RVA: 0x8948e54
        public SlumsModel(IUpdater<IUserEntity> userUpdater)
        {
            _userUpdater = userUpdater;
        }

        // PORTED_RVA: 0x89490bc
        private void OnTasksChanged()
        {
            TasksChanged?.Invoke();
        }

        // PORTED_RVA: 0x89490d8
        public void AddListener()
        {
            SlumTask.TasksChanged += OnTasksChanged;
        }

        // PORTED_RVA: 0x89491d4
        public void RemoveListener()
        {
            SlumTask.TasksChanged -= OnTasksChanged;
        }
    }
}
