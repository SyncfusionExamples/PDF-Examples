using Syncfusion.ImagePreProcessor;

namespace RedactImage
{
	class Program
	{
		static void Main(string[] args)
		{
			// Load the input image file.
			using (FileStream docStream = new FileStream(Path.GetFullPath(@"Data\image.png"), FileMode.Open, FileAccess.Read))
			{
				// Create a new instance of the ImagePreprocessor.
				ImagePreprocessor processor = new ImagePreprocessor();

				// Configure the redaction options.
				ImageProcessingOptions options = new ImageProcessingOptions
				{
					Redaction = new ImageRedactionOptions
					{
						Rectangles = new System.Drawing.Rectangle[]
						{
							new System.Drawing.Rectangle(120, 80, 300, 40),
							new System.Drawing.Rectangle(120, 200, 300, 40)
						},
						Mode = ImageRedactionMode.Solid
					}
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