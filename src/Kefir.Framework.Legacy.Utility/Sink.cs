// PORTED_CLASS: Framework.Legacy.Utility.Sink.ISink
// PORTED_CLASS: Framework.Legacy.Utility.Sink.Sink
// PORTED_CLASS: Framework.Legacy.Utility.Sink.CompositeSink
// PORTED_CLASS: Framework.Legacy.Utility.Sink.ConsoleSink
// PORTED_CLASS: Framework.Legacy.Utility.Sink.FileSink
using System;
using System.Collections.Generic;
using System.IO;
using Framework.Legacy.Utility.ServiceLocator;

namespace Framework.Legacy.Utility.Sink
{
    public interface ISink
    {
        void Write(IServiceLocator services, string message);
    }

    public abstract class Sink : ISink
    {
        // PORTED_RVA: 0x891acd0
        protected Sink()
        {
        }

        public abstract void Write(IServiceLocator services, string message);
    }

    public class CompositeSink : Sink
    {
        private readonly IEnumerable<ISink> _sinks;

        // PORTED_RVA: 0x891aca0
        public CompositeSink(IEnumerable<ISink> sinks)
        {
            _sinks = sinks;
        }

        // PORTED_RVA: 0x891acd8
        public override void Write(IServiceLocator services, string message)
        {
            foreach (ISink sink in _sinks)
            {
                sink.Write(services, message);
            }
        }
    }

    public class ConsoleSink : Sink
    {
        // PORTED_RVA: 0x891b08c
        public ConsoleSink()
        {
        }

        // PORTED_RVA: 0x891b000
        public override void Write(IServiceLocator services, string message)
        {
            Console.WriteLine(message + "\r");
        }
    }

    public class FileSink : Sink
    {
        private readonly StreamWriter _streamWriter;

        // PORTED_RVA: 0x891b094
        public FileSink(string path)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            _streamWriter = File.AppendText(path);
        }

        // PORTED_RVA: 0x891b128
        public override void Write(IServiceLocator services, string message)
        {
            _streamWriter.WriteLine(message);
            _streamWriter.Flush();
        }
    }
}
