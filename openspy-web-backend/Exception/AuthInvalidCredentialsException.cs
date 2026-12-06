namespace CoreWeb.Exception
{
    public class AuthInvalidCredentialsException : IApplicationException
    {
        public AuthInvalidCredentialsException() : base("auth", "InvalidCredentials")
        {
        }
    }
}
