using System;
using System.Linq;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Finder.ViewModels;
using Finder.Models;
using Windows.Storage;
using Windows.Foundation;
using Microsoft.UI.Windowing;
using Finder.Controls;

namespace Finder.Controls
{
    /// <summary>
    /// タブのコンテンツを表示するコントロールです。ファイル一覧、サイドバー、ツールバーなどを含みます。
    /// </summary>
    public sealed partial class TabContentControl : UserControl
    {
        /// <summary>
        /// ファイルシステムのViewModelを取得します。
        /// </summary>
        public FileSystemViewModel ViewModel { get; }

        /// <summary>
        /// TabContentControlクラスの新しいインスタンスを初期化します。
        /// </summary>
        public TabContentControl()
        {
            InitializeComponent();
            ViewModel = new FileSystemViewModel();
            Loaded += TabContentControl_Loaded;
            KeyDown += TabContentControl_KeyDown;
            GotFocus += TabContentControl_GotFocus;
            Loaded += (s, e) => {
                // ロード後にFileListViewにフォーカスを設定
                FileListView.Focus(FocusState.Programmatic);
            };
        }

        /// <summary>
        /// コントロールがフォーカスを取得したときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="e">イベントデータ。</param>
        private void TabContentControl_GotFocus(object sender, RoutedEventArgs e)
        {
            // フォーカスを取得したときに、FileListViewにフォーカスを設定
            if (_currentViewMode == "Details")
                FileListView.Focus(FocusState.Programmatic);
            else if (_currentViewMode == "Icons")
                FileGridView.Focus(FocusState.Programmatic);
            else
                FileListSimpleView.Focus(FocusState.Programmatic);
        }

        /// <summary>
        /// 指定された初期パスでTabContentControlクラスの新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="initialPath">初期表示するフォルダーのパス。</param>
        public TabContentControl(string initialPath) : this()
        {
            _initialPath = initialPath;
        }

        private string? _initialPath;

        /// <summary>
        /// コントロールがロードされたときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="e">イベントデータ。</param>
        private async void TabContentControl_Loaded(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(_initialPath))
            {
                await ViewModel.NavigateToFolderAsync(_initialPath);
            }
            else
            {
                var userFolder = await StorageFolder.GetFolderFromPathAsync(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile));
                await ViewModel.NavigateToFolderAsync(userFolder);
            }
            
