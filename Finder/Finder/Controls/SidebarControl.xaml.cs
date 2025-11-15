using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.UI.Xaml.Controls;
using Windows.Storage;
using Microsoft.UI.Xaml;

namespace Finder.Controls
{
    /// <summary>
    /// サイドバーコントロールです。お気に入りフォルダーとフォルダーツリーを表示します。
    /// </summary>
    public sealed partial class SidebarControl : UserControl
    {
        /// <summary>
        /// フォルダーが選択されたときに発生するイベントです。
        /// </summary>
        public event EventHandler<string>? FolderSelected;

        /// <summary>
        /// SidebarControlクラスの新しいインスタンスを初期化します。
        /// </summary>
        public SidebarControl()
        {
            InitializeComponent();
            Loaded += SidebarControl_Loaded;
        }

        /// <summary>
        /// コントロールがロードされたときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="e">イベントデータ。</param>
        private async void SidebarControl_Loaded(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            await LoadFavoritesAsync();
            await LoadFolderTreeAsync();
        }

        /// <summary>
        /// お気に入りアイテムを表すクラスです。
        /// </summary>
        private class FavoriteItem
        {
            /// <summary>
            /// お気に入りの名前を取得または設定します。
            /// </summary>
            public string Name { get; set; } = string.Empty;
            
            /// <summary>
            /// お気に入りのアイコンを取得または設定します。
            /// </summary>
            public string Icon { get; set; } = "\uE8B7";
            
            /// <summary>
            /// お気に入りのパスを取得または設定します。
            /// </summary>
            public string Path { get; set; } = string.Empty;
        }

        /// <summary>
        /// お気に入りフォルダーを読み込みます。
        /// </summary>
        private async Task LoadFavoritesAsync()
        {
            var favorites = new ObservableCollection<FavoriteItem>
            {
                new FavoriteItem { Name = "デスクトップ", Icon = "\uE8F4", Path = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) },
                new FavoriteItem { Name = "ドキュメント", Icon = "\uE8A5", Path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) },
                new FavoriteItem { Name = "ダウンロード", Icon = "\uE896", Path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads") },
                new FavoriteItem { Name = "ピクチャ", Icon = "\uEB9F", Path = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures) },
                new FavoriteItem { Name = "ミュージック", Icon = "\uE8D6", Path = Environment.GetFolderPath(Environment.SpecialFolder.MyMusic) },
                new FavoriteItem { Name = "ビデオ", Icon = "\uE8B2", Path = Environment.GetFolderPath(Environment.SpecialFolder.MyVideos) }
            };

            FavoritesListView.ItemsSource = favorites;
        }

        /// <summary>
        /// フォルダーツリーを読み込みます。
        /// </summary>
        private async Task LoadFolderTreeAsync()
        {
            try
            {
                // ドライブを追加
                var drives = DriveInfo.GetDrives();
                foreach (var drive in drives.Where(d => d.IsReady))
                {
                    var drivePath = drive.RootDirectory.FullName;
                    var driveNode = new TreeViewNode 
                    { 
                        Content = new DriveNodeContent 
                        { 
                            Name = drive.VolumeLabel,
                            Path = drivePath,
                            DriveLetter = drive.Name.TrimEnd('\\')
                        },
                        IsExpanded = false
                    };
                    FolderTreeView.RootNodes.Add(driveNode);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading folder tree: {ex.Message}");
            }
        }

        /// <summary>
        /// ドライブノードのコンテンツを表すクラスです。
        /// </summary>
        private class DriveNodeContent
        {
            /// <summary>
            /// ドライブの名前を取得または設定します。
            /// </summary>
            public string Name { get; set; } = string.Empty;
            
            /// <summary>
            /// ドライブのパスを取得または設定します。
            /// </summary>
            public string Path { get; set; } = string.Empty;
            
            /// <summary>
            /// ドライブレターを取得または設定します。
            /// </summary>
            public string DriveLetter { get; set; } = string.Empty;
            
            /// <summary>
            /// ドライブの表示名を返します。
            /// </summary>
            /// <returns>ドライブレターと名前を含む文字列。</returns>
            public override string ToString() => $"{DriveLetter} ({Name})";
        }

        /// <summary>
        /// お気に入りリストビューの選択が変更されたときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="e">イベントデータ。</param>
        private void FavoritesListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (FavoritesListView.SelectedItem is FavoriteItem favorite)
            {
                if (!string.IsNullOrEmpty(favorite.Path))
                {
                    FolderSelected?.Invoke(this, favorite.Path);
                }
            }
        }

        /// <summary>
        /// フォルダーツリービューの選択が変更されたときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="args">イベントデータ。</param>
        private async void FolderTreeView_SelectionChanged(TreeView sender, TreeViewSelectionChangedEventArgs args)
        {
            if (sender.SelectedNode is TreeViewNode node && node.Content is DriveNodeContent driveContent)
            {
                try
                {
                    await StorageFolder.GetFolderFromPathAsync(driveContent.Path);
                    FolderSelected?.Invoke(this, driveContent.Path);
                }
                catch
                {
                    // パスが無効な場合は無視
                }
            }
        }
    }
}
