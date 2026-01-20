using Dms.Appointment.Contracts.Models;
using Dms.Common.Utils;
using System.Text.Json.Serialization;

namespace Dms.Appointment.Contracts.Requests.Schedule
{
    public class CreateScheduleRequest
    {
        public int Duration { get; set; }
        public Guid OwnerId { get; set; }
        public bool IsActive { get; set; }

        [JsonConverter(typeof(DateTimeOffsetConverter))]
        public DateTimeOffset To { get; set; }

        [JsonConverter(typeof(DateTimeOffsetConverter))]
        public DateTimeOffset From { get; set; }
        public CreateScheduleOptionRequest[] ScheduleOptions { get; set; }
        public CreateScheduleRestrictionRequest[] ScheduleRestrictions { get; set; }
    }
        //(
        //int Duration,
        //Guid OwnerId,
        //bool IsActive,
        //DateTimeOffset To,
        //DateTimeOffset From,
        //CreateScheduleOptionRequest[] ScheduleOptions,
        //CreateScheduleRestrictionRequest[] ScheduleRestrictions);    
}
