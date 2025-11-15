using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Finder.Models;
using Windows.Storage;

namespace Finder.ViewModels
{
    /// <summary>
    /// ファイルシステムの操作とナビゲーションを管理するViewModelクラスです。
    /// </summary>
    public class FileSystemViewModel : INotifyPropertyChanged
    {
        private StorageFolder? _currentFolder;
        private ObservableCollection<FileSystemItem> _items = new ObservableCollection<FileSystemItem>();
        private FileSystemItem? _selectedItem;
        private string _currentPath = string.Empty;
        private bool _isLoading;

        /// <summary>
        /// 現在のフォルダー内のアイテムのコレクションを取得します。
        /// </summary>
        public ObservableCollection<FileSystemItem> Items
        {
            get => _items;
            private set
            {
                if (_items != value)
                {
                    _items = value;
                    OnPropertyChanged();
                }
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
                // 同じ値の場合は更新しない（無限ループを防ぐ）
                if (ReferenceEquals(_selectedItem, value))
                {
                    return;
                }
                
                if (_selectedItem != value)
                {
                    _selectedItem = value;
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// 現在のフォルダーのパスを取得します。
        /// </summary>
        public string CurrentPath
        {
            get => _currentPath;
            private set
            {
                if (_currentPath != value)
                {
                    _currentPath = value;
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// データの読み込み中かどうかを示す値を取得します。
        /// </summary>
        public bool IsLoading
        {
            get => _isLoading;
            private set
            {
                if (_isLoading != value)
                {
                    _isLoading = value;
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// 現在のフォルダーを取得します。
        /// </summary>
        public StorageFolder? CurrentFolder => _currentFolder;

        /// <summary>
        /// プロパティが変更されたときに発生するイベントです。
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// プロパティ変更を通知します。
        /// </summary>
        /// <param name="propertyName">変更されたプロパティの名前。</param>
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// FileSystemViewModelクラスの新しいインスタンスを初期化します。
        /// </summary>
        public FileSystemViewModel()
        {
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
                Items.Clear();

                // フォルダーとファイルを個別に取得して、一方が失敗しても他方を読み込めるようにする
                // これにより、Windows Storage Search APIの「実装されていません」エラーが発生しても
                // 部分的に読み込めるようになる
                var folderItems = new List<FileSystemItem>();
                var fileItems = new List<FileSystemItem>();

                // フォルダーを取得
                try
                {
                    var folders = await folder.GetFoldersAsync();
                    folderItems = folders.OrderBy(f => f.Name).Select(f => new FileSystemItem(f)).ToList();
                }
                catch (Exception ex)
                {
                    // Windows Storage Search APIのエラー（0x80004001）などは無視
                    // 一部の特殊なフォルダーではこのエラーが発生するが、アプリケーションの動作には影響しない
                    System.Diagnostics.Debug.WriteLine($"Warning: Failed to get folders: {ex.Message}");
                    System.Diagnostics.Debug.WriteLine($"Error code: 0x{ex.HResult:X8}");
                }

                // ファイルを取得
                try
                {
                    var files = await folder.GetFilesAsync();
                    fileItems = files.OrderBy(f => f.Name).Select(f => new FileSystemItem(f)).ToList();
                }
                catch (Exception ex)
                {
                    // Windows Storage Search APIのエラー（0x80004001）などは無視
                    // 一部の特殊なフォルダーではこのエラーが発生するが、アプリケーションの動作には影響しない
                    System.Diagnostics.Debug.WriteLine($"Warning: Failed to get files: {ex.Message}");
                    System.Diagnostics.Debug.WriteLine($"Error code: 0x{ex.HResult:X8}");
                }

                // フォルダーを先に追加
                foreach (var item in folderItems)
                {
                    Items.Add(item);
                }

                // ファイルを追加
                foreach (var item in fileItems)
                {
                    Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading folder: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Error code: 0x{ex.HResult:X8}");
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
