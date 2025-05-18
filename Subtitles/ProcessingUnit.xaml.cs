using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace Legendas;

public partial class ProcessingUnit : Window
{
    private ObjectModel fileObject;
    private DispatcherTimer timer = new DispatcherTimer();
    private bool isDragging = false;

    private enum MediaStatus
    {
        Playing,
        Paused,
        Stopped
    }

    private MediaStatus mediaStatus = MediaStatus.Stopped;

    private Subtitles subtitles = new();

    public ProcessingUnit(ObjectModel fileObject)
    {
        InitializeComponent();
        ArgumentNullException.ThrowIfNull(fileObject);
        this.fileObject = fileObject;
        InitializeControls();
    }

    private void InitializeControls()
    {
        var subFile = SharedTools.GetSubstitleFromMovieName(fileObject.ItemPath);
        if (File.Exists(subFile))
        {
            subtitles = new Subtitles(subFile);
        }
        else
        {
            subtitles = new Subtitles();
        }
        ListBoxSubtitles.ItemsSource = subtitles.Items;

        this.mediaElement.Source = new Uri(fileObject.ItemPath, UriKind.RelativeOrAbsolute);
        this.mediaElement.Play();
        this.mediaStatus = MediaStatus.Playing;
        SetPlayImage(mediaStatus);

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

            //var bindingExpression1 = txtTime.GetBindingExpression(ContentProperty);
            //bindingExpression1?.UpdateTarget();

            // Force the UI to refresh the binding for the slider
            var bindingExpression2 = sfRange.GetBindingExpression(Syncfusion.Windows.Controls.Input.SfRangeSlider.ValueProperty);
            bindingExpression2?.UpdateTarget();

            this.ShowSubtitleOnScreen();
        }
    }

    private void btnPlay_Click(object sender, RoutedEventArgs e)
    {
        if (mediaStatus != MediaStatus.Playing)
        {
            mediaElement.Play();
            mediaStatus = MediaStatus.Playing;
        }
        else
        {
            mediaElement.Pause();
            mediaStatus = MediaStatus.Paused;
        }
        SetPlayImage(mediaStatus);
    }

    private void SetPlayImage(MediaStatus status)
    {
        Uri? imageUri = null;
        if (status == MediaStatus.Playing)
        {
            imageUri = new Uri("Images/Pause2d.png", UriKind.Relative);
        }
        else
        {
            imageUri = new Uri("Images/Play2d.png", UriKind.Relative);
        }
        if (imageUri != null)
        {
            var playImage = new BitmapImage(imageUri);
            btnPlayImage.Source = playImage;
        }
    }

    private void btnStop_Click(object sender, RoutedEventArgs e)
    {
        mediaElement.Stop();
        mediaStatus = MediaStatus.Stopped;
        SetPlayImage(mediaStatus);
    }

    private void btnBack_Click(object sender, RoutedEventArgs e)
    {
        if (sender == btnBack)
        {
            mediaElement.Position -= TimeSpan.FromSeconds(10);
        }
        else if (sender == btnForward)
        {
            mediaElement.Position += TimeSpan.FromSeconds(10);
        }
    }

    private void ShowSubtitleOnScreen()
    {
        var currentSubtitle = this.GetCurrentSubtitle();
        if (currentSubtitle != null)
        {
            // Update the TextBlock with the subtitle text
            txbSubtitle.Text = string.Join(Environment.NewLine, currentSubtitle.Text);
        }
        else
        {
            // Clear the TextBlock if no subtitle is found
            txbSubtitle.Text = string.Empty;
        }
    }

    private SubtitleItem? GetCurrentSubtitle()
    {
        SubtitleItem? currentSubtitle = null;
        if (mediaElement.NaturalDuration.HasTimeSpan)
        {
            // Get current time
            TimeSpan currentPosition = mediaElement.Position;
            // Find the subtitle for the current position
            currentSubtitle = subtitles.Items.FirstOrDefault(sub => currentPosition >= sub.StartTime && currentPosition <= sub.EndTime);
        }
        return currentSubtitle;
    }

    private SubtitleItem? GetSubtitleFromTime(TimeSpan time)
    {
        SubtitleItem? subtitleItem = null;

        int index = 0;
        while (index < subtitles.Items.Count)
        {
            subtitleItem = subtitles.Items[index];
            if (subtitleItem.StartTime > time)
            {
                if (index > 0)
                    subtitleItem = subtitles.Items[index - 1];
                else
                    subtitleItem = subtitles.Items[index];
                break;
            }
            index++;
            if(index >= subtitles.Items.Count)
            {
                subtitleItem = subtitles.Items[index - 1];
                break;
            }
        }
        return subtitleItem;
    }


    private void btnGoto_Click(object sender, RoutedEventArgs e)
    {
        if (mediaElement.NaturalDuration.HasTimeSpan)
        {
            TimeSpan currentPosition = mediaElement.Position;
            var currentSubtitle = this.GetSubtitleFromTime(currentPosition);
            if (currentSubtitle != null)
            {
                //var idx = txtSubtitles.Text.IndexOf(currentSubtitle.Index.ToString(subtitles.IndexMask));
                //if (idx > 0)
                //{
                //    var line = txtSubtitles.GetLineIndexFromCharacterIndex(idx);
                //    txtSubtitles.ScrollToLine(line);
                //}
            }
        }

    }

}



