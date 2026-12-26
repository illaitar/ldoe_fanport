// PORTED_CLASS: Assets.Core.Manager.LocalCommands.LocalCommandModel
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Extensions;
using Assets.Core.Factory;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;

namespace Assets.Core.Manager.LocalCommands
{
    public class LocalCommandModel : IModel, ISerializableObject
    {
        private readonly List<ILocalCommand> _localCommands = new List<ILocalCommand>();
        private readonly GameManager _gameManager;

        // PORTED_RVA: 0x5860068
        public event Action OnExecuted;

        // PORTED_RVA: 0x58607c0
        public bool IsSerializable => true;

        // PORTED_RVA: 0x585f770
        public LocalCommandModel(GameManager manager, IDictionary<string, object> initNode)
        {
            _gameManager = manager;
            if (initNode == null)
            {
                return;
            }
            if (initNode.GetString("uid", "") != _gameManager.GameSessionManager.UidSocket)
            {
                return;
            }
            if (!initNode.ContainsKey("actions"))
            {
                return;
            }
            foreach (IDictionary<string, object> node in initNode.GetNodeList("actions"))
            {
                string type = node.GetString("type", "");
                ILocalCommand item = FactoryManager.Factory.Build<ILocalCommand>(type, new object[] { manager, node });
                _localCommands.Add(item);
            }
        }

        // PORTED_RVA: 0x585fe78
        public void ExecuteLogicOnInit()
        {
            if (_localCommands.Count != 0)
            {
                Execute();
            }
        }

        // PORTED_RVA: 0x58606bc
        public void AddAction(ILocalCommand command)
        {
            _localCommands.Add(command);
        }

        // PORTED_RVA: 0x585ffe0
        public void Cancel(ILocalCommand command)
        {
            _localCommands.Remove(command);
        }

        // PORTED_RVA: 0x5860a4c
        public void ExecuteOnSceneRestart()
        {
            bool flag = false;
            for (int i = _localCommands.Count - 1; i >= 0; i--)
            {
                if (_localCommands[i].ExecuteOnSceneRestart)
                {
                    _localCommands[i].Execute();
                    _localCommands.RemoveAt(i);
                    flag = true;
                }
            }
            if (flag)
            {
                OnExecuted?.Invoke();
            }
        }

        // PORTED_RVA: 0x58607c8
        private void Execute()
        {
            try
            {
                for (int i = _localCommands.Count - 1; i >= 0; i--)
                {
                    _localCommands[i].Execute();
                }
            }
            catch (Exception)
            {
            }
            finally
            {
                _localCommands.Clear();
                OnExecuted?.Invoke();
            }
        }

        // PORTED_RVA: 0x5860cdc
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("uid", _gameManager.Player.Uid);
            if (_localCommands.Count > 0)
            {
                writer.NextValue();
                writer.WriteKey("actions");
                writer.WriteArrayStart();
                bool flag = false;
                foreach (ILocalCommand localCommand in _localCommands)
                {
                    if (flag)
                    {
                        writer.NextValue();
                    }
                    writer.WriteValue(localCommand);
                    flag = true;
                }
                writer.WriteArrayEnd();
            }
            writer.WriteDictionaryEnd();
        }
    }
}
