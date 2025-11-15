using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Windows.Storage;

namespace Finder.Models
{
    /// <summary>
    /// ファイルシステムのアイテム（ファイルまたはフォルダー）を表すクラスです。
    /// </summary>
    public class FileSystemItem : INotifyPropertyChanged
    {
        private long? _size;
        private DateTime? _dateModified;
        private bool _isDetailsLoaded = false;
        private readonly object _detailsLock = new object();

        /// <summary>
        /// アイテムの名前を取得または設定します。
        /// </summary>
        public string Name { get; set; } = string.Empty;
        
        /// <summary>
        /// アイテムの完全なパスを取得または設定します。
        /// </summary>
        public string FullPath { get; set; } = string.Empty;
        
        /// <summary>
        /// ファイルの拡張子を取得または設定します。
        /// </summary>
        public string Extension { get; set; } = string.Empty;
        
        /// <summary>
        /// ファイルのサイズ（バイト単位）を取得します。詳細情報が読み込まれていない場合は0を返します。
        /// </summary>
        public long Size
        {
            get => _size ?? 0;
            private set => _size = value;
        }
        
        /// <summary>
        /// アイテムの最終更新日時を取得します。詳細情報が読み込まれていない場合は現在の日時を返します。
        /// </summary>
        public DateTime DateModified
        {
            get => _dateModified ?? DateTime.Now;
            private set => _dateModified = value;
        }
        
        /// <summary>
        /// アイテムの作成日時を取得します。詳細情報が読み込まれていない場合は現在の日時を返します。
        /// </summary>
        public DateTime DateCreated { get; private set; } = DateTime.Now;
        
        /// <summary>
        /// アイテムがフォルダーかどうかを示す値を取得または設定します。
        /// </summary>
        public bool IsFolder { get; set; }
        
        /// <summary>
        /// アイテムの種類を取得または設定します。
        /// </summary>
        public string Type { get; set; } = string.Empty;
        
        /// <summary>
        /// 関連付けられたStorageFileオブジェクトを取得または設定します。
        /// </summary>
        public StorageFile? StorageFile { get; set; }
        
        /// <summary>
        /// 関連付けられたStorageFolderオブジェクトを取得または設定します。
        /// </summary>
        public StorageFolder? StorageFolder { get; set; }
        
        /// <summary>
        /// 詳細情報が読み込まれているかどうかを示す値を取得します。
        /// </summary>
        public bool IsDetailsLoaded => _isDetailsLoaded;

        /// <summary>
        /// アイテムの種類に応じたアイコングリフを取得します。
        /// </summary>
        public string IconGlyph
        {
            get
            {
                if (IsFolder)
                    return "\uE8B7"; // Folder icon
                
                return Extension.ToLower() switch
                {
                    ".txt" => "\uE8A5",
                    ".doc" or ".docx" => "\uE8A5",
                    ".xls" or ".xlsx" => "\uE8A5",
                    ".ppt" or ".pptx" => "\uE8A5",
                    ".pdf" => "\uE8A5",
                    ".jpg" or ".jpeg" or ".png" or ".gif" or ".bmp" => "\uEB9F",
                    ".mp4" or ".avi" or ".mkv" or ".mov" => "\uE8B2",
                    ".mp3" or ".wav" or ".flac" => "\uE8D6",
                    ".zip" or ".rar" or ".7z" => "\uE8B7",
                    ".exe" => "\uE7BA",
                    _ => "\uE8A5"
                };
            }
        }

        /// <summary>
        /// ファイルサイズをフォーマットした文字列を取得します。詳細情報が読み込まれていない場合は空文字列を返します。
        /// </summary>
        public string FormattedSize
        {
            get
            {
                if (IsFolder)
                    return string.Empty;
                
                if (!_isDetailsLoaded)
                    return string.Empty; // 詳細情報が読み込まれていない場合は空文字列
                
                if (Size < 1024)
                    return $"{Size} B";
                else if (Size < 1024 * 1024)
                    return $"{Size / 1024.0:F1} KB";
                else if (Size < 1024 * 1024 * 1024)
                    return $"{Size / (1024.0 * 1024.0):F1} MB";
                else
                    return $"{Size / (1024.0 * 1024.0 * 1024.0):F1} GB";
            }
        }

        /// <summary>
        /// 最終更新日時をフォーマットした文字列を取得します。詳細情報が読み込まれていない場合は空文字列を返します。
        /// </summary>
        public string FormattedDateModified
        {
            get
            {
                if (!_isDetailsLoaded)
                    return string.Empty; // 詳細情報が読み込まれていない場合は空文字列
                
                return DateModified.ToString("yyyy/MM/dd HH:mm");
            }
        }

