using System.Text.Json.Serialization;

namespace CalendarEventCreator.Client.Application.ExternalServiceInterfaces.TicketDetails
{
	public class TicketDetailsDto
	{
		[JsonPropertyName("eventName")]
		public string EventName { get; set; }
		[JsonPropertyName("eventPlaceAddress")]
		public string EventPlaceAddress { get; set; }
		[JsonPropertyName("eventPlaceName")]
		public string EventPlaceName { get; set; }
		[JsonPropertyName("eventDateTime")]
		public DateTime EventDateTime { get; set; }
	}
}
