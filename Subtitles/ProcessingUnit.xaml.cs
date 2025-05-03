using Syncfusion.SfSkinManager;
using Syncfusion.Windows.Shared;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace Legendas
{
    /// <summary>
    /// Interaction logic for ProcessingUnit.xaml
    /// </summary>
    public partial class ProcessingUnit : Window
    {
        private ObjectModel fileObject;
        private DispatcherTimer timer = new DispatcherTimer();
        private bool isDragging = false;

        public ProcessingUnit(ObjectModel fileObject)
        {
            InitializeComponent();
            ArgumentNullException.ThrowIfNull(fileObject);
            this.fileObject = fileObject;
            InitializeControls();
        }

        private void InitializeControls()
        {
            this.txtMessage.Text = "Movie: " + fileObject.ItemPath + "\n";
            this.txtMessage.Text += "Subtitles: " + SharedTools.GetSubstitleFromMovieName(fileObject.ItemPath);

            this.mediaElement.Source = new Uri(fileObject.ItemPath, UriKind.RelativeOrAbsolute);
            this.mediaElement.Play();
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(10); // 500
            timer.Tick += Timer_Tick!;
            timer.Start();
        }

        private void mediaElement_MediaOpened(object sender, RoutedEventArgs e)
        {
            if (mediaElement.NaturalDuration.HasTimeSpan)
            {
                sfRange.Maximum = mediaElement.NaturalDuration.TimeSpan.TotalSeconds;
            }
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (!isDragging && mediaElement.NaturalDuration.HasTimeSpan)
            {
                // Force the UI to refresh the binding
                var bindingExpression = lblCurrentTime.GetBindingExpression(ContentProperty);
                bindingExpression?.UpdateTarget();

                var bindingExpression1 = txtTime.GetBindingExpression(ContentProperty);
                bindingExpression1?.UpdateTarget();
            }
        }

      
    }

}
