using Syncfusion.ImagePreProcessor;

using System.Drawing;
namespace AddTextWatermark
{
	class Program
	{
		static void Main(string[] args)
		{
			// Load the input image file.
			using (FileStream docStream = new FileStream(Path.GetFullPath(@"Data\image.jpeg"), FileMode.Open, FileAccess.Read))
			{
				// Create a new instance of the ImagePreprocessor.
				ImagePreprocessor processor = new ImagePreprocessor();

				// Add a red "Confidential" text watermark at the bottom right, rotated and half transparent.
				ImageProcessingOptions options = new ImageProcessingOptions();
				options.Watermark = new WatermarkOptions
				{
					TextWatermark = new TextWatermarkOptions { Text = "Confidential", FontSize = 24, Color = Color.Red },
					Position = WatermarkPosition.BottomRight,
					Opacity = 0.5f,
					RotationAngle = -30,
					Margin = 10
				};

				// Process the image.
				using (Stream outputStream = processor.ProcessImage(docStream, options))
				{
					// Save the processed image.
					using (FileStream fileStream = new FileStream(Path.GetFullPath(@"Output\Output.jpeg"), FileMode.Create, FileAccess.Write))
					{
						outputStream.CopyTo(fileStream);
					}
				}
			}
		}
	}
}