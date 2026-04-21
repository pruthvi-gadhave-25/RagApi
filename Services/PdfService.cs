using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;

namespace RagApi.Services
{
    public class PdfService
    {
        public string ExtractTextFromPdf(Stream  stream)
        {

            using var reader = new  PdfReader(stream);
            using var  pdf = new PdfDocument(reader);

            var text = "";
            for (int i = 1; i <= pdf.GetNumberOfPages(); i++)
            {
                text += PdfTextExtractor.GetTextFromPage(pdf.GetPage(i));
            }
            return text;           
        }
    }
}
