using System.Text;
using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.PageSegmenter;
using UglyToad.PdfPig.DocumentLayoutAnalysis.WordExtractor;

namespace TicketDetailsExtractor.ExternalServices
{
	public static class PdfContentTextExtractor
	{
		public static Task<string> ExtractTextAsync(Stream pdfStream)
		{
			var textBuilder = new StringBuilder();

			using (var pdfDocument = PdfDocument.Open(pdfStream))
			{
				foreach (var page in pdfDocument.GetPages())
				{
					var letters = page.Letters;
					var words = NearestNeighbourWordExtractor.Instance.GetWords(letters);
					var textBlocks = DocstrumBoundingBoxes.Instance.GetBlocks(words);
					var pageText = string.Join(Environment.NewLine + Environment.NewLine,
						textBlocks.Select(t => t.Text.ReplaceLineEndings(" ")));
					textBuilder.Append(pageText);
				}
			}

			var result = textBuilder.ToString();

			return Task.FromResult(result);
		}
	}
}
