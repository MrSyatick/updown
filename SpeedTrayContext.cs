using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Win32;

namespace HizGostergesi
{
    public class SpeedTrayContext : ApplicationContext
    {
        private NotifyIcon _notifyIcon;
        private NetworkMonitor _monitor;
        private ContextMenuStrip _contextMenu;
        private ToolStripMenuItem _startupMenuItem;
        private OverlayForm _overlayForm;

        private const string AppName = "HizGostergesi";

        public SpeedTrayContext()
        {
            _overlayForm = new OverlayForm();
            _overlayForm.Show();

            InitializeContext();
            
            _monitor = new NetworkMonitor();
            _monitor.SpeedsUpdated += Monitor_SpeedsUpdated;
            _monitor.Start();
            
            UpdateIconTitle("Hesaplanıyor...", "Hesaplanıyor...");
        }

        private void InitializeContext()
        {
            _contextMenu = new ContextMenuStrip();
            
            _startupMenuItem = new ToolStripMenuItem("Windows ile Başlat", null, ToggleStartup);
            _startupMenuItem.Checked = IsStartupEnabled();

            var exitMenuItem = new ToolStripMenuItem("Çıkış", null, ExitApp);

            _contextMenu.Items.Add(_startupMenuItem);
            _contextMenu.Items.Add(new ToolStripSeparator());
            _contextMenu.Items.Add(exitMenuItem);

            _notifyIcon = new NotifyIcon
            {
                ContextMenuStrip = _contextMenu,
                Visible = true,
                Text = "Hız Göstergesi Başlıyor..."
            };
        }

        private void Monitor_SpeedsUpdated(object sender, EventArgs e)
        {
            string dl = _monitor.CurrentDownloadSpeedFormatted;
            string ul = _monitor.CurrentUploadSpeedFormatted;

            UpdateIconTitle(dl, ul);
            _overlayForm.UpdateSpeeds(dl, ul);
            
            var newIcon = IconGenerator.CreateSpeedIcon(dl, ul);
            var oldIcon = _notifyIcon.Icon;
            
            _notifyIcon.Icon = newIcon;

            if (oldIcon != null)
            {
                oldIcon.Dispose();
            }
        }

        private void UpdateIconTitle(string down, string up)
        {
            string txt = $"İndirme: {down}/s\nYükleme: {up}/s";
            if (txt.Length > 63) txt = txt.Substring(0, 63); // Text has 63 chars limit
            _notifyIcon.Text = txt;
        }

        private bool IsStartupEnabled()
        {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", false))
            {
                return key?.GetValue(AppName) != null;
            }
        }

        private void ToggleStartup(object sender, EventArgs e)
        {
            bool enable = !_startupMenuItem.Checked;

            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", true))
            {
                if (enable)
                {
                    key?.SetValue(AppName, Application.ExecutablePath);
                }
                else
                {
                    key?.DeleteValue(AppName, false);
                }
            }

            _startupMenuItem.Checked = enable;
        }

        private void ExitApp(object sender, EventArgs e)
        {
            _monitor.Stop();
            _notifyIcon.Visible = false;
            _notifyIcon.Icon?.Dispose();
            _notifyIcon.Dispose();
            Application.Exit();
        }
    }
}
