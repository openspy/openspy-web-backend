namespace CoreWeb.Exception
{
    public class CdKeyInUseException : IApplicationException
    {
        public CdKeyInUseException() : base("cdkey", "InUse")
        {
        }
    }
}
