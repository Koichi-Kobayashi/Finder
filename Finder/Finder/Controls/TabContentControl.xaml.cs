using System;
using System.Linq;
using System.Threading.Tasks;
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
using Microsoft.UI.Dispatching;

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

        private bool _isDisposed = false;
        private bool _isUpdatingSelection = false;

        /// <summary>
        /// TabContentControlクラスの新しいインスタンスを初期化します。
        /// </summary>
        public TabContentControl()
        {
            InitializeComponent();
            ViewModel = new FileSystemViewModel();
            DataContext = ViewModel;
            Loaded += TabContentControl_Loaded;
            Unloaded += TabContentControl_Unloaded;
            KeyDown += TabContentControl_KeyDown;
            GotFocus += TabContentControl_GotFocus;
            Loaded += (s, e) => {
                // ロード後にFileListViewにフォーカスを設定
                FileListView.Focus(FocusState.Programmatic);
            };
        }

        /// <summary>
        /// コントロールがアンロードされたときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="e">イベントデータ。</param>
        private void TabContentControl_Unloaded(object sender, RoutedEventArgs e)
        {
            _isDisposed = true;
        }

        /// <summary>
        /// コントロールを破棄済みとしてマークします（外部から呼び出し可能）。
        /// </summary>
        internal void MarkAsDisposed()
        {
            _isDisposed = true;
        }

        /// <summary>
        /// コントロールがフォーカスを取得したときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="e">イベントデータ。</param>
        private void TabContentControl_GotFocus(object sender, RoutedEventArgs e)
        {
            // フォーカスを取得したときに、適切なビューにフォーカスを設定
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
            if (FileListView.SelectedItem is FileSystemItem item)
            {
                // 詳細情報が読み込まれていない場合は読み込む
                if (!item.IsDetailsLoaded)
                {
                    await item.LoadDetailsAsync();
                }
                
                if (item.IsFolder)
                {
                    await ViewModel.NavigateToFolderAsync(item.FullPath);
                }
            }
        }

        /// <summary>
        /// ファイルリストビューの選択が変更されたときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="e">イベントデータ。</param>
        private void FileListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                // コントロールが既に破棄されている場合は処理をスキップ
                if (_isDisposed)
                {
                    return;
                }

                // 選択されたアイテムをViewModelに設定
                var selectedItem = FileListView.SelectedItem as FileSystemItem;
                if (selectedItem != ViewModel.SelectedItem)
                {
                    // Dispatcherを使用して次のメッセージループで実行することで、
                    // 入力同期呼び出し中のCOM呼び出しエラー（0x8001010D）を回避
                    var dispatcherQueue = DispatcherQueue.GetForCurrentThread();
                    if (dispatcherQueue != null)
                    {
                        _ = dispatcherQueue.TryEnqueue(
                            Microsoft.UI.Dispatching.DispatcherQueuePriority.Normal,
                            () =>
                            {
                                try
                                {
                                    // 実行時にもう一度チェック
                                    if (!_isDisposed && ViewModel != null)
                                    {
                                        ViewModel.SelectedItem = selectedItem;
                                    }
                                }
                                catch (Exception ex)
                                {
                                    System.Diagnostics.Debug.WriteLine($"FileListView_SelectionChanged (Dispatcher)で例外が発生しました: {ex.GetType().Name}");
                                    System.Diagnostics.Debug.WriteLine($"メッセージ: {ex.Message}");
                                }
                            });
                    }
                }
            }
            catch (Exception ex)
            {
                // 例外の詳細をログに出力して原因を特定
                System.Diagnostics.Debug.WriteLine($"FileListView_SelectionChangedで例外が発生しました: {ex.GetType().Name}");
                System.Diagnostics.Debug.WriteLine($"メッセージ: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"スタックトレース: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"内部例外: {ex.InnerException.GetType().Name} - {ex.InnerException.Message}");
                }
                // 例外を無視してアプリケーションをクラッシュさせない
            }
        }

        /// <summary>
        /// ファイルリストビューのコンテナコンテンツが変更されたときに呼び出されます。詳細情報の遅延読み込みをトリガーします。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="args">イベントデータ。</param>
        private void FileListView_ContainerContentChanging(ListViewBase sender, ContainerContentChangingEventArgs args)
        {
            if (args.Item is FileSystemItem item && !item.IsDetailsLoaded && !args.InRecycleQueue)
            {
                // 詳細情報をバックグラウンドで読み込む
                _ = Task.Run(async () =>
                {
                    await item.LoadDetailsAsync();
                });
            }
        }

        /// <summary>
        /// ファイルリストビューでアイテムが右クリックされたときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="e">イベントデータ。</param>
        private async void FileListView_RightTapped(object sender, RightTappedRoutedEventArgs e)
        {
            var listView = sender as ListView;
            if (listView != null)
            {
                var item = e.OriginalSource as FrameworkElement;
                if (item?.DataContext is FileSystemItem fileItem)
                {
                    listView.SelectedItem = fileItem;
                    
                    // 詳細情報が読み込まれていない場合は読み込む
                    if (!fileItem.IsDetailsLoaded)
                    {
                        await fileItem.LoadDetailsAsync();
                    }
                    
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
                target = FileListScrollViewer;
            else if (_currentViewMode == "Icons")
                target = FileGridScrollViewer;
            else
                target = FileListSimpleScrollViewer;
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
            
            if (mode == "Details")
            {
                FileListScrollViewer.Visibility = Visibility.Visible;
                FileGridScrollViewer.Visibility = Visibility.Collapsed;
                FileListSimpleScrollViewer.Visibility = Visibility.Collapsed;
            }
            else if (mode == "Icons")
            {
                FileListScrollViewer.Visibility = Visibility.Collapsed;
                FileGridScrollViewer.Visibility = Visibility.Visible;
                FileListSimpleScrollViewer.Visibility = Visibility.Collapsed;
            }
            else
            {
                FileListScrollViewer.Visibility = Visibility.Collapsed;
                FileGridScrollViewer.Visibility = Visibility.Collapsed;
                FileListSimpleScrollViewer.Visibility = Visibility.Visible;
            }
        }

        /// <summary>
        /// ファイルグリッドビューの選択が変更されたときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="e">イベントデータ。</param>
        private void FileGridView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                // コントロールが既に破棄されている場合は処理をスキップ
                if (_isDisposed || _isUpdatingSelection)
                {
                    return;
                }

                // 実際に選択が変更された場合のみ処理（AddedItemsまたはRemovedItemsがある場合）
                if (e.AddedItems.Count == 0 && e.RemovedItems.Count == 0)
                {
                    return;
                }

                // 選択されたアイテムをViewModelに設定
                var selectedItem = FileGridView.SelectedItem as FileSystemItem;
                
                // 同じアイテムの場合は処理をスキップ
                if (ReferenceEquals(selectedItem, ViewModel.SelectedItem))
                {
                    return;
                }

                // Dispatcherを使用して次のメッセージループで実行することで、
                // 入力同期呼び出し中のCOM呼び出しエラー（0x8001010D）を回避
                var dispatcherQueue = DispatcherQueue.GetForCurrentThread();
                if (dispatcherQueue != null)
                {
                    // フラグを設定して再帰的な呼び出しを防ぐ
                    _isUpdatingSelection = true;
                    
                    var enqueued = dispatcherQueue.TryEnqueue(
                        Microsoft.UI.Dispatching.DispatcherQueuePriority.Normal,
                        () =>
                        {
                            try
                            {
                                // 実行時にもう一度チェック
                                if (!_isDisposed && ViewModel != null && FileGridView != null)
                                {
                                    // 再度選択されたアイテムを取得（変更されている可能性があるため）
                                    var currentSelectedItem = FileGridView.SelectedItem as FileSystemItem;
                                    if (!ReferenceEquals(currentSelectedItem, ViewModel.SelectedItem))
                                    {
                                        ViewModel.SelectedItem = currentSelectedItem;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                System.Diagnostics.Debug.WriteLine($"FileGridView_SelectionChanged (Dispatcher)で例外が発生しました: {ex.GetType().Name}");
                                System.Diagnostics.Debug.WriteLine($"メッセージ: {ex.Message}");
                            }
                            finally
                            {
                                // フラグをリセット
                                _isUpdatingSelection = false;
                            }
                        });
                    
                    // TryEnqueueが失敗した場合はフラグをリセット
                    if (!enqueued)
                    {
                        _isUpdatingSelection = false;
                    }
                }
                else
                {
                    // DispatcherQueueが取得できない場合は直接設定（フォールバック）
                    try
                    {
                        if (!ReferenceEquals(selectedItem, ViewModel.SelectedItem))
                        {
                            ViewModel.SelectedItem = selectedItem;
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"FileGridView_SelectionChanged (フォールバック)で例外が発生しました: {ex.GetType().Name}");
                        System.Diagnostics.Debug.WriteLine($"メッセージ: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                // 例外の詳細をログに出力して原因を特定
                System.Diagnostics.Debug.WriteLine($"FileGridView_SelectionChangedで例外が発生しました: {ex.GetType().Name}");
                System.Diagnostics.Debug.WriteLine($"メッセージ: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"スタックトレース: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"内部例外: {ex.InnerException.GetType().Name} - {ex.InnerException.Message}");
                }
                // フラグをリセット
                _isUpdatingSelection = false;
                // 例外を無視してアプリケーションをクラッシュさせない
            }
        }

        /// <summary>
        /// ファイルグリッドビューでアイテムがダブルタップされたときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="e">イベントデータ。</param>
        private async void FileGridView_DoubleTapped(object sender, DoubleTappedRoutedEventArgs e)
        {
            if (FileGridView.SelectedItem is FileSystemItem item)
            {
                // 詳細情報が読み込まれていない場合は読み込む
                if (!item.IsDetailsLoaded)
                {
                    await item.LoadDetailsAsync();
                }
                
                if (item.IsFolder)
                {
                    await ViewModel.NavigateToFolderAsync(item.FullPath);
                }
            }
        }

        /// <summary>
        /// ファイルグリッドビューでアイテムが右クリックされたときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="e">イベントデータ。</param>
        private async void FileGridView_RightTapped(object sender, RightTappedRoutedEventArgs e)
        {
            var gridView = sender as GridView;
            if (gridView != null)
            {
                var item = e.OriginalSource as FrameworkElement;
                if (item?.DataContext is FileSystemItem fileItem)
                {
                    gridView.SelectedItem = fileItem;
                    
                    // 詳細情報が読み込まれていない場合は読み込む
                    if (!fileItem.IsDetailsLoaded)
                    {
                        await fileItem.LoadDetailsAsync();
                    }
                    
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
            try
            {
                // コントロールが既に破棄されている場合は処理をスキップ
                if (_isDisposed)
                {
                    return;
                }

                // 選択されたアイテムをViewModelに設定
                var selectedItem = FileListSimpleView.SelectedItem as FileSystemItem;
                if (selectedItem != ViewModel.SelectedItem)
                {
                    // Dispatcherを使用して次のメッセージループで実行することで、
                    // 入力同期呼び出し中のCOM呼び出しエラー（0x8001010D）を回避
                    var dispatcherQueue = DispatcherQueue.GetForCurrentThread();
                    if (dispatcherQueue != null)
                    {
                        _ = dispatcherQueue.TryEnqueue(
                            Microsoft.UI.Dispatching.DispatcherQueuePriority.Normal,
                            () =>
                            {
                                try
                                {
                                    // 実行時にもう一度チェック
                                    if (!_isDisposed && ViewModel != null)
                                    {
                                        ViewModel.SelectedItem = selectedItem;
                                    }
                                }
                                catch (Exception ex)
                                {
                                    System.Diagnostics.Debug.WriteLine($"FileListSimpleView_SelectionChanged (Dispatcher)で例外が発生しました: {ex.GetType().Name}");
                                    System.Diagnostics.Debug.WriteLine($"メッセージ: {ex.Message}");
                                }
                            });
                    }
                }
            }
            catch (Exception ex)
            {
                // 例外の詳細をログに出力して原因を特定
                System.Diagnostics.Debug.WriteLine($"FileListSimpleView_SelectionChangedで例外が発生しました: {ex.GetType().Name}");
                System.Diagnostics.Debug.WriteLine($"メッセージ: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"スタックトレース: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"内部例外: {ex.InnerException.GetType().Name} - {ex.InnerException.Message}");
                }
                // 例外を無視してアプリケーションをクラッシュさせない
            }
        }

        /// <summary>
        /// ファイルリストシンプルビューでアイテムがダブルタップされたときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="e">イベントデータ。</param>
        private async void FileListSimpleView_DoubleTapped(object sender, DoubleTappedRoutedEventArgs e)
        {
            if (FileListSimpleView.SelectedItem is FileSystemItem item)
            {
                // 詳細情報が読み込まれていない場合は読み込む
                if (!item.IsDetailsLoaded)
                {
                    await item.LoadDetailsAsync();
                }
                
                if (item.IsFolder)
                {
                    await ViewModel.NavigateToFolderAsync(item.FullPath);
                }
            }
        }

        /// <summary>
        /// ファイルリストシンプルビューでアイテムが右クリックされたときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="e">イベントデータ。</param>
        private async void FileListSimpleView_RightTapped(object sender, RightTappedRoutedEventArgs e)
        {
            var listView = sender as ListView;
            if (listView != null)
            {
                var item = e.OriginalSource as FrameworkElement;
                if (item?.DataContext is FileSystemItem fileItem)
                {
                    listView.SelectedItem = fileItem;
                    
                    // 詳細情報が読み込まれていない場合は読み込む
                    if (!fileItem.IsDetailsLoaded)
                    {
                        await fileItem.LoadDetailsAsync();
                    }
                    
                    ShowContextMenu(fileItem, e.GetPosition(listView));
                }
            }
        }
    }
}
