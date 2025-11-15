using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Windows.Foundation;

namespace Finder.Controls
{
    /// <summary>
    /// 水平方向に分割されたビューを表示するコントロールです。左右のパネルをリサイズできます。
    /// </summary>
    public sealed partial class SplitViewControl : UserControl
    {
        /// <summary>
        /// 左側のパネルコントロールを取得します。
        /// </summary>
        public ContentControl LeftPaneControl => LeftPane;
        
        /// <summary>
        /// 右側のパネルコントロールを取得します。
        /// </summary>
        public ContentControl RightPaneControl => RightPane;

        private bool _isResizing = false;
        private double _initialMousePosition;
        private double _initialLeftWidth;

        /// <summary>
        /// SplitViewControlクラスの新しいインスタンスを初期化します。
        /// </summary>
        public SplitViewControl()
        {
            InitializeComponent();
            SplitterBorder.PointerEntered += SplitterBorder_PointerEntered;
            SplitterBorder.PointerExited += SplitterBorder_PointerExited;
        }

        /// <summary>
        /// スプリッターにポインターが入ったときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="e">イベントデータ。</param>
        private void SplitterBorder_PointerEntered(object sender, PointerRoutedEventArgs e)
        {
            // カーソルを変更（WinUI3では直接設定できないため、実装を簡略化）
        }

        /// <summary>
        /// スプリッターからポインターが出たときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="e">イベントデータ。</param>
        private void SplitterBorder_PointerExited(object sender, PointerRoutedEventArgs e)
        {
            // カーソルを元に戻す
        }

        /// <summary>
        /// 左側のパネルに要素を設定します。
        /// </summary>
        /// <param name="element">設定するUI要素。</param>
        public void SetLeftPane(UIElement element)
        {
            LeftPane.Content = element;
        }

        /// <summary>
        /// 右側のパネルに要素を設定します。
        /// </summary>
        /// <param name="element">設定するUI要素。</param>
        public void SetRightPane(UIElement element)
        {
            RightPane.Content = element;
        }

        /// <summary>
        /// 右側のパネルをクリアします。
        /// </summary>
        public void ClearRightPane()
        {
            RightPane.Content = null;
        }

        /// <summary>
        /// スプリッターが押されたときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="e">イベントデータ。</param>
        private void Splitter_PointerPressed(object sender, PointerRoutedEventArgs e)
        {
            _isResizing = true;
            _initialMousePosition = e.GetCurrentPoint(this).Position.X;
            if (Content is Grid grid && grid.ColumnDefinitions.Count > 0)
            {
                var leftColumn = grid.ColumnDefinitions[0];
                _initialLeftWidth = leftColumn.Width.IsAbsolute ? leftColumn.Width.Value : (ActualWidth > 0 ? ActualWidth / 2 : 400);
            }
            else
            {
                _initialLeftWidth = ActualWidth > 0 ? ActualWidth / 2 : 400;
            }
            ((UIElement)sender).CapturePointer(e.Pointer);
        }

        /// <summary>
        /// スプリッターが移動されたときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="e">イベントデータ。</param>
        private void Splitter_PointerMoved(object sender, PointerRoutedEventArgs e)
        {
            if (_isResizing && ActualWidth > 0)
            {
                var currentPosition = e.GetCurrentPoint(this).Position.X;
                var delta = currentPosition - _initialMousePosition;
                var newWidth = _initialLeftWidth + delta;

                if (newWidth > 100 && newWidth < ActualWidth - 100)
                {
                    if (Content is Grid grid && grid.ColumnDefinitions.Count > 0)
                    {
                        var leftColumn = grid.ColumnDefinitions[0];
                        leftColumn.Width = new GridLength(newWidth);
                    }
                }
            }
        }

        /// <summary>
        /// スプリッターが離されたときに呼び出されます。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="e">イベントデータ。</param>
        private void Splitter_PointerReleased(object sender, PointerRoutedEventArgs e)
        {
            _isResizing = false;
            ((UIElement)sender).ReleasePointerCapture(e.Pointer);
        }
    }
}
