using Syncfusion.ImagePreProcessor;


namespace AddImageWatermark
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

				// Load the logo image.
				using (FileStream logoStream = new FileStream(Path.GetFullPath(@"Data\logo.png"), FileMode.Open, FileAccess.Read))
				{
					// Place a logo at the top left, 70% opaque.
					ImageProcessingOptions options = new ImageProcessingOptions();
					options.Watermark = new WatermarkOptions
					{
						ImageStream = logoStream,
						Position = WatermarkPosition.TopLeft,
						Opacity = 0.7f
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
}
