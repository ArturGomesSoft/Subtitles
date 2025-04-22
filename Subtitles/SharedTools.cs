using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Legendas
{
    public class SharedTools
    {
        private static readonly HashSet<string> MovieFileExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".mp4", ".mkv", ".avi", ".mov", ".wmv", ".flv", ".webm", ".mpeg", ".mpg", ".3gp", ".m4v"
        };

        private static readonly HashSet<string> SubtitleFileExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".srt"
        };

        public static bool IsMovieFile(string filePath)
        {
            string extension = System.IO.Path.GetExtension(filePath);
            return MovieFileExtensions.Contains(extension);
        }

        public static bool IsSubtitleFile(string filePath)
        {
            string extension = System.IO.Path.GetExtension(filePath);
            return SubtitleFileExtensions.Contains(extension);
        }


    }
}
