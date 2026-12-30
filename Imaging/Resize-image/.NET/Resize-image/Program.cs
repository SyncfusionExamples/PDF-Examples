using Syncfusion.ImagePreProcessor;


namespace ResizeImage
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

				// Set the target size in points and maintain the aspect ratio.
				ImageProcessingOptions options = new ImageProcessingOptions();
				options.Resize = new ImageResizeOptions { Width = 800, Height = 600, MaintainAspectRatio = true };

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