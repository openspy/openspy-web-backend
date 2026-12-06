using System;

namespace CoreWeb.Crypto
{
    public class PresencePreAuthProvider : RSAProvider
    {
        public PresencePreAuthProvider(String pemBase64) : base(pemBase64)
        {

        }
    }
}
