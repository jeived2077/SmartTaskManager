using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SmartTaskManager.MVVM.Model
{
    public class MINIMIZE_INFORMATION : INotifyPropertyChanged
    {
        private string _cpuName;
        private string _cpuSpeedActivated;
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
            set
            {
                _cpuName = value;
                OnPropertyChanged();
            }
        }

        public string CPU_SPEED_ACTIVATED
        {
            get => _cpuSpeedActivated;
            set
            {
                _cpuSpeedActivated = value;
                OnPropertyChanged();
            }
        }

        private string _gpuName;

        public string GPU_NAME
        {
            get => _gpuName;
            set
            {
                _gpuName = value;
                OnPropertyChanged();
            }
        }
        public string RAM_MEMORY_FREE
        {
            get => _ramsizefree;
            set
            {
                _ramsizefree = value;
                OnPropertyChanged();
            }
        }
        public string STORAGE_LABEL {
            get => _storageLabel;
            set
            {
                _storageLabel = value;
                OnPropertyChanged();
            }


        }
        public string STORAGE_NAME {
            get => _storageName;
            set
            {
                _storageName = value;
                OnPropertyChanged();
            }


        }
        public string STORAGE_CAPACITY {
            get => _storageCapacity;
            set
            {
                _storageCapacity = value;
                OnPropertyChanged();
            }


        }
        public string STORAGE_INTERFACE 
        {
            get => _storageInterface;
            set
            {
                _storageInterface = value;
                OnPropertyChanged();
            }


        }
        public string STORAGE_TYPE
        {
            get => _storageCapacity;
            set
            {
                _storageCapacity = value;
                OnPropertyChanged();
            }


        }
        
        public string STORAGE_TOM
        {
            get => _storageCapacity;
            set
            {
                _storageCapacity = value;
                OnPropertyChanged();
            }


        }
        public string STORAGE_FreeSpace {

            get => _storageFreeSpace;
            set
            {
                _storageFreeSpace = value;
                OnPropertyChanged();
            }



        }



        public event PropertyChangedEventHandler PropertyChanged;

        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
    
   
}