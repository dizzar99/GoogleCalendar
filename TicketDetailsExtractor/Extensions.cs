namespace TicketDetailsExtractor
{
	public static class Extensions
	{
		public static async Task<byte[]> ToArray(this IFormFile form)
		{
			using var memoryStream = new MemoryStream();
			await form.CopyToAsync(memoryStream);

			return memoryStream.ToArray();
		}
	}
}
