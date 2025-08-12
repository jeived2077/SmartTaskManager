using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SmartTaskManager.MVVM.Model
{
    public class MINIMIZE_INFORMATION : INotifyPropertyChanged
    {
        // Backing fields for all properties
        private string _cpuName;
        private string _cpuSpeedActivated;
        private string _gpuName;
        private string _ramsizefree;
        private string _storageLabel;
        private string _storageName;
        private string _storageCapacity;
        private string _storageFreeSpace;
        private string _storageType;
        private string _storageTom;
        private string _storageInterface;

        public string CPU_NAME
        {
            get => _cpuName;
            set { _cpuName = value; OnPropertyChanged(); }
        }

        public string CPU_SPEED_ACTIVATED
        {
            get => _cpuSpeedActivated;
            set { _cpuSpeedActivated = value; OnPropertyChanged(); }
        }

        public string GPU_NAME
        {
            get => _gpuName;
            set { _gpuName = value; OnPropertyChanged(); }
        }

        public string RAM_MEMORY_FREE
        {
            get => _ramsizefree;
            set { _ramsizefree = value; OnPropertyChanged(); }
        }

        // This property was not in your original file but seems intended
        public string STORAGE_LABEL
        {
            get => _storageLabel;
            set { _storageLabel = value; OnPropertyChanged(); }
        }

        public string STORAGE_NAME
        {
            get => _storageName;
            set { _storageName = value; OnPropertyChanged(); }
        }

        public string STORAGE_CAPACITY
        {
            get => _storageCapacity;
            set { _storageCapacity = value; OnPropertyChanged(); }
        }

        public string STORAGE_INTERFACE
        {
            get => _storageInterface;
            set { _storageInterface = value; OnPropertyChanged(); }
        }

        public string STORAGE_TYPE
        {
            // FIX: Was using _storageCapacity, now uses its own field.
            get => _storageType;
            set { _storageType = value; OnPropertyChanged(); }
        }

        public string STORAGE_TOM
        {
            // FIX: Was using _storageCapacity, now uses its own field.
            get => _storageTom;
            set { _storageTom = value; OnPropertyChanged(); }
        }

        public string STORAGE_FreeSpace
        {
            get => _storageFreeSpace;
            set { _storageFreeSpace = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}