using System;
using System.IO;
using Windows.Storage;

namespace Finder.Models
{
    /// <summary>
    /// ファイルシステムのアイテム（ファイルまたはフォルダー）を表すクラスです。
    /// </summary>
    public class FileSystemItem
    {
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
        /// ファイルのサイズ（バイト単位）を取得または設定します。
        /// </summary>
        public long Size { get; set; }
        
        /// <summary>
        /// アイテムの最終更新日時を取得または設定します。
        /// </summary>
        public DateTime DateModified { get; set; }
        
        /// <summary>
        /// アイテムの作成日時を取得または設定します。
        /// </summary>
        public DateTime DateCreated { get; set; }
        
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
        /// ファイルサイズをフォーマットした文字列を取得します。
        /// </summary>
        public string FormattedSize
        {
            get
            {
                if (IsFolder)
                    return string.Empty;
                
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
        /// 最終更新日時をフォーマットした文字列を取得します。
        /// </summary>
        public string FormattedDateModified
        {
            get => DateModified.ToString("yyyy/MM/dd HH:mm");
        }

        /// <summary>
        /// FileSystemItemクラスの新しいインスタンスを初期化します。
        /// </summary>
        public FileSystemItem()
        {
        }

        /// <summary>
        /// 指定されたStorageFileからFileSystemItemクラスの新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="file">ファイルを表すStorageFileオブジェクト。</param>
        public FileSystemItem(StorageFile file)
        {
            Name = file.Name;
            FullPath = file.Path;
            Extension = file.FileType;
            IsFolder = false;
            StorageFile = file;
            
            var props = file.GetBasicPropertiesAsync().AsTask().Result;
            Size = (long)props.Size;
            DateModified = props.DateModified.DateTime;
            DateCreated = DateModified; // DateCreatedは利用できないため、DateModifiedを使用
            
            Type = GetFileType(Extension);
        }

        /// <summary>
        /// 指定されたStorageFolderからFileSystemItemクラスの新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="folder">フォルダーを表すStorageFolderオブジェクト。</param>
        public FileSystemItem(StorageFolder folder)
        {
            Name = folder.Name;
            FullPath = folder.Path;
            Extension = string.Empty;
            IsFolder = true;
            StorageFolder = folder;
            
            var props = folder.GetBasicPropertiesAsync().AsTask().Result;
            DateModified = props.DateModified.DateTime;
            DateCreated = DateModified; // DateCreatedは利用できないため、DateModifiedを使用
            
            Type = "フォルダー";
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
