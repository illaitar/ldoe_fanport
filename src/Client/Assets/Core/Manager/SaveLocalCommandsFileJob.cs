using Assets.Core.Any;
using Assets.Core.Manager.LocalCommands;
using Assets.Core.Models.Users;
using Core;

namespace Assets.Core.Manager
{
    public class SaveLocalCommandsFileJob : ThreadedJob
    {
        private readonly Player _player;
        private readonly CryptoManager _manager;
        private readonly LocalCommandController _localCommandController;

        private static char[] _chars = new char[30000];
        private static ISerializeWriter _writer;
        private static CustomStringBuilder _stringBuilder = new CustomStringBuilder(_chars);

        static SaveLocalCommandsFileJob()
        {
            _writer = new JsonWriter(_stringBuilder);
        }

        public SaveLocalCommandsFileJob(Player player, CryptoManager manager, LocalCommandController commandController)
        {
            _player = player;
            _manager = manager;
            _localCommandController = commandController;
        }

        public override void Start()
        {
            ThreadFunction();
            IsDone = true;
        }

        protected override void ThreadFunction()
        {
            _error = null;
            _stringBuilder.Clear();
            _writer.WriteValue(_localCommandController.LocalCommandModel);
            char[] data = _stringBuilder.GetData();
            int length = _stringBuilder.GetLength();
            DataUtility.XorData(_player.Uid.GetHashCode(), data, length);
            _manager.SaveLocalCommandsDataFile(data, length);
            _stringBuilder.Clear(true);
        }
    }
}