        /// <summary>
        /// 最終更新日時を簡潔にフォーマットした文字列を取得します（GridView用）。詳細情報が読み込まれていない場合は空文字列を返します。
        /// </summary>
        public string FormattedDateModifiedShort
        {
            get
            {
                if (!_isDetailsLoaded)
                    return string.Empty; // 詳細情報が読み込まれていない場合は空文字列
                
                // 今日の日付の場合は時刻のみ、それ以外は日付のみを表示
                var today = DateTime.Today;
                if (DateModified.Date == today)
                {
                    return DateModified.ToString("HH:mm");
                }
                else if (DateModified.Year == today.Year)
                {
                    return DateModified.ToString("MM/dd");
                }
                else
                {
                    return DateModified.ToString("yyyy/MM/dd");
                }
            }
        }

        /// <summary>
        /// FileSystemItemクラスの新しいインスタンスを初期化します。
        /// </summary>
        public FileSystemItem()
        {
        }

        /// <summary>
        /// 指定されたStorageFileからFileSystemItemクラスの新しいインスタンスを初期化します。
        /// 詳細情報（サイズ、日付など）は遅延読み込みされます。
        /// </summary>
        /// <param name="file">ファイルを表すStorageFileオブジェクト。</param>
        public FileSystemItem(StorageFile file)
        {
            Name = file.Name;
            FullPath = file.Path;
            Extension = file.FileType;
            IsFolder = false;
            StorageFile = file;
            
            // 詳細情報は読み込まない（遅延読み込み）
            Type = GetFileType(Extension);
        }

        /// <summary>
        /// 指定されたStorageFolderからFileSystemItemクラスの新しいインスタンスを初期化します。
        /// 詳細情報（日付など）は遅延読み込みされます。
        /// </summary>
        /// <param name="folder">フォルダーを表すStorageFolderオブジェクト。</param>
        public FileSystemItem(StorageFolder folder)
        {
            Name = folder.Name;
            FullPath = folder.Path;
            Extension = string.Empty;
            IsFolder = true;
            StorageFolder = folder;
            
            // 詳細情報は読み込まない（遅延読み込み）
            Type = "フォルダー";
        }
        
        /// <summary>
        /// 詳細情報（サイズ、日付など）を非同期で読み込みます。
        /// </summary>
        public async Task LoadDetailsAsync()
        {
            // 既に読み込まれている場合はスキップ
            if (_isDetailsLoaded)
            {
                return;
            }
            
            lock (_detailsLock)
            {
                // 二重チェック（別スレッドから同時に呼ばれた場合を防ぐ）
                if (_isDetailsLoaded)
                {
                    return;
                }
            }
            
            try
            {
                if (IsFolder && StorageFolder != null)
                {
                    var props = await StorageFolder.GetBasicPropertiesAsync();
                    DateModified = props.DateModified.DateTime;
                    DateCreated = DateModified;
                }
                else if (!IsFolder && StorageFile != null)
                {
                    var props = await StorageFile.GetBasicPropertiesAsync();
                    Size = (long)props.Size;
                    DateModified = props.DateModified.DateTime;
                    DateCreated = DateModified;
                }
                
                lock (_detailsLock)
                {
                    _isDetailsLoaded = true;
                }
                
                // プロパティ変更を通知（INotifyPropertyChangedを使用している場合）
                OnDetailsLoaded();
            }
            catch
            {
                // エラーが発生してもアプリケーションをクラッシュさせない
            }
        }
        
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
        /// 詳細情報が読み込まれたときに呼び出されます。
        /// </summary>
        private void OnDetailsLoaded()
        {
            // プロパティ変更を通知してUIを更新
            OnPropertyChanged(nameof(Size));
            OnPropertyChanged(nameof(DateModified));
            OnPropertyChanged(nameof(FormattedSize));
            OnPropertyChanged(nameof(FormattedDateModified));
        }

        /// <summary>
        /// 拡張子からファイルタイプを取得します。
        /// </summary>
        /// <param name="extension">ファイルの拡張子。</param>
        /// <returns>ファイルタイプを表す文字列。</returns>
        private string GetFileType(string extension)
        {
            return extension.ToLower() switch
            {
                ".txt" => "テキスト ドキュメント",
                ".doc" or ".docx" => "Word ドキュメント",
                ".xls" or ".xlsx" => "Excel ワークシート",
                ".ppt" or ".pptx" => "PowerPoint プレゼンテーション",
                ".pdf" => "PDF ドキュメント",
                ".jpg" or ".jpeg" or ".png" or ".gif" or ".bmp" => "画像",
                ".mp4" or ".avi" or ".mkv" or ".mov" => "ビデオ",
                ".mp3" or ".wav" or ".flac" => "オーディオ",
                ".zip" or ".rar" or ".7z" => "圧縮フォルダー",
                ".exe" => "アプリケーション",
                _ => "ファイル"
            };
        }
    }
}
