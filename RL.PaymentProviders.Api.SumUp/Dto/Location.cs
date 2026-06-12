namespace RL.PaymentProviders.Api.SumUp.Dto
{
	using System.Diagnostics;
	using Newtonsoft.Json;

	[DebuggerDisplay("[{Lat}, {Lon}]")]
	public class Location
	{
		/// <summary>
		/// Indication of the precision of the geographical position received from the payment terminal.
		/// </summary>
		[JsonProperty("horizontal_accuracy")]
		public double HorizontalAccuracy { get; set; }

		/// <summary>
		/// Possible values: less or equal 90
		/// Latitude value from the coordinates of the payment location (as received from the payment terminal reader).
		/// </summary>
		[JsonProperty("lat")]
		public double Lat { get; set; }

		/// <summary>
		/// Possible values: less or equal 180
		/// Longitude value from the coordinates of the payment location (as received from the payment terminal reader).
		/// </summary>
		[JsonProperty("lon")]
		public int Lon { get; set; }
	}
}