            // ロード後にListViewを更新して表示を確実にする
            FileListView.UpdateLayout();
        }

        /// <summary>
        /// 上へボタンがクリックされたときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="e">イベントデータ。</param>
        private async void NavigateUp_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            await ViewModel.NavigateUpAsync();
        }

        /// <summary>
        /// 更新ボタンがクリックされたときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="e">イベントデータ。</param>
        private async void Refresh_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            await ViewModel.RefreshAsync();
        }

        /// <summary>
        /// コントロールでキーが押されたときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="e">イベントデータ。</param>
        private async void TabContentControl_KeyDown(object sender, KeyRoutedEventArgs e)
        {
            if (e.Key == Windows.System.VirtualKey.Back)
            {
                e.Handled = true;
                await ViewModel.NavigateUpAsync();
            }
        }

        /// <summary>
        /// ファイルリストビューでキーが押されたときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="e">イベントデータ。</param>
        private async void FileListView_KeyDown(object sender, KeyRoutedEventArgs e)
        {
            if (e.Key == Windows.System.VirtualKey.Back)
            {
                e.Handled = true;
                await ViewModel.NavigateUpAsync();
            }
        }

        /// <summary>
        /// ファイルグリッドビューでキーが押されたときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="e">イベントデータ。</param>
        private async void FileGridView_KeyDown(object sender, KeyRoutedEventArgs e)
        {
            if (e.Key == Windows.System.VirtualKey.Back)
            {
                e.Handled = true;
                await ViewModel.NavigateUpAsync();
            }
        }

        /// <summary>
        /// ファイルリストシンプルビューでキーが押されたときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="e">イベントデータ。</param>
        private async void FileListSimpleView_KeyDown(object sender, KeyRoutedEventArgs e)
        {
            if (e.Key == Windows.System.VirtualKey.Back)
            {
                e.Handled = true;
                await ViewModel.NavigateUpAsync();
            }
        }

        /// <summary>
        /// サイドバーでフォルダーが選択されたときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="path">選択されたフォルダーのパス。</param>
        private async void Sidebar_FolderSelected(object sender, string path)
        {
            await ViewModel.NavigateToFolderAsync(path);
        }

        /// <summary>
        /// ファイルリストビューでアイテムがダブルタップされたときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="e">イベントデータ。</param>
        private async void FileListView_DoubleTapped(object sender, DoubleTappedRoutedEventArgs e)
        {
            if (FileListView.SelectedItem is FileSystemItem item && item.IsFolder)
            {
                await ViewModel.NavigateToFolderAsync(item.FullPath);
            }
        }

        /// <summary>
        /// ファイルリストビューの選択が変更されたときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="e">イベントデータ。</param>
        private void FileListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ViewModel.SelectedItem = FileListView.SelectedItem as FileSystemItem;
        }

        /// <summary>
        /// ファイルリストビューでアイテムが右クリックされたときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="e">イベントデータ。</param>
        private void FileListView_RightTapped(object sender, RightTappedRoutedEventArgs e)
        {
            var listView = sender as ListView;
            if (listView != null)
            {
                var item = e.OriginalSource as FrameworkElement;
                if (item?.DataContext is FileSystemItem fileItem)
                {
                    listView.SelectedItem = fileItem;
                    ShowContextMenu(fileItem, e.GetPosition(listView));
                }
            }
        }

        /// <summary>
        /// 指定されたアイテムのコンテキストメニューを表示します。
        /// </summary>
        /// <param name="item">コンテキストメニューを表示するアイテム。</param>
        /// <param name="position">メニューを表示する位置。</param>
        private void ShowContextMenu(FileSystemItem item, Point position)
        {
            var menu = new MenuFlyout();
            
            if (item.IsFolder)
            {
                var openItem = new MenuFlyoutItem { Text = "開く", Icon = new SymbolIcon(Symbol.Folder) };
                openItem.Click += async (s, e) => await ViewModel.NavigateToFolderAsync(item.FullPath);
                menu.Items.Add(openItem);
                
                var newTabItem = new MenuFlyoutItem { Text = "新しいタブで開く", Icon = new SymbolIcon(Symbol.NewWindow) };
                newTabItem.Click += (s, e) => OpenInNewTab(item);
                menu.Items.Add(newTabItem);
            }
            else
            {
                var openItem = new MenuFlyoutItem { Text = "開く", Icon = new SymbolIcon(Symbol.Folder) };
                openItem.Click += async (s, e) => await OpenFile(item);
                menu.Items.Add(openItem);
            }
            
            menu.Items.Add(new MenuFlyoutSeparator());
            
            var cutItem = new MenuFlyoutItem { Text = "切り取り", Icon = new SymbolIcon(Symbol.Cut) };
            cutItem.Click += (s, e) => CutItem(item);
            menu.Items.Add(cutItem);
            
            var copyItem = new MenuFlyoutItem { Text = "コピー", Icon = new SymbolIcon(Symbol.Copy) };
            copyItem.Click += (s, e) => CopyItem(item);
            menu.Items.Add(copyItem);
            
            var deleteItem = new MenuFlyoutItem { Text = "削除", Icon = new SymbolIcon(Symbol.Delete) };
            deleteItem.Click += async (s, e) => await DeleteItem(item);
            menu.Items.Add(deleteItem);
            
            menu.Items.Add(new MenuFlyoutSeparator());
            
            var propItem = new MenuFlyoutItem { Text = "プロパティ", Icon = new SymbolIcon(Symbol.Setting) };
            propItem.Click += (s, e) => ShowProperties(item);
            menu.Items.Add(propItem);
            
            UIElement target;
            if (_currentViewMode == "Details")
                target = FileListView;
            else if (_currentViewMode == "Icons")
                target = FileGridView;
            else
                target = FileListSimpleView;
            menu.ShowAt(target, position);
        }

        /// <summary>
        /// 指定されたアイテムを新しいタブで開きます。
        /// </summary>
        /// <param name="item">開くアイテム。</param>
        private void OpenInNewTab(FileSystemItem item)
        {
            // 新しいタブで開く機能は後で実装
            // 現在は同じタブで開く
            if (item.IsFolder)
            {
                _ = ViewModel.NavigateToFolderAsync(item.FullPath);
            }
        }

        /// <summary>
        /// 指定されたファイルを開きます。
        /// </summary>
        /// <param name="item">開くファイルアイテム。</param>
        private async System.Threading.Tasks.Task OpenFile(FileSystemItem item)
        {
            if (item.StorageFile != null)
            {
                var options = new Windows.System.LauncherOptions();
                await Windows.System.Launcher.LaunchFileAsync(item.StorageFile, options);
            }
        }

        /// <summary>
        /// 指定されたアイテムを切り取ります。
        /// </summary>
        /// <param name="item">切り取るアイテム。</param>
        private void CutItem(FileSystemItem item)
        {
            // クリップボードに切り取りとして設定
        }

        /// <summary>
        /// 指定されたアイテムをコピーします。
        /// </summary>
        /// <param name="item">コピーするアイテム。</param>
        private void CopyItem(FileSystemItem item)
        {
            // クリップボードにコピーとして設定
        }

        /// <summary>
        /// 指定されたアイテムを削除します。
        /// </summary>
        /// <param name="item">削除するアイテム。</param>
        private async System.Threading.Tasks.Task DeleteItem(FileSystemItem item)
        {
            var dialog = new ContentDialog
            {
                Title = "削除の確認",
                Content = $"'{item.Name}' を削除しますか？",
                PrimaryButtonText = "削除",
                SecondaryButtonText = "キャンセル",
                DefaultButton = ContentDialogButton.Secondary,
                XamlRoot = this.XamlRoot
            };

            var result = await dialog.ShowAsync();
            if (result == ContentDialogResult.Primary)
            {
                try
                {
                    if (item.IsFolder && item.StorageFolder != null)
                    {
                        await item.StorageFolder.DeleteAsync();
                    }
                    else if (!item.IsFolder && item.StorageFile != null)
                    {
                        await item.StorageFile.DeleteAsync();
                    }
                    await ViewModel.RefreshAsync();
                }
                catch (Exception ex)
                {
                    var errorDialog = new ContentDialog
                    {
                        Title = "エラー",
                        Content = $"削除に失敗しました: {ex.Message}",
                        CloseButtonText = "OK",
                        XamlRoot = this.XamlRoot
                    };
                    await errorDialog.ShowAsync();
                }
            }
        }

        /// <summary>
        /// 指定されたアイテムのプロパティを表示します。
        /// </summary>
        /// <param name="item">プロパティを表示するアイテム。</param>
        private void ShowProperties(FileSystemItem item)
        {
            // プロパティダイアログを表示
        }

        private string _currentViewMode = "Details";

        /// <summary>
        /// 表示モードを設定します。
        /// </summary>
        /// <param name="mode">表示モード（"Details"、"Icons"、"List"のいずれか）。</param>
        public void SetViewMode(string mode)
        {
            _currentViewMode = mode;
            
            FileListView.Visibility = mode == "Details" ? Visibility.Visible : Visibility.Collapsed;
            FileGridView.Visibility = mode == "Icons" ? Visibility.Visible : Visibility.Collapsed;
            FileListSimpleView.Visibility = mode == "List" ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>
        /// ファイルグリッドビューの選択が変更されたときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="e">イベントデータ。</param>
        private void FileGridView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ViewModel.SelectedItem = FileGridView.SelectedItem as FileSystemItem;
        }

        /// <summary>
        /// ファイルグリッドビューでアイテムがダブルタップされたときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="e">イベントデータ。</param>
        private async void FileGridView_DoubleTapped(object sender, DoubleTappedRoutedEventArgs e)
        {
            if (FileGridView.SelectedItem is FileSystemItem item && item.IsFolder)
            {
                await ViewModel.NavigateToFolderAsync(item.FullPath);
            }
        }

        /// <summary>
        /// ファイルグリッドビューでアイテムが右クリックされたときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="e">イベントデータ。</param>
        private void FileGridView_RightTapped(object sender, RightTappedRoutedEventArgs e)
        {
            var gridView = sender as GridView;
            if (gridView != null)
            {
                var item = e.OriginalSource as FrameworkElement;
                if (item?.DataContext is FileSystemItem fileItem)
                {
                    gridView.SelectedItem = fileItem;
                    ShowContextMenu(fileItem, e.GetPosition(gridView));
                }
            }
        }

        /// <summary>
        /// ファイルリストシンプルビューの選択が変更されたときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="e">イベントデータ。</param>
        private void FileListSimpleView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ViewModel.SelectedItem = FileListSimpleView.SelectedItem as FileSystemItem;
        }

        /// <summary>
        /// ファイルリストシンプルビューでアイテムがダブルタップされたときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="e">イベントデータ。</param>
        private async void FileListSimpleView_DoubleTapped(object sender, DoubleTappedRoutedEventArgs e)
        {
            if (FileListSimpleView.SelectedItem is FileSystemItem item && item.IsFolder)
            {
                await ViewModel.NavigateToFolderAsync(item.FullPath);
            }
        }

        /// <summary>
        /// ファイルリストシンプルビューでアイテムが右クリックされたときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="e">イベントデータ。</param>
        private void FileListSimpleView_RightTapped(object sender, RightTappedRoutedEventArgs e)
        {
            var listView = sender as ListView;
            if (listView != null)
            {
                var item = e.OriginalSource as FrameworkElement;
                if (item?.DataContext is FileSystemItem fileItem)
                {
                    listView.SelectedItem = fileItem;
                    ShowContextMenu(fileItem, e.GetPosition(listView));
                }
            }
        }
    }
}
