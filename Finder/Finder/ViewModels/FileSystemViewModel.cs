using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Windows.Storage;
using Windows.Storage.Search;
using Finder.Models;

namespace Finder.ViewModels
{
    /// <summary>
    /// ファイルシステムの操作とナビゲーションを管理するViewModelクラスです。
    /// </summary>
    public class FileSystemViewModel : System.ComponentModel.INotifyPropertyChanged
    {
        private StorageFolder? _currentFolder;
        private ObservableCollection<FileSystemItem> _items = new();
        private FileSystemItem? _selectedItem;
        private string _currentPath = string.Empty;
        private bool _isLoading;

        /// <summary>
        /// 現在のフォルダー内のアイテムのコレクションを取得または設定します。
        /// </summary>
        public ObservableCollection<FileSystemItem> Items
        {
            get => _items;
            set
            {
                _items = value;
                OnPropertyChanged(nameof(Items));
            }
        }

        /// <summary>
        /// 現在選択されているアイテムを取得または設定します。
        /// </summary>
        public FileSystemItem? SelectedItem
        {
            get => _selectedItem;
            set
            {
                _selectedItem = value;
                OnPropertyChanged(nameof(SelectedItem));
            }
        }

        /// <summary>
        /// 現在のフォルダーのパスを取得または設定します。
        /// </summary>
        public string CurrentPath
        {
            get => _currentPath;
            set
            {
                _currentPath = value;
                OnPropertyChanged(nameof(CurrentPath));
            }
        }

        /// <summary>
        /// データの読み込み中かどうかを示す値を取得または設定します。
        /// </summary>
        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged(nameof(IsLoading));
            }
        }

        /// <summary>
        /// 現在のフォルダーを取得します。
        /// </summary>
        public StorageFolder? CurrentFolder => _currentFolder;

        /// <summary>
        /// プロパティが変更されたときに発生するイベントです。
        /// </summary>
        public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// 指定されたプロパティ名でPropertyChangedイベントを発生させます。
        /// </summary>
        /// <param name="propertyName">変更されたプロパティの名前。</param>
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// 指定されたパスにナビゲートします。
        /// </summary>
        /// <param name="path">ナビゲート先のフォルダーパス。</param>
        public async Task NavigateToFolderAsync(string path)
        {
            try
            {
                IsLoading = true;
                var folder = await StorageFolder.GetFolderFromPathAsync(path);
                await NavigateToFolderAsync(folder);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error navigating to folder: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        /// <summary>
        /// 指定されたフォルダーにナビゲートします。
        /// </summary>
        /// <param name="folder">ナビゲート先のStorageFolderオブジェクト。</param>
        public async Task NavigateToFolderAsync(StorageFolder folder)
        {
            try
            {
                IsLoading = true;
                _currentFolder = folder;
                CurrentPath = folder.Path;

                // 既存のアイテムをクリア
                _items.Clear();

                // フォルダーを先に追加
                var folders = await folder.GetFoldersAsync();
                foreach (var subFolder in folders.OrderBy(f => f.Name))
                {
                    _items.Add(new FileSystemItem(subFolder));
                }

                // ファイルを追加
                var files = await folder.GetFilesAsync();
                foreach (var file in files.OrderBy(f => f.Name))
                {
                    _items.Add(new FileSystemItem(file));
                }

                // プロパティ変更を通知
                OnPropertyChanged(nameof(Items));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading folder: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        /// <summary>
        /// 現在のフォルダーの親フォルダーにナビゲートします。
        /// </summary>
        public async Task NavigateUpAsync()
        {
            if (_currentFolder != null)
            {
                var parent = await _currentFolder.GetParentAsync();
                if (parent != null)
                {
                    await NavigateToFolderAsync(parent);
                }
            }
        }

        /// <summary>
        /// 現在のフォルダーの内容を再読み込みします。
        /// </summary>
        public async Task RefreshAsync()
        {
            if (_currentFolder != null)
            {
                await NavigateToFolderAsync(_currentFolder);
            }
        }
    }
}
