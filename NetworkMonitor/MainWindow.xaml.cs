using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Threading;

namespace NetworkMonitor
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly ObservableCollection<NetworkConnection> _connections = new();
        private readonly DispatcherTimer _refreshTimer;
        private readonly object _lockObject = new();
        private readonly EnhancedNetworkMonitor _networkMonitor = new();
        private bool _isMonitoring = true;

        public MainWindow()
        {
            InitializeComponent();
            
            // Set up data binding
            ConnectionsList.ItemsSource = _connections;
            
            // Set up timer for refreshing network connections
            _refreshTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(5) // Refresh every 5 seconds (less frequent to avoid freezing)
            };
            _refreshTimer.Tick += RefreshTimer_Tick;
            _refreshTimer.Start();

            // Start monitoring
            Task.Run(() => StartNetworkMonitoring());
            
            // Show admin privileges notice
            CheckAdminPrivileges();
            
            // Add initial test data to show the app is working
            AddInitialTestData();
        }

        private void CheckAdminPrivileges()
        {
            try
            {
                var identity = System.Security.Principal.WindowsIdentity.GetCurrent();
                var principal = new System.Security.Principal.WindowsPrincipal(identity);
                if (!principal.IsInRole(System.Security.Principal.WindowsBuiltInRole.Administrator))
                {
                    StatusText.Text = "ℹ️ Running in standard mode";
                    StatusText.Foreground = System.Windows.Media.Brushes.LightBlue;
                }
                else
                {
                    StatusText.Text = "🔐 Running with admin privileges";
                    StatusText.Foreground = System.Windows.Media.Brushes.LightGreen;
                }
            }
            catch
            {
                StatusText.Text = "Ready to monitor";
                StatusText.Foreground = System.Windows.Media.Brushes.White;
            }
        }

        private void AddInitialTestData()
        {
            // Add some initial data to show the app is working
            var testConnection = new NetworkConnection
            {
                ProcessName = "NetworkMonitor",
                ProcessId = Environment.ProcessId,
                Protocol = "STATUS",
                LocalAddress = "Application",
                RemoteAddress = "Ready",
                State = "Initializing",
                Timestamp = DateTime.Now,
                Url = "🚀 Network Monitor started successfully - monitoring will begin shortly..."
            };
            
            _connections.Add(testConnection);
            UpdateConnectionCount();
        }

        private async void RefreshTimer_Tick(object? sender, EventArgs e)
        {
            if (_isMonitoring)
            {
                await UpdateNetworkConnections();
                UpdateConnectionCount();
            }
        }

        private async Task UpdateNetworkConnections()
        {
            try
            {
                var connections = await _networkMonitor.GetActiveConnectionsWithUrls();
                
                Dispatcher.Invoke(() =>
                {
                    lock (_lockObject)
                    {
                        // Add new connections (limit for performance)
                        var newConnections = connections.Take(15).ToList(); // Further limit to prevent UI overload
                        
                        foreach (var connection in newConnections)
                        {
                            _connections.Insert(0, connection); // Add to beginning for latest first
                        }

                        // Keep only the latest 200 connections for better performance
                        while (_connections.Count > 200)
                        {
                            _connections.RemoveAt(_connections.Count - 1);
                        }

                        // Auto-scroll to top if enabled and there are new connections
                        if (AutoScrollCheckBox.IsChecked == true && ConnectionsList.Items.Count > 0 && newConnections.Any())
                        {
                            ConnectionsList.ScrollIntoView(ConnectionsList.Items[0]);
                        }
                    }
                });

                // Update status
                Dispatcher.Invoke(() =>
                {
                    if (_isMonitoring)
                    {
                        StatusText.Text = $"✅ Active - Found {connections.Count} connections";
                        StatusText.Foreground = System.Windows.Media.Brushes.LightGreen;
                    }
                });
            }
            catch (Exception ex)
            {
                Dispatcher.Invoke(() =>
                {
                    StatusText.Text = $"⚠️ Error: {ex.Message.Substring(0, Math.Min(50, ex.Message.Length))}...";
                    StatusText.Foreground = System.Windows.Media.Brushes.Orange;
                    
                    // Add error information to the list
                    var errorConnection = new NetworkConnection
                    {
                        ProcessName = "NetworkMonitor",
                        ProcessId = Environment.ProcessId,
                        Protocol = "ERROR",
                        LocalAddress = "Application",
                        RemoteAddress = "Error Handler",
                        State = "Error Occurred",
                        Timestamp = DateTime.Now,
                        Url = $"Error: {ex.Message}"
                    };
                    
                    _connections.Insert(0, errorConnection);
                });
                
                Debug.WriteLine($"UpdateNetworkConnections error: {ex}");
            }
        }

        private async Task StartNetworkMonitoring()
        {
            while (_isMonitoring)
            {
                try
                {
                    await Task.Delay(2000); // Monitor every 2 seconds
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Monitoring error: {ex.Message}");
                }
            }
        }

        private void UpdateConnectionCount()
        {
            ConnectionCountText.Text = $"Connections: {_connections.Count}";
        }

        private void StartStopButton_Click(object sender, RoutedEventArgs e)
        {
            if (_isMonitoring)
            {
                _isMonitoring = false;
                _refreshTimer.Stop();
                StartStopButton.Content = "Start";
                StatusText.Text = "Stopped";
                StatusText.Foreground = System.Windows.Media.Brushes.Gray;
            }
            else
            {
                _isMonitoring = true;
                _refreshTimer.Start();
                StartStopButton.Content = "Stop";
                StatusText.Text = "Monitoring...";
                StatusText.Foreground = System.Windows.Media.Brushes.LightGreen;
                Task.Run(() => StartNetworkMonitoring());
            }
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            lock (_lockObject)
            {
                _connections.Clear();
            }
            UpdateConnectionCount();
        }

        private void ContactUsButton_Click(object sender, RoutedEventArgs e)
        {
            var contactWindow = new ContactUsWindow
            {
                Owner = this
            };
            contactWindow.ShowDialog();
        }

        private void GridViewColumnHeader_Click(object sender, RoutedEventArgs e)
        {
            var headerClicked = e.OriginalSource as GridViewColumnHeader;
            if (headerClicked != null && headerClicked.Role != GridViewColumnHeaderRole.Padding)
            {
                // Implement sorting if needed
                // For now, we'll just acknowledge the click
            }
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            _isMonitoring = false;
            _refreshTimer?.Stop();
            base.OnClosing(e);
        }
    }
}