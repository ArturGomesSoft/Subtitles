using Syncfusion.SfSkinManager;
using Syncfusion.Windows.Shared;
using Syncfusion.XlsIO;
using Syncfusion.XlsIO.FormatParser.FormatTokens;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using System.Xml.Serialization;
using Subtitles;
using static System.Net.Mime.MediaTypeNames;
using System.Text;
using Syncfusion.PivotAnalysis.Base;

namespace Legendas;

/// <summary>
/// Interaction logic for ProcessingUnit.xaml
/// </summary>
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
            this.txtSubtitles.Text = subtitles.GetSubtitleString(true);

            //stkSubtitles.BeginInit();
            //foreach (var item in subtitles.Items)
            //{
            //    var sub = new SubtitleControl(item);
            //    stkSubtitles.Children.Add(sub); 
            //}
            //stkSubtitles.EndInit();
        }
        else
        {
            //this.txtMessage.Text += "Subtitle: Not found\n";
            subtitles = new Subtitles();
            this.txtSubtitles.Text = "";
        }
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
                var idx = txtSubtitles.Text.IndexOf(currentSubtitle.Index.ToString(subtitles.IndexMask));
                if (idx > 0)
                {
                    var line = txtSubtitles.GetLineIndexFromCharacterIndex(idx);
                    txtSubtitles.ScrollToLine(line);
                }
            }
        }

    }

}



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
    public List<SubtitleItem> Items { get; set; } = new List<SubtitleItem>();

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
                                item.Text.Add(line.Trim());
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

public class SubtitleItem
{
    public int Index { get; set; }
    public List<string> Text { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }

    public SubtitleItem(int index)
    {
        Index = index;
        Text = new();
        StartTime = TimeSpan.Zero;
        EndTime = TimeSpan.Zero;
    }
    public SubtitleItem(int index, string text, TimeSpan startTime, TimeSpan endTime)
    {
        Index = index;
        Text = [text];
        StartTime = startTime;
        EndTime = endTime;
    }

}

