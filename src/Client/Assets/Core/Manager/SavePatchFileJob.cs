using Assets.Core.Any;
using Assets.Core.Models.Users;
using Core;

namespace Assets.Core.Manager
{
    public class SavePatchFileJob : ThreadedJob
    {
        private readonly Player _player;
        private readonly CryptoManager _manager;

        private static bool _inited;
        private static char[] _chars = new char[30000];
        private static ISerializeWriter _writer;
        private static CustomStringBuilder _stringBuilder = new CustomStringBuilder(_chars);

        private int _lengthSave;

        static SavePatchFileJob()
        {
            _writer = new JsonWriter(_stringBuilder);
        }

        public static void Initialize()
        {
            _inited = true;
        }

        public SavePatchFileJob(Player player, CryptoManager manager)
        {
            _player = player;
            _manager = manager;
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
            _writer.WriteDictionaryStart();
            _writer.WriteKeyValue("uid", _player.Uid);
            _writer.NextValue();
            _writer.WriteKeyValue("action", _player.ServerCommandModel);
            _writer.WriteDictionaryEnd();
            char[] data = _stringBuilder.GetData();
            int length = _stringBuilder.GetLength();
            DataUtility.XorData(_player.Uid.GetHashCode(), data, length);
            _manager.SavePatchDataFile(data, length);
            _stringBuilder.Clear(true);
        }
    }
}
