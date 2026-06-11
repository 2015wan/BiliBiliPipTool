using System;
using System.Windows;
using BiliBiliPipTool.UI;

namespace BiliBiliPipTool
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void StartSelection_Click(object sender, RoutedEventArgs e)
        {
            // 隐藏主窗口
            this.Hide();

            // 启动选择遮罩层
            SelectionOverlayWindow overlay = new SelectionOverlayWindow();
            overlay.ShowDialog();

            if (overlay.IsSelectionConfirmed)
            {
                // 创建并显示小窗
                PipWindow pipWindow = new PipWindow(overlay.SelectedHwnd, overlay.SelectedRect);
                pipWindow.Show();
                pipWindow.Closed += (s, args) => this.Show(); // 小窗关闭时显示主窗口
            }
            else
            {
                // 取消选择，显示主窗口
                this.Show();
            }
        }
    }
}
