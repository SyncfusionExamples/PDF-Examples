using Syncfusion.ImagePreProcessor;

namespace CropImageToCircle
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

				// Crop the image to a circle. Other shapes: Hexagon, Triangle, Pentagon, Octagon, Star5, and more.
				ImageProcessingOptions options = new ImageProcessingOptions();
				options.Crop = new ImageCropOptions { Preset = ImageCropPreset.Circle };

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
