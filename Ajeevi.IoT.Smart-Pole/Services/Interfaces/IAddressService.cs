using Ajeevi.IoT.Smart_Pole.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajeevi.IoT.Smart_Pole.Services.Interfaces
{
    public interface IAddressService
    {
        Task<List<tbl_Address>> GetAllAddressAsync(string role, string userId);
        Task<tbl_Address> GetAddressByIdAsync(long id, string role, string userId);
        Task<tbl_Address> AddAddressAsync(tbl_Address address);
        Task<tbl_Address> UpdateAddressAsync(tbl_Address address, string role);
        Task<bool> DeleteAddressAsync(long id, string role);
        dynamic ExportData();
        int ImportData(List<tbl_Address> data);
    }
}
