namespace PaymentProviders.Api.SumUp.Dto
{
	using System.Diagnostics;
	using Newtonsoft.Json;

	/// <summary>
	/// Product details associated with a transaction.
	/// </summary>
	[DebuggerDisplay("{Name} {Quantity} {TotalWithVat}")]
	public class Product
	{
		/// <summary>
		/// Name of the product from the merchant's catalog.
		/// </summary>
		[JsonProperty("name")]
		public string? Name { get; set; }

		/// <summary>
		/// Price of the product without VAT.
		/// </summary>
		[JsonProperty("price")]
		public double Price { get; set; }

		/// <summary>
		/// Price of a single product item with VAT.
		/// </summary>
		[JsonProperty("price_with_vat")]
		public double PriceWithVat { get; set; }

		/// <summary>
		/// Number of product items for the purchase.
		/// </summary>
		[JsonProperty("quantity")]
		public int Quantity { get; set; }

		/// <summary>
		/// Amount of the VAT for a single product item (calculated as the product of price and vat_rate, i.e. single_vat_amount = price * vat_rate).
		/// </summary>
		[JsonProperty("single_vat_amount")]
		public double SingleVatAmount { get; set; }

		/// <summary>
		/// Total price of the product items without VAT (calculated as the product of price and quantity, i.e. total_price = price * quantity).
		/// </summary>
		[JsonProperty("total_price")]
		public double TotalPrice { get; set; }

		/// <summary>
		/// Total price of the product items including VAT (calculated as the product of price_with_vat and quantity, i.e. total_with_vat = price_with_vat * quantity).
		/// </summary>
		[JsonProperty("total_with_vat")]
		public double TotalWithVat { get; set; }

		/// <summary>
		/// Total VAT amount for the purchase (calculated as the product of single_vat_amount and quantity, i.e. vat_amount = single_vat_amount * quantity).
		/// </summary>
		[JsonProperty("vat_amount")]
		public double VatAmount { get; set; }

		/// <summary>
		/// VAT rate applicable to the product.
		/// </summary>
		[JsonProperty("vat_rate")]
		public double VatRate { get; set; }

		/// <summary>
		/// Product description.
		/// </summary>
		[JsonProperty("description")]
		public string? Description { get; set; }
	}
}