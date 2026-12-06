namespace CoreWeb.Exception
{
    public class NoSuchUserException : IApplicationException
    {
        public NoSuchUserException() : base("common", "NoSuchUser")
        {
        }
    }
}
