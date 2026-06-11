using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace BiliBiliPipTool.UI
{
    public partial class SelectionOverlayWindow : Window
    {
        public bool IsSelectionConfirmed { get; private set; }
        public IntPtr SelectedHwnd { get; private set; }
        public Native.DwmApi.RECT SelectedRect { get; private set; }

        private bool _isSelecting = false;
        private Point _startPoint;
        private Point _endPoint;

        [DllImport("user32.dll")]
        private static extern IntPtr WindowFromPoint(POINT p);

        [DllImport("user32.dll")]
        private static extern IntPtr GetAncestor(IntPtr hwnd, uint gaFlags);
        private const uint GA_ROOT = 2;

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetWindowRect(IntPtr hWnd, out Native.DwmApi.RECT lpRect);

        // 第一次点击选择目标窗口，第二次拖拽框选目标窗口内的显示区域。
        private bool _hasSelectedWindow = false;

        public SelectionOverlayWindow()
        {
            InitializeComponent();
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                if (!_hasSelectedWindow)
                {
                    // 获取目标窗口
                    var pos = GetMousePosition();
                    this.Hide(); // 暂时隐藏以获取下方的窗口
                    System.Threading.Thread.Sleep(50); // 给系统一点时间更新
                    IntPtr hwndUnderMouse = WindowFromPoint(new POINT { X = (int)pos.X, Y = (int)pos.Y });
                    SelectedHwnd = GetAncestor(hwndUnderMouse, GA_ROOT);
                    if (SelectedHwnd == IntPtr.Zero) SelectedHwnd = hwndUnderMouse;
                    
                    this.Show();
                    _hasSelectedWindow = true;
                    return;
                }
                else
                {
                    _isSelecting = true;
                    _startPoint = e.GetPosition(OverlayCanvas);
                    Canvas.SetLeft(SelectionRectangle, _startPoint.X);
                    Canvas.SetTop(SelectionRectangle, _startPoint.Y);
                    SelectionRectangle.Width = 0;
                    SelectionRectangle.Height = 0;
                    SelectionRectangle.Visibility = Visibility.Visible;
                }
            }
        }

        private void Window_MouseMove(object sender, MouseEventArgs e)
        {
            if (_isSelecting)
            {
                Point currentPoint = e.GetPosition(OverlayCanvas);
                double x = Math.Min(_startPoint.X, currentPoint.X);
                double y = Math.Min(_startPoint.Y, currentPoint.Y);
                double width = Math.Abs(_startPoint.X - currentPoint.X);
                double height = Math.Abs(_startPoint.Y - currentPoint.Y);

                Canvas.SetLeft(SelectionRectangle, x);
                Canvas.SetTop(SelectionRectangle, y);
                SelectionRectangle.Width = width;
                SelectionRectangle.Height = height;
            }
        }

        private void Window_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (_isSelecting)
            {
                _isSelecting = false;
                _endPoint = e.GetPosition(OverlayCanvas);

                if (SelectedHwnd != IntPtr.Zero && SelectionRectangle.Width > 10 && SelectionRectangle.Height > 10)
                {
                    // 计算相对于目标窗口的客户区坐标
                    Native.DwmApi.RECT targetWindowRect;
                    GetWindowRect(SelectedHwnd, out targetWindowRect);

                    double x = Canvas.GetLeft(SelectionRectangle);
                    double y = Canvas.GetTop(SelectionRectangle);
                    
                    // 这里简化处理，直接使用屏幕坐标差值作为相对坐标（假设没有 DPI 缩放问题）
                    // 实际情况可能需要 ClientToScreen 等转换
                    SelectedRect = new Native.DwmApi.RECT(
                        (int)x - targetWindowRect.Left,
                        (int)y - targetWindowRect.Top,
                        (int)(x + SelectionRectangle.Width) - targetWindowRect.Left,
                        (int)(y + SelectionRectangle.Height) - targetWindowRect.Top
                    );

                    IsSelectionConfirmed = true;
                    this.Close();
                }
                else
                {
                    // 重置
                    SelectionRectangle.Visibility = Visibility.Collapsed;
                    _hasSelectedWindow = false;
                }
            }
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                IsSelectionConfirmed = false;
                this.Close();
            }
        }

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetCursorPos(out POINT lpPoint);

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            public int X;
            public int Y;
        }

        private Point GetMousePosition()
        {
            POINT p;
            GetCursorPos(out p);
            return new Point(p.X, p.Y);
        }
    }
}
