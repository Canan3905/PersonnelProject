using Entities.Concrete;
using Entities.Constants;
using Entities.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace ApiServices
{
    public class PersonnelApiService
    {
        private readonly HttpClient _httpClient;
        public PersonnelApiService()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7054/api/personnels/");
        }


        #region Tümünü Listele 
        public async Task<List<PersonnelDetailDto>> GetAllAsync()
        {
            var response = await _httpClient.GetAsync("getall");
            return response.IsSuccessStatusCode
                ? await response.Content.ReadFromJsonAsync<List<PersonnelDetailDto>>()
                : new List<PersonnelDetailDto>();
        }
        #endregion

        #region Id Göre Listeleme 
        public async Task<ResponseDto<PersonnelDetailDto>> GetByIdAsync(int id)
        {
            var result = await _httpClient.GetAsync($"getbyid/{id}");
            return result.IsSuccessStatusCode
                 ? await result.Content.ReadFromJsonAsync<ResponseDto<PersonnelDetailDto>>()
                 : null;
        }
        #endregion

        #region Ekleme İşlemi 
        public async Task<ResponseDto<Personnel>> AddAsync(Personnel personnel)
        {
            var response = await _httpClient.PostAsJsonAsync("add", personnel);
            var x = await response.Content.ReadFromJsonAsync<ResponseDto<Personnel>>();
            return x;
        }
        #endregion

        #region Yeni Ekleme İşlemi 
        public async Task<ResponseDto<Personnel>> NewAddAsync(Personnel personnel)
        {

            var response = await _httpClient.PostAsJsonAsync("newadd", personnel);
            var x = await response.Content.ReadFromJsonAsync<ResponseDto<Personnel>>();
            return x;
        }
        #endregion

        #region Güncelleme 
        public async Task<ResponseDto<Personnel>> UpdateAsync(Personnel personnel)
        {
            var response = await _httpClient.PutAsJsonAsync("update", personnel);
            var x = await response.Content.ReadFromJsonAsync<ResponseDto<Personnel>>();
            return x;
        }
        #endregion

        #region Filtreye Göre Listeleme
        public async Task<List<PersonnelDetailDto>> GetFilteredAsync(string selectedFilter, string filterValue, bool? isActive)
        {
            using (var client = new HttpClient())
            {
                string baseUrl = "https://localhost:7054/api/personnels/getbydynamicfilter";
                var queryParams = new List<string>();

                if (!string.IsNullOrEmpty(selectedFilter))
                    queryParams.Add($"selectedFilter={Uri.EscapeDataString(selectedFilter)}");

                if (!string.IsNullOrEmpty(filterValue))
                    queryParams.Add($"filterValue={Uri.EscapeDataString(filterValue)}");

                if (isActive.HasValue)
                    queryParams.Add($"isActive={isActive.Value.ToString().ToLower()}");

                string url = baseUrl;
                if (queryParams.Count > 0)
                    url += "?" + string.Join("&", queryParams);

                var response = await client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadFromJsonAsync<List<PersonnelDetailDto>>();
                    return data;
                }
                else
                {
                    // Hata yönetimi: loglama veya hata fırlatma yapabilirsin
                    return new List<PersonnelDetailDto>();
                }
            }
        }



        //public async Task<ResponseDto<List<PersonnelDetailDto>>> GetFilteredAsync(int? branchId, int? positionId, int? departmentId)
        //{
        //    string url = $"getbyid?branchId={branchId}&positionId={positionId}&departmentId={departmentId}";
        //    var response = await _httpClient.GetAsync(url);
        //    return response.IsSuccessStatusCode
        //        ? await response.Content.ReadFromJsonAsync<ResponseDto<List<PersonnelDetailDto>>>()
        //        : new ResponseDto<List<PersonnelDetailDto>> { Success = false, Message = "API isteği başarısız oldu." };
        //}
        #endregion







    }
}
