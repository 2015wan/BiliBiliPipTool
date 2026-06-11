using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Interop;

namespace BiliBiliPipTool.Native
{
    public class HotkeyManager : IDisposable
    {
        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        public const int WM_HOTKEY = 0x0312;

        public const uint MOD_ALT = 0x0001;
        public const uint MOD_CONTROL = 0x0002;
        public const uint MOD_SHIFT = 0x0004;
        public const uint MOD_WIN = 0x0008;
        public const uint MOD_NOREPEAT = 0x4000;

        private readonly IntPtr _hWnd;
        private HwndSource? _source;
        private int _currentId;
        private readonly HashSet<int> _registeredIds = new();

        public event EventHandler<int>? HotkeyPressed;

        public HotkeyManager(IntPtr hWnd)
        {
            _hWnd = hWnd;
            _source = HwndSource.FromHwnd(hWnd);
            _source.AddHook(HwndHook);
        }

        public int RegisterHotKey(uint modifiers, uint key)
        {
            _currentId++;
            if (RegisterHotKey(_hWnd, _currentId, modifiers, key))
            {
                _registeredIds.Add(_currentId);
                return _currentId;
            }
            return -1;
        }

        public void UnregisterHotKey(int id)
        {
            if (_registeredIds.Remove(id))
            {
                UnregisterHotKey(_hWnd, id);
            }
        }

        private IntPtr HwndHook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == WM_HOTKEY)
            {
                int id = wParam.ToInt32();
                HotkeyPressed?.Invoke(this, id);
                handled = true;
            }
            return IntPtr.Zero;
        }

        public void Dispose()
        {
            foreach (int id in _registeredIds)
            {
                UnregisterHotKey(_hWnd, id);
            }
            _registeredIds.Clear();

            if (_source != null)
            {
                _source.RemoveHook(HwndHook);
                _source = null;
            }
        }
    }
}
