using System;
using System.ComponentModel;

namespace NetworkMonitor
{
    public class NetworkConnection : INotifyPropertyChanged
    {
        private string _processName = string.Empty;
        private string _url = string.Empty;
        private string _localAddress = string.Empty;
        private string _remoteAddress = string.Empty;
        private string _protocol = string.Empty;
        private string _state = string.Empty;
        private DateTime _timestamp;
        private int _processId;

        public string ProcessName
        {
            get => _processName;
            set
            {
                _processName = value;
                OnPropertyChanged(nameof(ProcessName));
            }
        }

        public string Url
        {
            get => _url;
            set
            {
                _url = value;
                OnPropertyChanged(nameof(Url));
            }
        }

        public string LocalAddress
        {
            get => _localAddress;
            set
            {
                _localAddress = value;
                OnPropertyChanged(nameof(LocalAddress));
            }
        }

        public string RemoteAddress
        {
            get => _remoteAddress;
            set
            {
                _remoteAddress = value;
                OnPropertyChanged(nameof(RemoteAddress));
            }
        }

        public string Protocol
        {
            get => _protocol;
            set
            {
                _protocol = value;
                OnPropertyChanged(nameof(Protocol));
            }
        }

        public string State
        {
            get => _state;
            set
            {
                _state = value;
                OnPropertyChanged(nameof(State));
            }
        }

        public DateTime Timestamp
        {
            get => _timestamp;
            set
            {
                _timestamp = value;
                OnPropertyChanged(nameof(Timestamp));
                OnPropertyChanged(nameof(TimestampString));
            }
        }

        public string TimestampString => Timestamp.ToString("HH:mm:ss.fff");

        public int ProcessId
        {
            get => _processId;
            set
            {
                _processId = value;
                OnPropertyChanged(nameof(ProcessId));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}