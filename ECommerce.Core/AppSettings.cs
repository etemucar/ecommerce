using System.Collections.Generic;
using ECommerce.Core.Security;

namespace ECommerce.Core
{
    public class AppSettings
    {
        public string SecretKey { get; set; }
        public ConnectionStrings ConnectionStrings { get; set; }
        public LoggingSettings LoggingSettings { get; set; }
        public List<string> AllowedHosts { get; set; }
        public TokenOptions TokenOptions { get; set; }
    }

    public class LoggingSettings
    {
        public bool IncludeScopes { get; set; }
        public Loglevel LogLevel { get; set; }
    }

    public class ConnectionStrings
    {
        public string DefaultConnection { get; set; }
    }

    public class Loglevel
    {
        public string Default { get; set; }
        public string System { get; set; }
        public string Microsoft { get; set; }
    }
}