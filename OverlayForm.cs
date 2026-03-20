using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace HizGostergesi
{
    public class OverlayForm : Form
    {
        private Label lblDownload;
        private Label lblUpload;
        private ContextMenuStrip _contextMenu;
        private float _currentFontSize = 8.5f;
        private System.Windows.Forms.Timer _topmostTimer;
        private bool _isDragging = false;

        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);
        
        static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
        const uint SWP_NOMOVE = 0x0002;
        const uint SWP_NOSIZE = 0x0001;
        const uint SWP_NOACTIVATE = 0x0010; 

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        // Farenin sol tuşuna basılı tutulduğunu anlık yakalamak için WINAPI
        [DllImport("user32.dll")]
        static extern short GetAsyncKeyState(int vKey);
        const int VK_LBUTTON = 0x01;

        public OverlayForm()
        {
            InitializeComponent();
            SetStartingPosition();
        }

        private void InitializeComponent()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.ShowInTaskbar = false;
            this.TopMost = true;
            this.BackColor = Color.Black; 
            this.TransparencyKey = Color.Black; 
            
            // Titremeyi önlemek için çift tamponlama
            this.DoubleBuffered = true;

            this.StartPosition = FormStartPosition.Manual;

            _contextMenu = new ContextMenuStrip();
            var mnuIncrease = new ToolStripMenuItem("Yazıyı Büyüt (+)", null, (s, e) => ChangeFontSize(1f));
            var mnuDecrease = new ToolStripMenuItem("Yazıyı Küçült (-)", null, (s, e) => ChangeFontSize(-1f));
            var mnuExit = new ToolStripMenuItem("Kapat", null, (s, e) => Application.Exit());
            
            _contextMenu.Items.Add(mnuIncrease);
            _contextMenu.Items.Add(mnuDecrease);
            _contextMenu.Items.Add(new ToolStripSeparator());
            _contextMenu.Items.Add(mnuExit);
            this.ContextMenuStrip = _contextMenu;

            Font labelFont = new Font("Segoe UI Semibold", _currentFontSize);

            lblDownload = new Label
            {
                Text = "↓ 0 B/s",
                ForeColor = Color.SpringGreen,
                BackColor = Color.Transparent,
                Font = labelFont,
                AutoSize = false, // AutoSize kapatıldı, boyut artık asla oynamayacak
                Cursor = Cursors.SizeAll,
                ContextMenuStrip = _contextMenu,
                TextAlign = ContentAlignment.MiddleLeft
            };

            lblUpload = new Label
            {
                Text = "↑ 0 B/s",
                ForeColor = Color.DeepSkyBlue,
                BackColor = Color.Transparent,
                Font = labelFont,
                AutoSize = false, // AutoSize kapatıldı
                Cursor = Cursors.SizeAll,
                ContextMenuStrip = _contextMenu,
                TextAlign = ContentAlignment.MiddleLeft
            };

            this.Controls.Add(lblDownload);
            this.Controls.Add(lblUpload);

            this.MouseDown += OverlayForm_MouseDown;
            lblDownload.MouseDown += OverlayForm_MouseDown;
            lblUpload.MouseDown += OverlayForm_MouseDown;
            
            this.MouseWheel += OverlayForm_MouseWheel;

            UpdateLayoutForFont();

            _topmostTimer = new System.Windows.Forms.Timer();
            _topmostTimer.Interval = 200; 
            _topmostTimer.Tick += (s, e) => {
                if (_isDragging || IsLeftMouseDown()) return;
                SetWindowPos(this.Handle, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE);
            };
            _topmostTimer.Start();
        }

        private bool IsLeftMouseDown()
        {
            // Eğer sol tık basılıysa anında True döner
            return (GetAsyncKeyState(VK_LBUTTON) & 0x8000) != 0;
        }

        private void OverlayForm_MouseWheel(object sender, MouseEventArgs e)
        {
            if (e.Delta > 0) ChangeFontSize(1f);
            else if (e.Delta < 0) ChangeFontSize(-1f);
        }

        private void ChangeFontSize(float delta)
        {
            _currentFontSize += delta;
            
            if (_currentFontSize < 5f) _currentFontSize = 5f;
            if (_currentFontSize > 36f) _currentFontSize = 36f;
            
            var f = new Font("Segoe UI Semibold", _currentFontSize);
            lblDownload.Font = f;
            lblUpload.Font = f;
            
            UpdateLayoutForFont();
        }

        private void UpdateLayoutForFont()
        {
            // Sabit alan Genişliği (Kullanıcının isteğiyle çok hafif, ideal bir ayraç boşluğu bırakıldı)
            int sectionWidth = (int)(_currentFontSize * 7.5f); 
            if (sectionWidth < 50) sectionWidth = 50; 
            
            int sectionHeight = (int)(_currentFontSize * 2f) + 10;

            lblDownload.Location = new Point(0, 0);
            lblDownload.Size = new Size(sectionWidth, sectionHeight);

            lblUpload.Location = new Point(sectionWidth, 0);
            // Yükleme kısmı ekran dışına taşmasın diye ufak bir güvenlik (+10)
            lblUpload.Size = new Size(sectionWidth + 10, sectionHeight);
            
            this.Height = sectionHeight;
            this.Width = (sectionWidth * 2) + 10;
        }

        private void SetStartingPosition()
        {
            var bounds = Screen.PrimaryScreen.Bounds;
            var workArea = Screen.PrimaryScreen.WorkingArea;
            
            int taskbarHeight = bounds.Bottom - workArea.Bottom;
            int x = (bounds.Width - this.Width) / 2;
            int y = bounds.Bottom - this.Height; 
            
            if (taskbarHeight > 0)
            {
                y = workArea.Bottom + (taskbarHeight - this.Height) / 2;
            }
            
            this.Location = new Point(x, y);
            UpdateLayoutForFont();
        }

        private void OverlayForm_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _isDragging = true;
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
                _isDragging = false;
            }
        }

        protected override void OnLocationChanged(EventArgs e)
        {
            base.OnLocationChanged(e);
            
            var bounds = SystemInformation.VirtualScreen; 
            bool snapped = false;
            int newX = this.Left;
            int newY = this.Top;

            if (this.Right < bounds.Left + 30) { newX = bounds.Left - this.Width + 30; snapped = true; }
            if (this.Left > bounds.Right - 30) { newX = bounds.Right - 30; snapped = true; }
            if (this.Bottom < bounds.Top + 15) { newY = bounds.Top - this.Height + 15; snapped = true; }
            if (this.Top > bounds.Bottom - 15) { newY = bounds.Bottom - 15; snapped = true; }

            if (snapped)
            {
                this.Location = new Point(newX, newY);
            }
        }

        public void UpdateSpeeds(string down, string up)
        {
            // Dünyanın en kesin çözümü: Eğer fare tıklanıyorsa veya sürükleniyorsa GÜNCELLEMEYİ REDDET!
            if (_isDragging || IsLeftMouseDown()) return;

            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => UpdateSpeeds(down, up)));
                return;
            }

            lblDownload.Text = "↓ " + down + "/s";
            lblUpload.Text = "↑ " + up + "/s";
        }
    }
}
