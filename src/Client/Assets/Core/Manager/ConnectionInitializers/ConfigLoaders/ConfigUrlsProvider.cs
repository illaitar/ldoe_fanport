using System;
using System.Collections.Generic;

namespace Assets.Core.Manager.ConnectionInitializers.ConfigLoaders
{
    public class ConfigUrlsProvider
    {
        private readonly IReadOnlyList<string> _urls;
        private int _iterator;

        public ConfigUrlsProvider(IReadOnlyList<string> urls)
        {
            _urls = urls;
        }

        public string GetNextUrl()
        {
            if (_urls.Count == 0)
            {
                throw new IndexOutOfRangeException("ConfigUrlsProvider: urls count was 0");
            }
            string url = _urls[_iterator % _urls.Count];
            _iterator++;
            return url;
        }
    }
}
