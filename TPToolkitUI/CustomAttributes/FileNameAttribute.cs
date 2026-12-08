using System.ComponentModel.DataAnnotations;
using System.IO;

namespace TPToolkitUI.CustomAttributes
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public class FileNameAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value is null) // Use Required attribute instead
                return true;

            if (value is not string fileName)
                return false;

            if (string.IsNullOrWhiteSpace(fileName))
                return false;

            if (fileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                return false;

            if (fileName.Contains(Path.DirectorySeparatorChar) || fileName.Contains(Path.AltDirectorySeparatorChar))
                return false;

            return true;
        }
    }
}
