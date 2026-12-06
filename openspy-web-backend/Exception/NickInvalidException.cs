namespace CoreWeb.Exception
{
    public class NickInvalidException : IApplicationException
    {
        public NickInvalidException() : base("profile", "NickInvalid")
        {
        }
    }
}
