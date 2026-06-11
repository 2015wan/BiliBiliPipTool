using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using BiliBiliPipTool.Native;
using BiliBiliPipTool.Audio;

namespace BiliBiliPipTool.UI
{
    public partial class PipWindow : Window
    {
        private readonly IntPtr _targetHwnd;
        private readonly DwmApi.RECT _sourceRect;
        private IntPtr _thumbnailId = IntPtr.Zero;
        private double _currentOpacity = 1.0;
        private bool _isHidden = false;
        private double _scale = 1.0;

        private HotkeyManager? _hotkeyManager;
        private readonly AudioController _audioController;

        // Hotkey IDs
        private int _hkHideId;
        private int _hkShowId;
        private int _hkOpDecId;
        private int _hkOpIncId;
        private int _hkOpMinId;
        private int _hkOpMaxId;

        public PipWindow(IntPtr targetHwnd, DwmApi.RECT sourceRect)
        {
            InitializeComponent();
            _targetHwnd = targetHwnd;
            _sourceRect = sourceRect;
            _audioController = new AudioController();

            this.Width = sourceRect.Right - sourceRect.Left;
            this.Height = sourceRect.Bottom - sourceRect.Top;
            
            // Initial position (bottom right corner for example)
            this.Left = SystemParameters.WorkArea.Width - this.Width - 20;
            this.Top = SystemParameters.WorkArea.Height - this.Height - 20;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            RegisterThumbnail();
            SetupHotkeys();
        }

        private void RegisterThumbnail()
        {
            IntPtr myHwnd = new WindowInteropHelper(this).Handle;
            int hr = DwmApi.DwmRegisterThumbnail(myHwnd, _targetHwnd, out _thumbnailId);
            if (hr == 0 && _thumbnailId != IntPtr.Zero)
            {
                UpdateThumbnail();
            }
            else
            {
                MessageBox.Show("DWM 缩略图创建失败，请确认目标窗口没有最小化，并且系统已启用桌面窗口管理器。", "创建失败", MessageBoxButton.OK, MessageBoxImage.Warning);
                Close();
            }
        }

        private void UpdateThumbnail()
        {
            if (_thumbnailId == IntPtr.Zero) return;

            DwmApi.DWM_THUMBNAIL_PROPERTIES props = new DwmApi.DWM_THUMBNAIL_PROPERTIES();
            props.dwFlags = DwmApi.DWM_TNP_VISIBLE | DwmApi.DWM_TNP_RECTDEST | DwmApi.DWM_TNP_OPACITY | DwmApi.DWM_TNP_RECTSRC;
            props.fVisible = true;
            props.opacity = (byte)(255 * _currentOpacity);
            props.rcDestination = new DwmApi.RECT(0, 0, (int)this.Width, (int)this.Height);
            props.rcSource = _sourceRect;

            DwmApi.DwmUpdateThumbnailProperties(_thumbnailId, ref props);
        }

        private void SetupHotkeys()
        {
            IntPtr myHwnd = new WindowInteropHelper(this).Handle;
            _hotkeyManager = new HotkeyManager(myHwnd);
            _hotkeyManager.HotkeyPressed += HotkeyManager_HotkeyPressed;

            uint mod = HotkeyManager.MOD_CONTROL | HotkeyManager.MOD_ALT | HotkeyManager.MOD_NOREPEAT;
            
            // 注册快捷键 (需根据实际 Virtual Key Codes 替换)
            // H = 0x48, R = 0x52, [ = 0xDB, ] = 0xDD, M = 0x4D, N = 0x4E
            _hkHideId = _hotkeyManager.RegisterHotKey(mod, 0x48); // Ctrl+Alt+H
            _hkShowId = _hotkeyManager.RegisterHotKey(mod, 0x52); // Ctrl+Alt+R
            _hkOpDecId = _hotkeyManager.RegisterHotKey(mod, 0xDB); // Ctrl+Alt+[
            _hkOpIncId = _hotkeyManager.RegisterHotKey(mod, 0xDD); // Ctrl+Alt+]
            _hkOpMinId = _hotkeyManager.RegisterHotKey(mod, 0x4D); // Ctrl+Alt+M
            _hkOpMaxId = _hotkeyManager.RegisterHotKey(mod, 0x4E); // Ctrl+Alt+N
        }

        private void HotkeyManager_HotkeyPressed(object? sender, int id)
        {
            if (id == _hkHideId && !_isHidden)
            {
                _isHidden = true;
                this.Visibility = Visibility.Hidden;
                _audioController.MuteSystem();
            }
            else if (id == _hkShowId && _isHidden)
            {
                _isHidden = false;
                this.Visibility = Visibility.Visible;
                _audioController.UnmuteSystem();
            }
            else if (id == _hkOpDecId)
            {
                _currentOpacity = Math.Max(0.1, _currentOpacity - 0.1);
                UpdateThumbnail();
            }
            else if (id == _hkOpIncId)
            {
                _currentOpacity = Math.Min(1.0, _currentOpacity + 0.1);
                UpdateThumbnail();
            }
            else if (id == _hkOpMinId)
            {
                _currentOpacity = 0.3;
                UpdateThumbnail();
            }
            else if (id == _hkOpMaxId)
            {
                _currentOpacity = 1.0;
                UpdateThumbnail();
            }
        }

        private void Window_MouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (e.Delta > 0)
            {
                _scale += 0.1;
            }
            else
            {
                _scale = Math.Max(0.2, _scale - 0.1);
            }

            int origWidth = _sourceRect.Right - _sourceRect.Left;
            int origHeight = _sourceRect.Bottom - _sourceRect.Top;

            this.Width = origWidth * _scale;
            this.Height = origHeight * _scale;

            UpdateThumbnail();
        }

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            this.DragMove();
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            if (_thumbnailId != IntPtr.Zero)
            {
                DwmApi.DwmUnregisterThumbnail(_thumbnailId);
                _thumbnailId = IntPtr.Zero;
            }
            _hotkeyManager?.Dispose();
            _audioController.Dispose();
        }
    }
}
