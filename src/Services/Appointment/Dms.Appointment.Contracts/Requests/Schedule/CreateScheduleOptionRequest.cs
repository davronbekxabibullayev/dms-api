using Dms.Common.Utils;
using System.ComponentModel;
using System.Text.Json.Serialization;

namespace Dms.Appointment.Contracts.Requests.Schedule
{
        
    public record CreateScheduleOptionRequest
    {
        [JsonConverter(typeof(TimeSpanConverterr))]
        public TimeSpan BeginTime { get; set; }
        [JsonConverter(typeof(TimeSpanConverterr))]
        public TimeSpan EndTime { get; set; }
        public DayOfWeek[] WeekDays { get; set; }
    }
        
        
     //   ( TimeSpan BeginTime,
     //TimeSpan EndTime ,
     //DayOfWeek[] WeekDays);
}
