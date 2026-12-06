using System;
using System.IO;

namespace GroupDocs.Annotation.Examples.CSharp.AdvancedUsage.Loading
{
    using GroupDocs.Annotation;
    using GroupDocs.Annotation.Options;
    using GroupDocs.Annotation.Models;
    using GroupDocs.Annotation.Models.AnnotationModels;

    /// <summary>
    /// This example demonstrates opening a document of a known type: file type detection is skipped.
    /// </summary>
    class LoadDocumentWithFileType
    {
        public static void Run()
        {
            Console.WriteLine("\n--------------------------------------------------------------------------------------------------");
            Console.WriteLine("[Example Advanced Usage] # LoadDocumentWithFileType : opening a document as the specified file type");

            string outputPath = Path.Combine(Constants.GetOutputDirectoryPath(), "LoadDocumentWithFileType-result" + Path.GetExtension(Constants.INPUT_DOCX));

            LoadOptions loadOptions = new LoadOptions(FileType.Docx);
            using (Stream stream = File.OpenRead(Constants.INPUT_DOCX))
            using (Annotator annotator = new Annotator(stream, loadOptions))
            {
                AreaAnnotation area = new AreaAnnotation()
                {
                    Box = new Rectangle(100, 100, 100, 100),
                    BackgroundColor = 65535,
                };
                annotator.Add(area);
                annotator.Save(outputPath);
            }
            Console.WriteLine($"\nDocument saved successfully.\nCheck output in {outputPath}.");
        }
    }
}
