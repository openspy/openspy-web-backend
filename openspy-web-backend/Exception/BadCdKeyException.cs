namespace CoreWeb.Exception
{
    public class BadCdKeyException : IApplicationException
    {
        public BadCdKeyException() : base("cdkey", "BadKey")
        {
        }
    }
}
