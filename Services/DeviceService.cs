using GTWorldAPI.Models;
using Newtonsoft.Json;

namespace GTWorldAPI.Services; 

public class DeviceService : IDeviceService {
    
    private readonly ILogger<DeviceService> Logger;

    public DeviceService(ILogger<DeviceService> logger) {
        Logger = logger;
    }
    
    /*public bool AddDevice(AddDeviceDto dto) {
        if (ValidateAddDevice(dto)) {
            try {
                /*using (var db = new GtworldDbContext()) {
                    var add = new Device {
                        UserId = dto.UserId,
                        Manufacturer = dto.Manufacturer,
                        Model = dto.Model,
                        Platform = dto.Platform,
                        Uuid = dto.Uuid,
                        DeviceToken = dto.DeviceToken,
                        DateAdded = DateTime.Now
                    };

                    var data = db.Devices.FirstOrDefault(k => k.Uuid == dto.Uuid);
                    if (data == null) {
                        db.Devices.Add(add);
                        db.SaveChanges();
                        return true;
                    }

                    if (data.DeviceToken == dto.DeviceToken) return false;
                    data.DeviceToken = dto.DeviceToken;
                    db.Devices.AddOrUpdate(data);
                    return true;
                }#1#
            }
            catch (Exception ex) {
                Console.WriteLine(ex.StackTrace);
                return false;
            } 
        }
        Logger.LogInformation("Some device information contains null parameters");
        return false;
    }

    private bool ValidateAddDevice(AddDeviceDto dto) {
        try {
            return !string.IsNullOrEmpty(dto.Manufacturer) && !string.IsNullOrEmpty(dto.Uuid) && !string.IsNullOrEmpty(dto.UserId) && !string.IsNullOrEmpty(dto.Model) && !string.IsNullOrEmpty(dto.Platform);
        }
        catch (Exception ex) {
            Logger.LogInformation(ex.Message + " " + ex.StackTrace);
            return false;
        }
    }*/
}