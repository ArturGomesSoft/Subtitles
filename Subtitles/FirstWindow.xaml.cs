using Syncfusion.Windows.Shared;
using System.Collections.ObjectModel;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Xml;

namespace Legendas
{
    /// <summary>
    /// Interaction logic for FirsdtWindow.xaml
    /// </summary>
    public partial class FirstWindow : Window
    {
        public FirstWindow()
        {
           //Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("Ngo9BigBOggjHTQxAR8/V1NNaF5cWWNCf1FpRmJGdld5fUVHYVZUTXxaS00DNHVRdkdmWXpecnVTQ2RcVUB/WUdWYUA=");

            InitializeComponent();

            this.LoadDrives();
            // Load last saved settings
            var lastFile = DynamicSettings.Current.GetSetting<string>("LastFile");
            if (lastFile != null)
            {
                var fileInfo = new FileInfo(lastFile);
                SelectedPathAndFile(lastFile);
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

        private void SelectedPathAndFile(string filePath)
        {
            if (File.Exists(filePath))
            {
                var fileInfo = new FileInfo(filePath);
                var dirInfo = fileInfo.Directory;
                if (dirInfo != null)
                {
                    string s = dirInfo.FullName;
                    if (!s.EndsWith(Path.DirectorySeparatorChar.ToString()))
                    {
                        s += Path.DirectorySeparatorChar;
                    }
                    List<string> dirs = new List<string>();
                    for (int i = 0; i < s.Length; i++)
                    {
                        if (s[i] == Path.DirectorySeparatorChar)
                        {
                            dirs.Add(s.Substring(0, i + 1));
                        }
                    }

                    foreach (var item in dirs)
                    {
                        TreeViewItem? current = tvwFolders.SelectedItem as TreeViewItem;
                        var node = GetTreeViewItem(tvwFolders.SelectedValue as TreeViewItem, item);
                        if (node != null)
                        {
                            //FolderItem_Expanded(tvw, null);
                            //tvw.ExpandSubtree();
                            node.IsSelected = true;
                            node.IsExpanded = true;
                        }
                    }
                }
            }

        }

        private TreeViewItem? GetTreeViewItem(TreeViewItem? tvwItem, string path)
        {
            ItemCollection? items = null;
            if (tvwItem == null)
            {
                items = tvwFolders.Items;
            }
            else
            {
                items = tvwItem.Items;
            }
            foreach (TreeViewItem item in items)
            {
                var model = item.Tag as ObjectModel;
                if (model == null)
                    continue;
                var modelPath = model.ItemPath;
                if (IncludePathSeparator(modelPath).ToUpper() == IncludePathSeparator(path).ToUpper())
                {
                    return item;
                }
            }
            return null;
        }

        private string IncludePathSeparator(string path)
        {
            if (!string.IsNullOrEmpty(path))
            {
                if (!path.EndsWith(Path.DirectorySeparatorChar.ToString()))
                {
                    return path + Path.DirectorySeparatorChar;
                }
            }
            return path;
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
            treeViewItem.MouseDoubleClick += TreeViewItem_MouseDoubleClick;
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

        private void TreeViewItem_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var selectedItem = sender as TreeViewItem;
            if (selectedItem != null)
            {
                var selectedModel = selectedItem.Tag as ObjectModel;
                if (selectedModel != null)
                {
                    // Handle the double-click
                    if (!string.IsNullOrEmpty(selectedModel.ItemPath) && selectedModel.ItemType == ItemType.File && SharedTools.IsMovieFile(selectedModel.ItemPath))
                    {
                        this.OpenMovie(selectedModel);
                    }
                    e.Handled = true;
                }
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
                pu.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                pu.Show();
                DynamicSettings.Current.SetSetting<string>("LastFile", fileObj.ItemPath);
            }
        }

        private void btnOpenProcess_Click(object sender, RoutedEventArgs e)
        {
            //Get the selected object in the treeview
            var selected = GetSelectedFile();
            if (selected != null)
            {
                this.OpenMovie(selected);
            }
        }

        private void OpenMovie(ObjectModel model)
        {
            if (model != null && File.Exists(model.ItemPath) && SharedTools.IsMovieFile(model.ItemPath))
            {
                OpenSecondWindow(model);
                DynamicSettings.Current.SetSetting<string>("LastFile", model.ItemPath);
            }
        }

        override protected void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            // Save the last opened file path
            if (DynamicSettings.Current.IsDirty)
            {
                DynamicSettings.Current.SaveSettings();
            }
            base.OnClosing(e);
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
