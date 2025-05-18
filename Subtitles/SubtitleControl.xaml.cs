using Subtitles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Subtitles
{
    /// <summary>
    /// Interaction logic for SubtitleControl.xaml
    /// </summary>
    public partial class SubtitleControl : UserControl
    {

        private SubtitleItem? _subtitle = null;

        public SubtitleControl()
        {
            InitializeComponent();
        }

        public SubtitleControl(SubtitleItem? subtitle)
        {
            InitializeComponent();
            this._subtitle = subtitle;
        }

        public SubtitleItem? Subtitle => _subtitle;

        public string IndexString => _subtitle?.Index.ToString() ?? "";

    }
}


