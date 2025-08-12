using SmartTaskManager.MVVM.Model;
using System;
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
        private double _freeMemory;
        private double _totalMemory;
        private ObservableCollection<MINIMIZE_INFORMATION> _cpuInfo;
        private ObservableCollection<MINIMIZE_INFORMATION> _gpuInfo;
        private ObservableCollection<MINIMIZE_INFORMATION> _storageInfo;
        private ObservableCollection<MINIMIZE_INFORMATION> _ramSizeInfo;
        private readonly DispatcherTimer _timer;

        public ObservableCollection<MINIMIZE_INFORMATION> CpuInfo
        {
            get => _cpuInfo;
            set { _cpuInfo = value; OnPropertyChanged(); }
        }

        public ObservableCollection<MINIMIZE_INFORMATION> GpuInfo
        {
            get => _gpuInfo;
            set { _gpuInfo = value; OnPropertyChanged(); }
        }

        public ObservableCollection<MINIMIZE_INFORMATION> RamInfo
        {
            get => _ramSizeInfo;
            set { _ramSizeInfo = value; OnPropertyChanged(); }
        }

        public ObservableCollection<MINIMIZE_INFORMATION> StorageInfo
        {
            get => _storageInfo;
            set { _storageInfo = value; OnPropertyChanged(); }
        }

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
            _timer.Tick += async (s, e) => await Timer_TickAsync();
            _timer.Start();

            
            Task.Run(() => LoadCpuInformationAsync()).GetAwaiter().GetResult();
        }

        private async Task Timer_TickAsync()
        {
            await LoadCpuInformationAsync();
        }

        private async Task LoadCpuInformationAsync()
        {
            try
            {
                
                await Task.Run(async () =>
                {
                  
                    if (CpuInfo.Count == 0)
                    {
                        var cpuSearcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_Processor");
                        foreach (ManagementObject queryObj in cpuSearcher.Get())
                        {
                            CpuInfo.Add(new MINIMIZE_INFORMATION
                            {
                                CPU_NAME = queryObj["Name"]?.ToString(),
                                CPU_SPEED_ACTIVATED = queryObj["CurrentClockSpeed"]?.ToString() + " MHz"
                            });
                        }
                    }

                    if (GpuInfo.Count == 0)
                    {
                        var gpuSearcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_VideoController");
                        foreach (ManagementObject queryObj in gpuSearcher.Get())
                        {
                            GpuInfo.Add(new MINIMIZE_INFORMATION
                            {
                                GPU_NAME = queryObj["Description"]?.ToString() ?? "Unknown"
                            });
                        }
                    }

                   
                    var ramFreeSearcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_ComputerSystem");
                    foreach (ManagementObject queryObj in ramFreeSearcher.Get())
                    {
                        _totalMemory = Convert.ToDouble(queryObj["TotalPhysicalMemory"]) / (1024 * 1024 * 1024);
                    }

                    var ramTotalSearcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_OperatingSystem");
                    foreach (ManagementObject queryObj in ramTotalSearcher.Get())
                    {
                        _freeMemory = Convert.ToDouble(queryObj["FreePhysicalMemory"]) / (1024 * 1024);
                    }

                   
                    await Dispatcher.CurrentDispatcher.InvokeAsync(() =>
                    {
                        RamInfo.Clear();
                        RamInfo.Add(new MINIMIZE_INFORMATION
                        {
                            RAM_MEMORY_FREE = $"{Math.Round(_totalMemory - _freeMemory, 2)} из {Math.Round(_totalMemory, 2)}"
                        });
                    });

                   
                    var diskSearcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_Volume WHERE DriveLetter IS NOT NULL");
                    var storageList = new ObservableCollection<MINIMIZE_INFORMATION>();
                    foreach (ManagementObject queryObj in diskSearcher.Get())
                    {
                        var (interfaceType, mediaType) = await Task.Run(() => HDD_INTERFACE_AND_TYPE(queryObj["DeviceId"]?.ToString() ?? ""));
                        storageList.Add(new MINIMIZE_INFORMATION
                        {
                            STORAGE_NAME = queryObj["Label"]?.ToString() ?? "Нет названия",
                            STORAGE_FreeSpace = queryObj["FreeSpace"] != null ? (Convert.ToDouble(queryObj["FreeSpace"]) / (1024 * 1024 * 1024)).ToString("F2") : "Неизвестно",
                            STORAGE_CAPACITY = queryObj["Capacity"] != null ? (Convert.ToDouble(queryObj["Capacity"]) / (1024 * 1024 * 1024)).ToString("F2") : "Неизвестно",
                            STORAGE_TOM = queryObj["Caption"]?.ToString() ?? "Нет названия",
                            STORAGE_TYPE = mediaType,
                            STORAGE_INTERFACE = interfaceType
                        });
                    }

                    
                    await Dispatcher.CurrentDispatcher.InvokeAsync(() =>
                    {
                        StorageInfo.Clear();
                        foreach (var item in storageList)
                        {
                            StorageInfo.Add(item);
                        }
                    });
                });
            }
            catch (ManagementException ex)
            {
                Debug.WriteLine($"Ошибка WMI: {ex.Message}");
            }
        }

        private (string, string) HDD_INTERFACE_AND_TYPE(string HDD_TOM_IDENTIFICATE)
        {
            string interfaceType = "Неизвестно";
            string mediaTypeStr = "Неизвестно";

            try
            {
                if (string.IsNullOrEmpty(HDD_TOM_IDENTIFICATE))
                {
                    Debug.WriteLine("DeviceId пустой или null");
                    return (interfaceType, mediaTypeStr);
                }

                string query = $"SELECT * FROM MSFT_PhysicalDisk";
                var searcherPhysical = new ManagementObjectSearcher("root\\Microsoft\\Windows\\Storage", query);

                foreach (ManagementObject disk in searcherPhysical.Get())
                {
                    ushort mediaType = Convert.ToUInt16(disk["MediaType"] ?? 0);
                    ushort busType = Convert.ToUInt16(disk["BusType"] ?? 0);

                    mediaTypeStr = mediaType switch
                    {
                        3 => "HDD",
                        4 => "SSD",
                        5 => "SCM",
                        _ => "Неизвестно"
                    };

                    interfaceType = busType switch
                    {
                        1 => "SCSI",
                        3 => "SATA",
                        11 => "NVMe",
                        7 => "USB",
                        17 => "SAS",
                        _ => $"Неизвестно (BusType: {busType})"
                    };
                }
            }
            catch (ManagementException ex)
            {
                Debug.WriteLine($"Ошибка WMI в HDD_INTERFACE_AND_TYPE: {ex.Message}");
                try
                {
                    var diskSearcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_DiskDrive");
                    foreach (ManagementObject disk in diskSearcher.Get())
                    {
                        string interfaceStr = disk["InterfaceType"]?.ToString() ?? "Неизвестно";
                        string mediaStr = disk["MediaType"]?.ToString() ?? "Неизвестно";

                        mediaTypeStr = mediaStr.Contains("SSD") ? "SSD" : mediaStr.Contains("HDD") || mediaStr.Contains("Fixed hard disk") ? "HDD" : "Неизвестно";
                        interfaceType = interfaceStr switch
                        {
                            "SCSI" => "SCSI",
                            "IDE" => "SATA",
                            "USB" => "USB",
                            _ => "Неизвестно"
                        };
                    }
                }
                catch (Exception ex2)
                {
                    Debug.WriteLine($"Ошибка в альтернативном методе Win32_DiskDrive: {ex2.Message}");
                }
            }

            return (interfaceType, mediaTypeStr);
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}