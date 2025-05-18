using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Legendas
{
    public class SubtitleItem
    {
        public int Index { get; set; }
        public string Text { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string Duration => (EndTime - StartTime).ToString(@"hh\:mm\:ss");

        public SubtitleItem(int index)
        {
            Index = index;
            Text = "";
            StartTime = TimeSpan.Zero;
            EndTime = TimeSpan.Zero;
        }
        public SubtitleItem(int index, string text, TimeSpan startTime, TimeSpan endTime)
        {
            Index = index;
            Text = text;
            StartTime = startTime;
            EndTime = endTime;
        }

    }
}
