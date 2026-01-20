namespace Dms.Core.Exceptions
{
    public class AlreadyExistException : ApplicationException
    {
        private const string DEFAULT_MESSAGE = "Object Already Exist!";

        public AlreadyExistException()
            : this(DEFAULT_MESSAGE)
        {
        }

        public AlreadyExistException(string message)
            : base($"{message} Already Exist!")
        {
        }

        public AlreadyExistException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        public AlreadyExistException(string name, object key)
            : base($"Entity \"{name}\" ({key}) was already Existed!")
        {
        }
    }
}
