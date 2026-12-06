namespace CoreWeb.Exception
{
    public class CannotDeleteLastProfileException : IApplicationException
    {
        public CannotDeleteLastProfileException() : base("profile", "CannotDeleteLastProfile")
        {
        }
    }
}
