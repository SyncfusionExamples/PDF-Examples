using Syncfusion.Drawing;
using Syncfusion.Pdf;
using Syncfusion.Pdf.Graphics;

//Create a new PDF document.
PdfDocument document = new PdfDocument();

//Add a page to the document.
PdfPage page = document.Pages.Add();
PdfGraphics graphics = page.Graphics;
SizeF pageSize = page.GetClientSize();

//Set the fonts and draw the title.
PdfFont titleFont = new PdfStandardFont(PdfFontFamily.Helvetica, 22, PdfFontStyle.Bold);
PdfFont labelFont = new PdfStandardFont(PdfFontFamily.Helvetica, 12, PdfFontStyle.Bold);
PdfFont font = new PdfStandardFont(PdfFontFamily.TimesRoman, 12);
graphics.DrawString("HTML Text Alignment", titleFont, PdfBrushes.DarkBlue, new PointF(0, 0));

//Simple HTML content.
string htmlText = "<p>It is a long established fact that a reader will be distracted by the readable content of a page when looking at its layout. The point of using Lorem Ipsum is that it has a more-or-less normal distribution of letters, as opposed to using 'Content here, content here', making it look like readable English. Many desktop publishing packages and web page editors now use Lorem Ipsum as their default model text, and a search for 'lorem ipsum' will uncover many web sites still in their infancy. Various versions have evolved over the years, sometimes by accident, sometimes on purpose (injected humour and the like).</p>";

//Format layout.
PdfLayoutFormat format = new PdfLayoutFormat();
format.Layout = PdfLayoutType.OnePage;
format.Break = PdfLayoutBreakType.FitPage;

//Draw the same HTML text with each alignment.
TextAlign[] alignments = { TextAlign.Left, TextAlign.Right, TextAlign.Center, TextAlign.Justify };
const float sectionsTop = 42;
float sectionHeight = (pageSize.Height - sectionsTop) / alignments.Length;
for (int i = 0; i < alignments.Length; i++)
{
    TextAlign alignment = alignments[i];
    float top = sectionsTop + i * sectionHeight;
    graphics.DrawString(alignment.ToString(), labelFont, PdfBrushes.DarkBlue, new PointF(0, top));

    PdfHTMLTextElement richTextElement = new PdfHTMLTextElement(htmlText, font, PdfBrushes.Black);
    richTextElement.TextAlign = alignment;
    richTextElement.Draw(page, new RectangleF(0, top + 22, pageSize.Width, sectionHeight - 30), format);
}

//Save the PDF document to a file stream.
string outputDirectory = Path.Combine(AppContext.BaseDirectory, "Output");
Directory.CreateDirectory(outputDirectory);
string outputPath = Path.Combine(outputDirectory, "Output.pdf");
using (FileStream outputFileStream = new FileStream(outputPath, FileMode.Create, FileAccess.ReadWrite))
{
    document.Save(outputFileStream);
}

//Close the document.
document.Close(true);
