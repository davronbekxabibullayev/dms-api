namespace Dms.Appointment.Api.Application.Exceptions
{
    public class ScheduleExistsRestrictionException : Exception
    {
        private const string _message = "Schedule Exists Restriction at This Time!";
        public ScheduleExistsRestrictionException()
            : base(_message)
        { }
        public ScheduleExistsRestrictionException(Exception innerException)
            : base(_message, innerException)
        { }
    }
}
