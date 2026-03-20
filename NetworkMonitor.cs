using System;
using System.Diagnostics;
using System.Linq;
using System.Net.NetworkInformation;
using System.Timers;

namespace HizGostergesi
{
    public class NetworkMonitor
    {
        private long _previousBytesSent = 0;
        private long _previousBytesReceived = 0;
        private System.Timers.Timer _timer;

        public string CurrentUploadSpeedFormatted { get; private set; } = "0 B/s";
        public string CurrentDownloadSpeedFormatted { get; private set; } = "0 B/s";

        public event EventHandler SpeedsUpdated;

        public NetworkMonitor()
        {
            UpdateInitialStats();
            _timer = new System.Timers.Timer(1000); // 1 saniyelik güncelleme
            _timer.Elapsed += Timer_Elapsed;
        }

        public void Start() => _timer.Start();
        public void Stop() => _timer.Stop();

        private void UpdateInitialStats()
        {
            var interfaces = NetworkInterface.GetAllNetworkInterfaces()
                .Where(n => n.OperationalStatus == OperationalStatus.Up && n.NetworkInterfaceType != NetworkInterfaceType.Loopback);

            _previousBytesSent = interfaces.Sum(i => i.GetIPStatistics().BytesSent);
            _previousBytesReceived = interfaces.Sum(i => i.GetIPStatistics().BytesReceived);
        }

        private void Timer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            var interfaces = NetworkInterface.GetAllNetworkInterfaces()
                .Where(n => n.OperationalStatus == OperationalStatus.Up && n.NetworkInterfaceType != NetworkInterfaceType.Loopback);

            long currentBytesSent = interfaces.Sum(i => i.GetIPStatistics().BytesSent);
            long currentBytesReceived = interfaces.Sum(i => i.GetIPStatistics().BytesReceived);

            long bytesSentPerSec = currentBytesSent - _previousBytesSent;
            long bytesReceivedPerSec = currentBytesReceived - _previousBytesReceived;

            if (bytesSentPerSec < 0) bytesSentPerSec = 0;
            if (bytesReceivedPerSec < 0) bytesReceivedPerSec = 0;

            CurrentUploadSpeedFormatted = FormatBytes(bytesSentPerSec);
            CurrentDownloadSpeedFormatted = FormatBytes(bytesReceivedPerSec);

            _previousBytesSent = currentBytesSent;
            _previousBytesReceived = currentBytesReceived;

            SpeedsUpdated?.Invoke(this, EventArgs.Empty);
        }

        private string FormatBytes(long bytes)
        {
            if (bytes >= 1024 * 1024 * 1024)
                return (bytes / 1024.0 / 1024.0 / 1024.0).ToString("0.0") + " G";
            if (bytes >= 1024 * 1024)
                return (bytes / 1024.0 / 1024.0).ToString("0.0") + " M";
            if (bytes >= 1024)
                return (bytes / 1024.0).ToString("0") + " K";
            
            return bytes.ToString("0") + " B";
        }
    }
}
