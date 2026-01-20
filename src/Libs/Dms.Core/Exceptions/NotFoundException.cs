namespace Dms.Core.Exceptions
{
    public class NotFoundException : ApplicationException
    {
        private const string DEFAULT_MESSAGE = "Object not found";

        public NotFoundException()
            : this(DEFAULT_MESSAGE)
        {
        }

        public NotFoundException(string message)
            : base(message)
        {
        }

        public NotFoundException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        public NotFoundException(string name, object key)
            : base($"Entity \"{name}\" ({key}) was not found.")
        {
        }
    }
}
