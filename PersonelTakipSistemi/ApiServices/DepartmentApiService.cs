using Azure;
using Entities.Concrete;
using Entities.Constants;
using Entities.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Net.WebSockets;
using System.Text;
using System.Threading.Tasks;

namespace ApiServices
{
    public class DepartmentApiService
    {
        private readonly HttpClient _httpClient;
        public DepartmentApiService()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7054/api/departments/");
        }

        #region Tümünü Listele 
        public async Task<List<DepartmentDetailDto>> GetAllAsync()
        {
            var response = await _httpClient.GetAsync("getall");

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                Console.WriteLine("Hata Mesajı: " + error); // debug için
                return new List<DepartmentDetailDto>();
            }

            var content = await response.Content.ReadFromJsonAsync<List<DepartmentDetailDto>>();
            return content ?? new List<DepartmentDetailDto>();
        }
        #endregion

        #region Id Göre Listeleme 
        public async Task<ResponseDto<DepartmentDetailDto>> GetByIdAsync(int id)
        {
            var result = await _httpClient.GetAsync($"getbyid/{id}");
            return result.IsSuccessStatusCode
                 ? await result.Content.ReadFromJsonAsync<ResponseDto<DepartmentDetailDto>>()
                 : null;
        }
        #endregion

        #region Ekleme İşlemi 
        public async Task<ResponseDto<Department>> AddAsync(Department department)
        {
            var response = await _httpClient.PostAsJsonAsync("add", department);
            var x = await response.Content.ReadFromJsonAsync<ResponseDto<Department>>();
            return x;
        }
        #endregion

        #region Güncelleme 
        public async Task<ResponseDto<Department>> UpdateAsync(Department department)
        {
            var response = await _httpClient.PutAsJsonAsync("update", department);
            var x = await response.Content.ReadFromJsonAsync<ResponseDto<Department>>();
            return x;
        }
        #endregion

        #region Silme İşlemi
        public async Task<ResponseDto<Department>> DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"delete/{id}");
            return await response.Content.ReadFromJsonAsync<ResponseDto<Department>>();
        }
        #endregion

        #region Filtreye Göre Listeleme 
        public async Task<List<DepartmentDetailDto>> GetFilteredAsync(string selectedFilter, string filterValue)
        {
            using (var client = new HttpClient())
            {
                string baseUrl = "https://localhost:7054/api/departments/getbydynamicfilter";
                var queryParams = new List<string>();

                if (!string.IsNullOrEmpty(selectedFilter))
                    queryParams.Add($"selectedFilter={Uri.EscapeDataString(selectedFilter)}");

                if (!string.IsNullOrEmpty(filterValue))
                    queryParams.Add($"filterValue={Uri.EscapeDataString(filterValue)}");

                string url = baseUrl;
                if (queryParams.Count > 0)
                    url += "?" + string.Join("&", queryParams);

                var response = await client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadFromJsonAsync<List<DepartmentDetailDto>>();
                    return data;
                }
                else
                {
                    // Hata yönetimi: loglama veya hata fırlatma yapabilirsin
                    return new List<DepartmentDetailDto>();
                }
            }
        }
        #endregion

    }
}
