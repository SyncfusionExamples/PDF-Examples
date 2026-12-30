using Syncfusion.ImagePreProcessor;


namespace GetImageInformation
{
	class Program
	{
		static void Main(string[] args)
		{
			// Load the input image file.
			using (FileStream imageStream = new FileStream(Path.GetFullPath(@"Data\image.jpeg"), FileMode.Open, FileAccess.Read))
			{
				// Create a new instance of the ImagePreprocessor.
				ImagePreprocessor processor = new ImagePreprocessor();

				// Get the image information.
				ImageInfo info = processor.GetImageInfo(imageStream);

				// Display the detected format and dimensions.
				Console.WriteLine($"Format: {info.Format}");
				Console.WriteLine($"Dimensions: {info.Width} × {info.Height} pixels");
			}
		}
	}
}


