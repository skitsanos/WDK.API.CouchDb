using System;
using System.Collections.Generic;
using System.Linq;

namespace WDK.API.CouchDb
{
    internal static class QueryString
    {
        public static string Build(IEnumerable<KeyValuePair<string, string>> parameters)
        {
            if (parameters == null)
            {
                return string.Empty;
            }

            var pairs = parameters
                .Where(p => !string.IsNullOrWhiteSpace(p.Key))
                .Select(p => Uri.EscapeDataString(p.Key) + "=" + Uri.EscapeDataString(p.Value ?? string.Empty))
                .ToArray();

            if (pairs.Length == 0)
            {
                return string.Empty;
            }

            return "?" + string.Join("&", pairs);
        }
    }
}
