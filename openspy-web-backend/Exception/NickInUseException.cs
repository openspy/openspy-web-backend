namespace CoreWeb.Exception
{
    public class NickInUseException : IApplicationException
    {
        public NickInUseException() : base("profile", "NickInUse")
        {
        }
    }
}
