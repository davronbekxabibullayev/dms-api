namespace Dms.Core.Exceptions
{
    public class DublicationException : ApplicationException
    {
        private const string DEFAULT_MESSAGE = "Already exist";

        public DublicationException()
           : base(DEFAULT_MESSAGE) { }

        public DublicationException(string message)
            : base(message + " " + DEFAULT_MESSAGE) { }

        public DublicationException(Exception innerException)
            : base(DEFAULT_MESSAGE, innerException) { }
    }
}
