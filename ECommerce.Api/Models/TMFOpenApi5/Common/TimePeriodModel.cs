using Newtonsoft.Json;

namespace ECommerce.Api.Models.TMFOpenApi5.Common
{
    public class TimePeriodModel
    {
        [JsonProperty("startDateTime", NullValueHandling = NullValueHandling.Ignore)]
        public DateTime? StartDateTime { get; set; }

        [JsonProperty("endDateTime", NullValueHandling = NullValueHandling.Ignore)]
        public DateTime? EndDateTime { get; set; }
    }
}