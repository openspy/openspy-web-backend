using CoreWeb.Filters;
using Newtonsoft.Json;
using System;

namespace CoreWeb.Models
{
    public class SessionLookup
    {
        public String sessionKey;
        public ProfileLookup profileLookup;
    };
    public class Session
    {
        public Profile profile;
        public User user;        
        [JsonConverter(typeof(JsonTimeSpanConverter))]
        public TimeSpan? expiresIn;
        [JsonConverter(typeof(JsonDateTimeConverter))]
        public DateTime? expiresAt;
        public String sessionKey;

        public string appName;
    };
}
