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
using System.Windows.Shapes;

namespace Legendas
{
    /// <summary>
    /// Interaction logic for ProcessingUnit.xaml
    /// </summary>
    public partial class ProcessingUnit : Window
    {
        public ProcessingUnit(ObjectModel fileObject)
        {
            InitializeComponent();
            this.txtMessage.Text = fileObject.ItemPath;
        }
    }
}
