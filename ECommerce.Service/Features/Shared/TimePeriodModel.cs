using Newtonsoft.Json;

namespace ECommerce.Service.Features.Shared
{
    public class TimePeriodModel
    {
        public DateOnly StartDate { get; set; } = DateOnly.MinValue;
        public DateOnly EndDate { get; set; } = DateOnly.MaxValue;
    }
}