// PORTED_CLASS: Client.Auth.Storage.UidAuth.FileSystemUidAuthStore
using System;
using System.Collections.Generic;
using System.IO;
using Assets.Core.Manager;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Decoder;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Encoder;
using Framework.Legacy.Core.Value;
using Models.Extensions;

namespace Client.Auth.Storage.UidAuth
{
    public class FileSystemUidAuthStore : IUidAuthStore
    {
        private readonly string _pathDir;
        private readonly Awaiter<IEither<IValue, IValue>> _completedAwaiter;

        // PORTED_RVA: 0x5359858
        public FileSystemUidAuthStore(string pathDir)
        {
            _pathDir = pathDir;
            _completedAwaiter = new Awaiter<IEither<IValue, IValue>>();
            _completedAwaiter.Complete(ValueExtensions.Consts.EmptyRight);
        }

        // PORTED_RVA: 0x535e628
        public IAwaiter<IValue> GetUidAuth()
        {
            string dirPath = _pathDir + "/Data";
            EtfDecoder decoder = new EtfDecoder();
            string tempFile = Path.Combine(dirPath, "temp" + "authorizations_1");
            string mainFile = Path.Combine(dirPath, "authorizations_1");
            IValue value = GetAuthData(mainFile, decoder);
            Awaiter<IValue> awaiter = new Awaiter<IValue>();
            if (value == null)
            {
                value = GetAuthData(tempFile, decoder);
            }

            awaiter.Complete(value);
            return awaiter;
        }

        // PORTED_RVA: 0x535ebb0
        public IAwaiter<IEither<IValue, IValue>> SaveUidAuth(IValue data)
        {
            try
            {
                string dirPath = _pathDir + "/Data";
                if (!Directory.Exists(dirPath))
                {
                    Directory.CreateDirectory(dirPath);
                }

                IEncoder encoder = new EtfEncoder();
                List<IValue> list = new List<IValue> { data };
                ListValue listValue = new ListValue(list);
                byte[] bytes = encoder.Encode(listValue);
                string tempFile = Path.Combine(dirPath, "temp" + "authorizations_1");
                string mainFile = Path.Combine(dirPath, "authorizations_1");
                File.WriteAllBytes(tempFile, bytes);
                MoveOrReplace(tempFile, mainFile);
                return _completedAwaiter;
            }
            catch (Exception ex)
            {
                AnalyticsManager.TrackClientError("authorizations_1.dat write error", ex.StackTrace);
                throw;
            }
        }

        // PORTED_RVA: 0x535ef78
        public IAwaiter<IEither<IValue, IValue>> DeleteUidAuth()
        {
            string path = _pathDir + "/Data/authorizations_1";
            if (File.Exists(path))
            {
                File.Delete(path);
            }

            return _completedAwaiter;
        }

        // PORTED_RVA: 0x535e7ec
        private static IValue GetAuthData(string file, IDecoder decoder)
        {
            if (!File.Exists(file))
            {
                return null;
            }

            byte[] bytes = File.ReadAllBytes(file);
            if (!decoder.TryDecode(bytes, out IValue decoded))
            {
                return null;
            }

            foreach (IValue item in decoded.TryAsList())
            {
                return item;
            }

            return null;
        }

        // PORTED_RVA: 0x535ef24
        private static void MoveOrReplace(string sourcePath, string destinationPath)
        {
            if (File.Exists(destinationPath))
            {
                File.Replace(sourcePath, destinationPath, null);
            }
            else
            {
                File.Move(sourcePath, destinationPath);
            }
        }
    }
}
