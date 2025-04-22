using System.Collections.ObjectModel;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Legendas
{
    /// <summary>
    /// Interaction logic for FirsdtWindow.xaml
    /// </summary>
    public partial class FirstWindow : Window
    {
        public FirstWindow()
        {
            InitializeComponent();

            this.cbbFileFilter.IsEditable = true;

            this.LoadDrives();
            // Load last saved settings
            var lastFile = DynamicSettings.Current.GetSetting<string>("LastFile");
            if(lastFile != null)
            {
                var fileInfo = new FileInfo(lastFile);
                if(fileInfo.Exists)
                {
                    var dirs = fileInfo.FullName.Split(Path.DirectorySeparatorChar);
                    foreach (var item in dirs)
                    {
                        if (Directory.Exists(item))
                        {
                            // if is a folder, expand the treenode


                        }
                    }

                }
            }



        }

        private void LoadDrives()
        {
            // Get the drives
            DriveInfo[] drives = DriveInfo.GetDrives();
            foreach (var drive in drives)
            {
                var driveItem = new ObjectModel { ItemPath = drive.Name, ItemName = drive.VolumeLabel, Icon = "", ItemType = ItemType.Drive };
                driveItem.Children.Add(new ObjectModel { ItemPath = "Loading..." });
                tvwFolders.Items.Add(CreateTreeViewItem(driveItem));
            }
        }

        private void FolderItem_Expanded(object sender, RoutedEventArgs e)
        {
            var item = sender as TreeViewItem;
            if (item != null)
            {
                TreeViewItem nonNullItem = item as TreeViewItem;
                var model = nonNullItem.Tag as ObjectModel;
                if (model == null || model.Children.Count != 1 || model.Children[0].ItemPath != "Loading...")
                    return;
                LoadFoldersAndFiles(nonNullItem);
            }
        }

        private void LoadFoldersAndFiles(TreeViewItem item)
        {
            this.Cursor = Cursors.Wait;
            var model = item?.Tag as ObjectModel;
            if (model != null)
            {
                model.Children.Clear();
                item?.Items.Clear();

                DirectoryInfo directory = new DirectoryInfo(model.ItemPath);
                try
                {
                    foreach (var subDirectory in directory.GetDirectories())
                    {
                        if (subDirectory.Attributes.HasFlag(FileAttributes.Hidden))
                            continue;
                        var subItem = new ObjectModel { ItemPath = subDirectory.FullName, ItemName = subDirectory.Name, Icon = "", ItemType = ItemType.Folder };
                        model.Children.Add(subItem);
                        subItem.Children.Add(new ObjectModel { ItemPath = "Loading..." });
                        item?.Items.Add(CreateTreeViewItem(subItem));
                    }
                    foreach (var file in directory.GetFiles())
                    {
                        if (file.Attributes.HasFlag(FileAttributes.Hidden))
                            continue;
                        var fileItem = new ObjectModel { ItemPath = file.FullName, ItemName = file.Name, Icon = "", ItemType = ItemType.File };
                        model.Children.Add(fileItem);
                        item?.Items.Add(CreateTreeViewItem(fileItem));
                    }
                }
                catch (UnauthorizedAccessException) { }
            }
            this.Cursor = Cursors.Arrow;
        }

        private TreeViewItem CreateTreeViewItem(ObjectModel model)
        {
            var stackPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal
            };
            stackPanel.Margin = new Thickness(3, 1, 3, 1);

            var image = new System.Windows.Controls.Image
            {
                Source = GetFileIcon(model.ItemPath),
                Width = 16,
                Height = 16,
                Margin = new Thickness(0, 0, 5, 0)
            };
            var textBlock = new TextBlock
            {
                Text = model.ItemName,
                VerticalAlignment = VerticalAlignment.Center
            };

            stackPanel.Children.Add(image);
            stackPanel.Children.Add(textBlock);

            var treeViewItem = new TreeViewItem
            {
                Header = stackPanel,
                Tag = model,
            };
            foreach (var child in model.Children)
            {
                treeViewItem.Items.Add(CreateTreeViewItem(child));
            }
            treeViewItem.Expanded += FolderItem_Expanded;
            treeViewItem.Selected += TreeViewItem_Selected;
            return treeViewItem;
        }

        private ImageSource? GetFileIcon(string filePath)
        {
            Icon? icon = IconExtractor.GetFileIcon(filePath);
            if (icon != null)
            {
                return Imaging.CreateBitmapSourceFromHIcon(
                    icon.Handle,
                    Int32Rect.Empty,
                    BitmapSizeOptions.FromEmptyOptions());
            }
            return null;
        }

        private void TreeViewItem_Selected(object sender, RoutedEventArgs e)
        {
            var selectedItem = sender as TreeViewItem;
            if (selectedItem != null)
            {
                var selectedModel = selectedItem.Tag as ObjectModel;
                if (selectedModel != null)
                {
                    // Handle the selection
                    if (!string.IsNullOrEmpty(selectedModel.ItemPath) && selectedModel.ItemType == ItemType.File)
                    {
                        // Open the file or folder
                        //ProcessFile(selectedModel);
                    }
                    e.Handled = true;
                }
            }
        }

        private void ProcessFile(ObjectModel fileObject)
        {
            if (fileObject.ItemType == ItemType.File)
            {
                if(SharedTools.IsMovieFile(fileObject.ItemPath))
                {
                    // Open the movie file
                    //mediaElement.Source = new Uri(fileObject.ItemPath, UriKind.Absolute);
                    //mediaElement.Play();
                }
                else if (SharedTools.IsSubtitleFile(fileObject.ItemPath))
                {
                    // Open the subtitle file
                }
                else
                {
                    // Handle other file types if needed
                }

            }
            else if (fileObject.ItemType == ItemType.Folder)
            {
               
            }
        }

        private ObjectModel? GetSelectedFile()
        {
            var selectedItem = tvwFolders.SelectedItem as TreeViewItem;
            if (selectedItem != null)
            {
                var selectedModel = selectedItem.Tag as ObjectModel;
                if (selectedModel != null)
                {
                    // Handle the selection
                    if (!string.IsNullOrEmpty(selectedModel.ItemPath) && selectedModel.ItemType == ItemType.File)
                    {
                        // Open the file or folder
                        //ProcessFile(selectedModel);
                        return selectedModel;
                    }
                }
            }
            return null;
        }

        private void OpenSecondWindow(ObjectModel? fileObj)
        {
            if (fileObj != null)
            {
                string message = fileObj.ItemPath;
                ProcessingUnit pu = new(fileObj);
                pu.Owner = this;
                pu.Show();
            }
        }

        private void btnOpenProcess_Click(object sender, RoutedEventArgs e)
        {
            //Get the selected object in the treeview
            var selected = GetSelectedFile();
            if (selected != null)
            {
                OpenSecondWindow(selected);
                DynamicSettings.Current.SetSetting<string>("LastFile", selected.ItemPath);
            }
        }
    }




    public class ObjectModel
    {
        public string ItemName { get; set; } = "";
        public string Icon { get; set; } = "";
        public string ItemPath { get; set; } = "";
        public ItemType ItemType { get; set; }
        public ObservableCollection<ObjectModel> Children { get; set; } = new ObservableCollection<ObjectModel>();
        override public string ToString()
        {
            return ItemName;
        }
    }

    public enum ItemType
    {
        Folder,
        File,
        Drive
    }
}
