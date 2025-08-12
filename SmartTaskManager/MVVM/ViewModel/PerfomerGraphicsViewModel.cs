using SmartTaskManager.MVVM.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Management;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace SmartTaskManager.MVVM.ViewModel
{
    public class PerfomerGraphicsViewModel : INotifyPropertyChanged
    {
        // This class is a temporary container for data fetched on the background thread
        private class SystemInfoSnapshot
        {
            public List<MINIMIZE_INFORMATION> CpuInfo { get; set; } = new List<MINIMIZE_INFORMATION>();
            public List<MINIMIZE_INFORMATION> GpuInfo { get; set; } = new List<MINIMIZE_INFORMATION>();
            public MINIMIZE_INFORMATION RamInfo { get; set; }
            public List<MINIMIZE_INFORMATION> StorageInfo { get; set; } = new List<MINIMIZE_INFORMATION>();
        }

        public ObservableCollection<MINIMIZE_INFORMATION> CpuInfo { get; set; }
        public ObservableCollection<MINIMIZE_INFORMATION> GpuInfo { get; set; }
        public ObservableCollection<MINIMIZE_INFORMATION> RamInfo { get; set; }
        public ObservableCollection<MINIMIZE_INFORMATION> StorageInfo { get; set; }

        private readonly DispatcherTimer _timer;

        public PerfomerGraphicsViewModel()
        {
            CpuInfo = new ObservableCollection<MINIMIZE_INFORMATION>();
            GpuInfo = new ObservableCollection<MINIMIZE_INFORMATION>();
            RamInfo = new ObservableCollection<MINIMIZE_INFORMATION>();
            StorageInfo = new ObservableCollection<MINIMIZE_INFORMATION>();

            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(3)
            };
            _timer.Tick += Timer_Tick; // Changed to a standard async void handler
            _timer.Start();

            // Load initial data immediately without waiting for the first tick
            Task.Run(async () => await UpdateSystemInfoAsync());
        }

        public void Dispose()
        {
            _timer?.Stop();
        }

        private async void Timer_Tick(object sender, EventArgs e)
        {
            await UpdateSystemInfoAsync();
        }

        // The main logic for updating data
        private async Task UpdateSystemInfoAsync()
        {
            try
            {
                // 1. Fetch all data in the background and wait for it to complete.
                var snapshot = await Task.Run(() => FetchSystemDataOnBackgroundThread());

                // 2. Now on the UI thread, update the collections safely.

                // Update CPU info
                if (CpuInfo.Count == 0)
                {
                    foreach (var item in snapshot.CpuInfo) CpuInfo.Add(item);
                }
                else if (CpuInfo.Count > 0 && snapshot.CpuInfo.Count > 0)
                {
                    CpuInfo[0].CPU_SPEED_ACTIVATED = snapshot.CpuInfo[0].CPU_SPEED_ACTIVATED;
                }

                // Load GPU info only once
                if (GpuInfo.Count == 0)
                {
                    foreach (var item in snapshot.GpuInfo) GpuInfo.Add(item);
                }

                // Update RAM info
                if (RamInfo.Count == 0)
                {
                    if (snapshot.RamInfo != null) RamInfo.Add(snapshot.RamInfo);
                }
                else
                {
                    if (snapshot.RamInfo != null) RamInfo[0].RAM_MEMORY_FREE = snapshot.RamInfo.RAM_MEMORY_FREE;
                }

                // Refresh storage info completely
                StorageInfo.Clear();
                foreach (var item in snapshot.StorageInfo)
                {
                    StorageInfo.Add(item);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error updating system info: {ex.Message}");
            }
        }

        // This method runs ENTIRELY on a background thread. It has no access to the UI.
        private SystemInfoSnapshot FetchSystemDataOnBackgroundThread()
        {
            var snapshot = new SystemInfoSnapshot();

            // --- Get CPU Info ---
            try
            {
                var cpuSearcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT Name, CurrentClockSpeed FROM Win32_Processor");
                foreach (var queryObj in cpuSearcher.Get())
                {
                    snapshot.CpuInfo.Add(new MINIMIZE_INFORMATION
                    {
                        CPU_NAME = queryObj["Name"]?.ToString(),
                        CPU_SPEED_ACTIVATED = queryObj["CurrentClockSpeed"]?.ToString() + " МГц"
                    });
                }
            }
            catch (Exception ex) { Debug.WriteLine($"CPU WMI Error: {ex.Message}"); }


            // --- Get GPU Info ---
            try
            {
                var gpuSearcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT Description FROM Win32_VideoController");
                foreach (var queryObj in gpuSearcher.Get())
                {
                    snapshot.GpuInfo.Add(new MINIMIZE_INFORMATION
                    {
                        GPU_NAME = queryObj["Description"]?.ToString() ?? "Unknown"
                    });
                }
            }
            catch (Exception ex) { Debug.WriteLine($"GPU WMI Error: {ex.Message}"); }


            // --- Get RAM Info (More Efficiently) ---
            try
            {
                var osSearcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT TotalVisibleMemorySize, FreePhysicalMemory FROM Win32_OperatingSystem");
                foreach (var queryObj in osSearcher.Get())
                {
                    // Values are in Kilobytes. Convert to Gigabytes for display.
                    var totalMemoryGB = Convert.ToDouble(queryObj["TotalVisibleMemorySize"]) / (1024.0 * 1024.0);
                    var freeMemoryGB = Convert.ToDouble(queryObj["FreePhysicalMemory"]) / (1024.0 * 1024.0);
                    var usedMemoryGB = totalMemoryGB - freeMemoryGB;

                    snapshot.RamInfo = new MINIMIZE_INFORMATION
                    {
                        RAM_MEMORY_FREE = $"{usedMemoryGB:F2} ГБ из {totalMemoryGB:F2} ГБ"
                    };
                    break; // Only one OS object exists
                }
            }
            catch (Exception ex) { Debug.WriteLine($"RAM WMI Error: {ex.Message}"); }


            // --- Get Storage Info (Corrected & Simplified) ---
            try
            {
                // DriveType 3 = Local Fixed Disk. This is more reliable.
                var diskSearcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_LogicalDisk WHERE DriveType=3");
                foreach (var queryObj in diskSearcher.Get())
                {
                    snapshot.StorageInfo.Add(new MINIMIZE_INFORMATION
                    {
                        STORAGE_TOM = queryObj["Caption"]?.ToString(), // "C:"
                        STORAGE_NAME = queryObj["VolumeName"]?.ToString() ?? "Без имени",
                        STORAGE_FreeSpace = (Convert.ToDouble(queryObj["FreeSpace"]) / (1024 * 1024 * 1024)).ToString("F2") + " ГБ",
                        STORAGE_CAPACITY = (Convert.ToDouble(queryObj["Size"]) / (1024 * 1024 * 1024)).ToString("F2") + " ГБ",
                        STORAGE_TYPE = "Неизвестно",      // Your original method was flawed; this is a safe default.
                        STORAGE_INTERFACE = "Неизвестно" // This is also hard to get reliably and is safer to omit for now.
                    });
                }
            }
            catch (Exception ex) { Debug.WriteLine($"Storage WMI Error: {ex.Message}"); }

            return snapshot;
        }


        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}