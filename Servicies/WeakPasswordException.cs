namespace Servicies
{
    // Thrown when a user is registered or updated with a password whose score is below UserService.MinPasswordScore.
    public class WeakPasswordException : Exception
    {
        public WeakPasswordException() : base("the password is too weak")
        {
        }
    }
}
