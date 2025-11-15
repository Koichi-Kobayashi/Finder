using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.Storage;
using Finder.Controls;
using WinUIEx;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Finder
{
    /// <summary>
    /// アプリケーションのメインウィンドウを表すクラスです。タブ機能、分割ビュー、ファイル表示などの機能を提供します。
    /// WinUIExの機能を活用して実装されています。
    /// </summary>
    public sealed partial class MainWindow : WinUIEx.WindowEx
    {
        private int _tabCounter = 1;
        private string? _initialPath;

        /// <summary>
        /// MainWindowクラスの新しいインスタンスを初期化します。
        /// </summary>
        public MainWindow() : this(null)
        {
        }

        /// <summary>
        /// 指定された初期パスでMainWindowクラスの新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="initialPath">初期表示するフォルダーのパス。</param>
        public MainWindow(string? initialPath)
        {
            _initialPath = initialPath;
            
            InitializeComponent();
            
            // SystemBackdropを設定
            SystemBackdrop = new Microsoft.UI.Xaml.Media.MicaBackdrop();
            
            // ウィンドウサイズを設定
            var appWindow = AppWindow;
            if (appWindow != null)
            {
                appWindow.Resize(new Windows.Graphics.SizeInt32(1200, 800));
            }
            
            CreateInitialTab();
            Closed += MainWindow_Closed;
        }

        /// <summary>
        /// ウィンドウが閉じられたときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="args">イベントデータ。</param>
        private void MainWindow_Closed(object sender, WindowEventArgs args)
        {
            // タブのクリーンアップ
            CleanupAllTabs();
        }

        /// <summary>
        /// すべてのタブのTabContentControlに対してクリーンアップを実行します。
        /// </summary>
        private void CleanupAllTabs()
        {
            try
            {
                // メインタブビューのすべてのタブをクリーンアップ
                CleanupTabView(MainTabView);
            }
            catch
            {
                // クリーンアップに失敗しても続行
            }
        }

        /// <summary>
        /// 指定されたTabViewのすべてのタブをクリーンアップします。
        /// </summary>
        /// <param name="tabView">クリーンアップするTabView。</param>
        private void CleanupTabView(TabView tabView)
        {
            if (tabView == null) return;

            try
            {
                foreach (var item in tabView.TabItems)
                {
                    if (item is TabViewItem tabItem)
                    {
                        CleanupTabContent(tabItem.Content);
                    }
                }
            }
            catch
            {
                // クリーンアップに失敗しても続行
            }
        }

        /// <summary>
        /// タブのコンテンツをクリーンアップします。
        /// </summary>
        /// <param name="content">クリーンアップするコンテンツ。</param>
        private void CleanupTabContent(object content)
        {
            if (content == null) return;

            try
            {
                if (content is TabContentControl tabContent)
                {
                    // TabContentControlを破棄済みとしてマーク
                    tabContent.MarkAsDisposed();
                }
                else if (content is SplitViewControl splitView)
                {
                    // 分割ビューの場合は、左右のパネルもクリーンアップ
                    CleanupTabContent(splitView.LeftPaneControl?.Content);
                    CleanupTabContent(splitView.RightPaneControl?.Content);
                    
                    // 右側がTabViewの場合は、そのタブもクリーンアップ
                    if (splitView.RightPaneControl?.Content is TabView rightTabView)
                    {
                        CleanupTabView(rightTabView);
                    }
                }
            }
            catch
            {
                // クリーンアップに失敗しても続行
            }
        }


        /// <summary>
        /// 初期タブを作成します。
        /// </summary>
        private void CreateInitialTab()
        {
            var tabContent = new TabContentControl(_initialPath ?? string.Empty);
            var tab = new TabViewItem
            {
                Header = "新しいタブ",
                Content = tabContent,
                IconSource = new Microsoft.UI.Xaml.Controls.SymbolIconSource { Symbol = Symbol.Folder }
            };
            MainTabView.TabItems.Add(tab);
            MainTabView.SelectedItem = tab;
        }

        /// <summary>
        /// タブビューの追加ボタンがクリックされたときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="args">イベントデータ。</param>
        private void TabView_AddTabButtonClick(TabView sender, object args)
        {
            CreateNewTab();
        }

        /// <summary>
        /// 新しいタブメニューアイテムがクリックされたときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="e">イベントデータ。</param>
        private void NewTab_Click(object sender, RoutedEventArgs e)
        {
            CreateNewTab();
        }

        /// <summary>
        /// メインタブビューに新しいタブを作成します。
        /// </summary>
        private void CreateNewTab()
        {
            CreateNewTabInTabView(MainTabView);
        }

        /// <summary>
        /// 指定されたタブビューに新しいタブを作成します。
        /// </summary>
        /// <param name="tabView">タブを追加するTabView。</param>
        private void CreateNewTabInTabView(TabView tabView)
        {
            CreateNewTabInTabView(tabView, null);
        }

        /// <summary>
        /// 指定されたタブビューに、指定されたパスで新しいタブを作成します。
        /// </summary>
        /// <param name="tabView">タブを追加するTabView。</param>
        /// <param name="initialPath">初期表示するフォルダーのパス。nullの場合はユーザーフォルダーを表示します。</param>
        private void CreateNewTabInTabView(TabView tabView, string? initialPath)
        {
            var tabContent = initialPath != null ? new TabContentControl(initialPath) : new TabContentControl();
            var tab = new TabViewItem
            {
                Header = $"タブ {_tabCounter++}",
                Content = tabContent,
                IconSource = new Microsoft.UI.Xaml.Controls.SymbolIconSource { Symbol = Symbol.Folder }
            };
            tabView.TabItems.Add(tab);
            tabView.SelectedItem = tab;
        }

        /// <summary>
        /// 指定されたパスで新しいタブを作成します。
        /// </summary>
        /// <param name="path">初期表示するフォルダーのパス。</param>
        public void CreateNewTabWithPath(string path)
        {
            CreateNewTabInTabView(MainTabView, path);
        }

        /// <summary>
        /// 新しいTabViewインスタンスを作成し、初期タブを追加します。
        /// </summary>
        /// <returns>作成されたTabView。</returns>
        private TabView CreateTabView()
        {
            var tabView = new TabView();
            tabView.AddTabButtonClick += (s, args) => CreateNewTabInTabView(tabView);
            tabView.TabCloseRequested += (s, args) => {
                if (tabView.TabItems.Count > 1)
                {
                    tabView.TabItems.Remove(args.Tab);
                }
            };
            tabView.TabDragStarting += TabView_TabDragStarting;
            tabView.TabDroppedOutside += TabView_TabDroppedOutside;
            
            var initialTab = new TabViewItem
            {
                Header = $"タブ {_tabCounter++}",
                Content = new TabContentControl(),
                IconSource = new Microsoft.UI.Xaml.Controls.SymbolIconSource { Symbol = Symbol.Folder }
            };
            tabView.TabItems.Add(initialTab);
            tabView.SelectedItem = initialTab;
            
            return tabView;
        }

        /// <summary>
        /// タブの閉じるボタンがクリックされたときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="args">イベントデータ。</param>
        private void TabView_TabCloseRequested(TabView sender, TabViewTabCloseRequestedEventArgs args)
        {
            if (MainTabView.TabItems.Count > 1)
            {
                MainTabView.TabItems.Remove(args.Tab);
            }
        }

        /// <summary>
        /// タブのドラッグが開始されたときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="args">イベントデータ。</param>
        private void TabView_TabDragStarting(TabView sender, TabViewTabDragStartingEventArgs args)
        {
            args.Data.Properties.Add("Tab", args.Tab);
        }

        /// <summary>
        /// タブがウィンドウ外にドロップされたときに呼び出されます。新しいウィンドウを作成します。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="args">イベントデータ。</param>
        private async void TabView_TabDroppedOutside(TabView sender, TabViewTabDroppedOutsideEventArgs args)
        {
            var tab = args.Tab as TabViewItem;
            if (tab != null)
            {
                var tabContent = tab.Content;
                var tabHeader = tab.Header?.ToString() ?? "新しいタブ";
                var tabPath = string.Empty;
                
                // タブのコンテンツから現在のパスを取得
                if (tabContent is TabContentControl tabControl)
                {
                    tabPath = tabControl.ViewModel.CurrentPath;
                }
                else if (tabContent is SplitViewControl splitView)
                {
                    // 分割ビューの場合は左側のパスを使用
                    if (splitView.LeftPaneControl.Content is TabContentControl leftTab)
                    {
                        tabPath = leftTab.ViewModel.CurrentPath;
                    }
                }
                
                // 元のタブを削除
                MainTabView.TabItems.Remove(tab);
                
                // 新しいウィンドウを作成
                var newWindow = new MainWindow(tabPath);
                
                // 新しいウィンドウの最初のタブのヘッダーを更新
                if (newWindow.MainTabView.TabItems.Count > 0 && 
                    newWindow.MainTabView.TabItems[0] is TabViewItem firstTab)
                {
                    firstTab.Header = tabHeader;
                }
                
                newWindow.Activate();
            }
        }

        /// <summary>
        /// 分割ビューメニューアイテムがクリックされたときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="e">イベントデータ。</param>
        private void SplitView_Click(object sender, RoutedEventArgs e)
        {
            if (MainTabView.SelectedItem is TabViewItem selectedTab)
            {
                var currentContent = selectedTab.Content;
                
                if (currentContent is SplitViewControl splitView)
                {
                    // 既に分割されている場合は、右側にタブビューを追加
                    if (splitView.RightPaneControl.Content == null)
                    {
                        var rightTabView = CreateTabView();
                        splitView.SetRightPane(rightTabView);
                    }
                    else if (splitView.RightPaneControl.Content is TabView rightTabView)
                    {
                        // 右側のタブビューに新しいタブを追加
                        CreateNewTabInTabView(rightTabView);
                    }
                }
                else if (currentContent is TabContentControl tabContent)
                {
                    // 分割ビューを作成
                    var splitViewControl = new SplitViewControl();
                    
                    // 左側のパネルに現在のパスで新しいTabContentControlを作成
                    var currentPath = tabContent.ViewModel.CurrentPath;
                    var leftTabContent = new TabContentControl(currentPath);
                    splitViewControl.SetLeftPane(leftTabContent);
                    
                    // 右側にタブビューを追加
                    var rightTabView = CreateTabView();
                    splitViewControl.SetRightPane(rightTabView);
                    
                    selectedTab.Content = splitViewControl;
                }
            }
        }

        /// <summary>
        /// 詳細ビューメニューアイテムがクリックされたときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="e">イベントデータ。</param>
        private void ViewDetails_Click(object sender, RoutedEventArgs e)
        {
            SetViewMode("Details");
        }

        /// <summary>
        /// アイコンビューメニューアイテムがクリックされたときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="e">イベントデータ。</param>
        private void ViewIcons_Click(object sender, RoutedEventArgs e)
        {
            SetViewMode("Icons");
        }

        /// <summary>
        /// リストビューメニューアイテムがクリックされたときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="e">イベントデータ。</param>
        private void ViewList_Click(object sender, RoutedEventArgs e)
        {
            SetViewMode("List");
        }

        /// <summary>
        /// 現在のタブの表示モードを設定します。
        /// </summary>
        /// <param name="mode">表示モード（"Details"、"Icons"、"List"のいずれか）。</param>
        private void SetViewMode(string mode)
        {
            if (MainTabView.SelectedItem is TabViewItem selectedTab)
            {
                UpdateViewMode(selectedTab.Content, mode);
            }
        }

        /// <summary>
        /// 指定されたコンテンツの表示モードを更新します。
        /// </summary>
        /// <param name="content">更新するコンテンツ。</param>
        /// <param name="mode">表示モード（"Details"、"Icons"、"List"のいずれか）。</param>
        private void UpdateViewMode(object content, string mode)
        {
            if (content is TabContentControl tabContent)
            {
                tabContent.SetViewMode(mode);
            }
            else if (content is SplitViewControl splitView)
            {
                if (splitView.LeftPaneControl.Content is TabContentControl leftContent)
                {
                    leftContent.SetViewMode(mode);
                }
                if (splitView.RightPaneControl.Content is TabContentControl rightContent)
                {
                    rightContent.SetViewMode(mode);
                }
            }
        }

        /// <summary>
        /// 終了メニューアイテムがクリックされたときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="e">イベントデータ。</param>
        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Exit();
        }
    }
}
