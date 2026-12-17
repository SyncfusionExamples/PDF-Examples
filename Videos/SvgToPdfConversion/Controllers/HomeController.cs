using Microsoft.AspNetCore.Mvc;
using SvgToPdfConversion.Models;
using System.Diagnostics;
using Syncfusion.Pdf;
using Syncfusion.Drawing;
using Syncfusion.Pdf.Graphics;

namespace SvgToPdfConversion.Controllers
{
    public class HomeController : Controller
    {
        private readonly IWebHostEnvironment _environment;

        public HomeController(IWebHostEnvironment environment)
        {
            _environment = environment;
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult SvgToPdfConverter()
        {
            string svgPath = Path.Combine(_environment.WebRootPath, "data", "SvgToPdf.svg");
            SvgConverter converter = new SvgConverter();
            PdfTemplate svg = converter.Convert(svgPath);
            PdfDocument document = new PdfDocument();

            document.PageSettings.Margins.All = 0;
            document.PageSettings.Size = new SizeF(svg.Width, svg.Height);

            PdfPage page = document.Pages.Add();
            page.Graphics.DrawPdfTemplate(svg, new PointF(0, 0), new SizeF(svg.Width, svg.Height));

            MemoryStream stream = new MemoryStream();
            document.Save(stream);
            stream.Position = 0;
            document.Close(true);

            FileStreamResult fileStream = new FileStreamResult(stream, "application/pdf");
            fileStream.FileDownloadName = "Output.pdf";
            return fileStream;
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
