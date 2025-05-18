using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Legendas
{
    public class Subtitles
    {
        private string _fileName = string.Empty;
        const string indexMask = "000000";
        public Subtitles() { }
        public Subtitles(string fileName) : this()
        {
            _fileName = fileName;
            if (File.Exists(_fileName))
            {
                LoadSubtitles();
            }
        }
        public string FileName => _fileName;
        public bool IsEmpty => string.IsNullOrEmpty(_fileName) || !File.Exists(_fileName);
        public ObservableCollection<SubtitleItem> Items { get; set; } = new();

        public string IndexMask => indexMask;

        private void LoadSubtitles()
        {
            if (IsEmpty)
                return;
            try
            {

                using (StreamReader reader = new StreamReader(_fileName))
                {
                    SubtitleItem? item = null;
                    string? line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        // Get the line which should be the index
                        if (line.Trim().Length > 0)
                        {
                            if (item == null && int.TryParse(line.Trim(), out int index))
                            {
                                // Create a new subtitle item
                                item = new(index);
                            }
                            else if (item != null)
                            {
                                // Check if it is the durantion of the subtitle
                                string[] parts = line.Split(new[] { " --> " }, StringSplitOptions.None);
                                if (parts.Length > 0 && parts.Length == 2)
                                {
                                    // It should be of the format 00:00:00,000 --> 00:00:00,000
                                    TimeSpan startTime = TimeSpan.Parse(parts[0]);
                                    TimeSpan endTime = TimeSpan.Parse(parts[1]);
                                    item.StartTime = startTime;
                                    item.EndTime = endTime;
                                }
                                else
                                {
                                    // It should be a text part
                                    if (string.IsNullOrEmpty(item.Text))
                                    {
                                        item.Text = line.Trim();
                                    }
                                    else
                                    {
                                        item.Text += Environment.NewLine + line.Trim();
                                    }
                                }
                            }
                        }
                        else
                        {
                            // If the line is empty, it means we have reached the end of the current subtitle item
                            if (item != null)
                            {
                                Items.Add(item);
                                item = null;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading subtitles: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public string GetSubtitleString(bool forProcessing)
        {
            string result = string.Empty;

            StringBuilder sb = new StringBuilder();

            foreach (var item in Items)
            {
                string sIndex = item.Index.ToString();
                if (forProcessing)
                    sIndex = item.Index.ToString(indexMask);

                sb.AppendLine(sIndex);
                sb.AppendLine(item.StartTime.ToString(@"hh\:mm\:ss\,fff") + " --> " + item.EndTime.ToString(@"hh\:mm\:ss\,fff"));
                string sLines = string.Empty;
                foreach (var line in item.Text)
                {
                    sLines += line + Environment.NewLine;
                }
                sb.AppendLine(sLines);
                sb.AppendLine();
            }
            result = sb.ToString();
            return result;
        }
    }
}
