using Dms.Common.Utils;
using System.Text.Json.Serialization;

namespace Dms.Appointment.Contracts.Requests.Schedule
{
    public record CreateScheduleRestrictionRequest
    {
        public Guid RestrictionReasonId { get; set; }
        [JsonConverter(typeof(DateTimeOffsetConverter))]
        public DateTimeOffset From { get; set; }

        [JsonConverter(typeof(DateTimeOffsetConverter))]
        public DateTimeOffset To { get; set; }
    }
       
     //   (
     //Guid RestrictionReasonId,

     //DateTimeOffset From,
     //DateTimeOffset To
     //);
}
