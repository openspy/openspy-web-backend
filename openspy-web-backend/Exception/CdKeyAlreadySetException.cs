namespace CoreWeb.Exception
{
    public class CdKeyAlreadySetException : IApplicationException
    {
        public CdKeyAlreadySetException() : base("cdkey", "AlreadySet")
        {
        }
    }
}
