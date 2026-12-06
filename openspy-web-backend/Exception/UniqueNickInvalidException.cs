namespace CoreWeb.Exception
{
    public class UniqueNickInvalidException : IApplicationException
    {
        public UniqueNickInvalidException() : base("profile", "UniqueNickInvalid")
        {
        }
    }
}
