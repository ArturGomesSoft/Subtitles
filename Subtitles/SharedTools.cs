using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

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

        public static string GetSubstitleFromMovieName(string filePath)
        {
            string fileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(filePath);
            string? dir = System.IO.Path.GetDirectoryName(filePath);
            if (dir != null)
            {
                string subtitleFilePath = System.IO.Path.Combine(dir, fileNameWithoutExtension + ".srt");
                return subtitleFilePath;
            }
            return string.Empty;
        }
    }

    public class SecondsToTimeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is double seconds)
            {
                TimeSpan time = TimeSpan.FromSeconds(seconds);
                return time.ToString(@"hh\:mm\:ss");
            }
            return "00:00:00";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Not needed for display-only
            throw new NotImplementedException();
        }
    }

    public class TimeSpanToDoubleConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is TimeSpan timeSpan)
            {
                return timeSpan.TotalSeconds;
            }
            return 0.0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is double totalSeconds)
            {
                return TimeSpan.FromSeconds(totalSeconds);
            }
            return TimeSpan.Zero;
        }
    }

    public class TimeSpanToTimeStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is TimeSpan timeSpan)
            {
                // Format the TimeSpan as "hh:mm:ss"
                return timeSpan.ToString(@"hh\:mm\:ss\,fff");
            }
            return "00:00:00"; // Default value if input is invalid
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // ConvertBack is not needed for one-way bindings
            throw new NotImplementedException();
        }
    }

    public class IntToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int toConvert)
            {
                return toConvert.ToString();
            }
            return "--";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Not needed for display-only
            throw new NotImplementedException();
        }
    }

}
