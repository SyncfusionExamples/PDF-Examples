using Syncfusion.ImagePreProcessor;

namespace RecolorImage
{
	class Program
	{
		static void Main(string[] args)
		{
			// Load the input image file.
			using (FileStream docStream = new FileStream(Path.GetFullPath(@"Data\Image.jpeg"), FileMode.Open, FileAccess.Read))
			{
				// Create a new instance of the ImagePreprocessor.
				ImagePreprocessor processor = new ImagePreprocessor();

				// Apply the sepia color effect. Other effects: Grayscale, BlackAndWhite, Washout, TintBlue, Invert, and more.
				ImageProcessingOptions options = new ImageProcessingOptions();
				options.Color = new ImageColorOptions { RecolorEffect = ImageRecolorEffect.Sepia };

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