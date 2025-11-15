using System;
using System.IO;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Windows.Storage;
using Windows.Foundation;

namespace Finder.Services
{
    /// <summary>
    /// ウィンドウの設定（サイズ、位置など）を保存・読み込みするサービスクラスです。
    /// </summary>
    public class WindowSettingsService
    {
        private const string SettingsFileName = "window_settings.json";
        private static readonly string SettingsPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Finder",
            SettingsFileName);

        /// <summary>
        /// ウィンドウの設定情報を表すクラスです。
        /// </summary>
        public class WindowSettings
        {
            /// <summary>
            /// ウィンドウの幅を取得または設定します。
            /// </summary>
            public int Width { get; set; } = 1200;
            
            /// <summary>
            /// ウィンドウの高さを取得または設定します。
            /// </summary>
            public int Height { get; set; } = 800;
        }

        /// <summary>
        /// 保存されたウィンドウ設定を読み込みます。
        /// </summary>
        /// <returns>読み込まれたWindowSettingsオブジェクト。読み込みに失敗した場合はデフォルト値を持つ新しいインスタンス。</returns>
        public static WindowSettings LoadSettings()
        {
            try
            {
                if (File.Exists(SettingsPath))
                {
                    var json = File.ReadAllText(SettingsPath);
                    return System.Text.Json.JsonSerializer.Deserialize<WindowSettings>(json) ?? new WindowSettings();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading window settings: {ex.Message}");
            }
            return new WindowSettings();
        }

        /// <summary>
        /// ウィンドウのサイズを保存します。
        /// </summary>
        /// <param name="width">ウィンドウの幅。</param>
        /// <param name="height">ウィンドウの高さ。</param>
        public static void SaveSettings(int width, int height)
        {
            try
            {
                var settings = new WindowSettings
                {
                    Width = width,
                    Height = height
                };
                var json = System.Text.Json.JsonSerializer.Serialize(settings);
                var directory = Path.GetDirectoryName(SettingsPath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }
                File.WriteAllText(SettingsPath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving window settings: {ex.Message}");
            }
        }

        /// <summary>
        /// ウィンドウに設定を適用します。
        /// </summary>
        /// <param name="window">設定を適用するWindowオブジェクト。</param>
        /// <param name="settings">適用するWindowSettingsオブジェクト。</param>
        public static void ApplySettingsToWindow(Window window, WindowSettings settings)
        {
            try
            {
                var appWindow = window.AppWindow;
                if (appWindow != null)
                {
                    var size = new Windows.Graphics.SizeInt32 { Width = settings.Width, Height = settings.Height };
                    appWindow.Resize(size);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error applying window settings: {ex.Message}");
            }
        }
    }
}
