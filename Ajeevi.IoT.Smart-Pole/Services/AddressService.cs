using Ajeevi.IoT.Smart_Pole.Data;
using Ajeevi.IoT.Smart_Pole.Models;
using Ajeevi.IoT.Smart_Pole.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajeevi.IoT.Smart_Pole.Services
{
    public class AddressService : IAddressService
    {
        private readonly ApplicationDBContext _applicationDBContext;

        public AddressService(ApplicationDBContext applicationDBContext)
        {
            _applicationDBContext = applicationDBContext;
        }

        public async Task<tbl_Address> AddAddressAsync(tbl_Address address)
        {
            var newAddress = new tbl_Address
            {
                Id = Tools.GenerateId(),
                ModuleName = address.ModuleName,
                ModuleId = address.ModuleId,
                Address = address.Address,
                Street = address.Street,
                Landmark = address.Landmark,
                State = address.State,
                City = address.City,
                PinCode = address.PinCode,
                Latitude = address.Latitude,
                Longitude = address.Longitude,
                AddressType = address.AddressType,
                Status = address.Status,
                RegDate = DateTime.Now
            };
            _applicationDBContext.tbl_Addresses.Add(newAddress);
            await _applicationDBContext.SaveChangesAsync();
            return newAddress;
        }

        public async Task<bool> DeleteAddressAsync(long id, string role)
        {
            var address = await _applicationDBContext.tbl_Addresses.FindAsync(id);
            if (address == null)
            {
                throw new KeyNotFoundException($"Address with ID {id} not found.");
            }
            else if (role != "MASTER" || role != "ADMIN")
            {
                throw new UnauthorizedAccessException("Permission Denied.");
            }
            address.Status = false;
            _applicationDBContext.tbl_Addresses .Update(address);
            var result = await _applicationDBContext.SaveChangesAsync();
            return result > 0;
        }

        public async Task<tbl_Address> GetAddressByIdAsync(long id, string role, string userId)
        {
            try
            {
                long userIdLong = long.Parse(userId);
                IQueryable<tbl_Address> query = _applicationDBContext.tbl_Addresses.Where(a => a.Id == id);

                if (role != "MASTER")
                {
                    query = from a in query join dp in _applicationDBContext.tbl_DevicePermissions.Where(x => x.UserId == userIdLong).ToList()
                            on a.ModuleId equals dp.DeviceId
                            select a;

                }

                var address = await query.FirstOrDefaultAsync();

                if (address == null)
                {
                    throw new KeyNotFoundException($"Address with ID {id} not found or access denied.");
                }

                return address;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving address: {ex.Message}", ex);
            }
        }

        public async Task<List<tbl_Address>> GetAllAddressAsync(string role, string userId) 
        {
            try
            {
                long userIdLong = long.Parse(userId);
                IQueryable<tbl_Address> query = _applicationDBContext.tbl_Addresses.AsNoTracking().Where(a => a.Status == true);

                if (role != "MASTER")
                {
                    query = from a in query join dp in _applicationDBContext.tbl_DevicePermissions.Where(x => x.UserId == userIdLong).ToList()
                            on a.ModuleId equals dp.DeviceId
                            select a;
                }

                return await query.OrderByDescending(x => x.RegDate).ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving addresses: {ex.Message}", ex);
            }
        }

        public async Task<tbl_Address> UpdateAddressAsync(tbl_Address address, string role)
        {
            if (role != "MASTER" && role != "ADMIN")
            {
                throw new UnauthorizedAccessException("Permission Denied.");
            }
            var existingAddress = await _applicationDBContext.tbl_Addresses.FirstOrDefaultAsync(x => x.Id == address.Id && x.Status == true);
            if (existingAddress == null)
            {
                throw new KeyNotFoundException($"Address with ID {address.Id} not found.");
            }
            existingAddress.ModuleName = address.ModuleName;
            existingAddress.ModuleId = address.ModuleId;
            existingAddress.Address = address.Address;
            existingAddress.Street = address.Street;
            existingAddress.Landmark = address.Landmark;
            existingAddress.State = address.State;
            existingAddress.City = address.City;
            existingAddress.PinCode = address.PinCode;
            existingAddress.Latitude = address.Latitude;
            existingAddress.Longitude = address.Longitude;
            existingAddress.AddressType = address.AddressType;
            existingAddress.Status = address.Status;
            existingAddress.RegDate = DateTime.Now;
            _applicationDBContext.tbl_Addresses.Update(existingAddress);
            var result = await _applicationDBContext.SaveChangesAsync();
            if (result == 0)
            {
                throw new Exception("Failed to update address.");
            }
            return existingAddress;
        }

        public dynamic ExportData()
        {
            try
            {
                var devices = _applicationDBContext.tbl_Addresses.ToList();
                return devices.Select(a => new
                {
                    a.Id,
                    a.ModuleName,
                    a.ModuleId,
                    a.Address,
                    a.Street,
                    a.Landmark,
                    a.State,
                    a.City,
                    a.PinCode,
                    a.Latitude,
                    a.Longitude,
                    a.AddressType,
                    a.Status,
                    a.RegDate
                });
            }
            catch (Exception ex)
            {
                throw new Exception($"Error exporting device data: {ex.Message}", ex);
            }
        }

        public int ImportData(List<tbl_Address> data)
        {
            int icount = 0;
            if (data != null && data.Count() > 0)
            {
                foreach (var item in data)
                {
                    try
                    {
                        if (item.Id == 0)
                        {
                            item.Id = Tools.GenerateId();
                        }
                        _applicationDBContext.tbl_Addresses.Add(item);
                        icount++;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.ToString());
                    }
                }
                _applicationDBContext.SaveChanges();
            }
            return icount;
        }
    }
}