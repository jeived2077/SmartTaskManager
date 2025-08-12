using System;
using System.Management;

namespace test
{
    class Program
    {
        public static void Main(string[] args)
        {
            try
            {
                ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT * FROM Win32_DiskDrive");
                searcher = new ManagementObjectSearcher("root\\Microsoft\\Windows\\Storage", "SELECT * FROM MSFT_PhysicalDisk");

                foreach (ManagementObject disk in searcher.Get())
                {
                    string deviceId = disk["DeviceId"]?.ToString();
                    string model = disk["Model"]?.ToString();
                    ushort mediaType = Convert.ToUInt16(disk["MediaType"]);

                    Console.WriteLine($"Диск: {deviceId}");
                    Console.WriteLine($"Модель: {model}");

                    // Проверка типа носителя в MSFT_PhysicalDisk
                    switch (mediaType)
                    {
                        case 3:
                            Console.WriteLine("Тип: HDD");
                            break;
                        case 4:
                            Console.WriteLine("Тип: SSD");
                            break;
                        case 5:
                            Console.WriteLine("Тип: SCM (Storage Class Memory)");
                            break;
                        default:
                            Console.WriteLine("Тип: Внешний накопитель");
                            break;
                    }

                    Console.WriteLine("------------------------");
                }
                ManagementObjectSearcher searcher11 =
    new ManagementObjectSearcher("root\\CIMV2",
    "SELECT * FROM Win32_VideoController");

                foreach (ManagementObject queryObj in searcher11.Get())
                {
                    Console.WriteLine("----------- Win32_VideoController instance -----------");
                    Console.WriteLine("AdapterRAM: {0}", queryObj["AdapterRAM"]);
                    Console.WriteLine("Caption: {0}", queryObj["Caption"]);
                    
                }
            }
            catch (ManagementException ex)
            {
                Console.WriteLine($"Ошибка WMI: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Общая ошибка: {ex.Message}");
            }
           
            


            Console.Write("Нажмите любую клавишу для продолжения . . . ");
            Console.ReadKey(true);
        }
    }
}