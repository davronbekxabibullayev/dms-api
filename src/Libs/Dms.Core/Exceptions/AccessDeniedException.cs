namespace Dms.Core.Exceptions
{
    public class AccessDeniedException : ApplicationException
    {
        private const string DEFAULT_MESSAGE = "Access denied";

        public AccessDeniedException()
            : this(DEFAULT_MESSAGE)
        {
        }

        public AccessDeniedException(string message)
            : base(message)
        {
        }
    }
}
