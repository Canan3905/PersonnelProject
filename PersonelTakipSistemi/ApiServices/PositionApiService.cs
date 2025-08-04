using Core.Utilities.Results;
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
    public class PositionApiService
    {
        private readonly HttpClient _httpClient;

        public PositionApiService()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7054/api/positions/");
        }

        #region Tümünü Listeleme 
        public async Task<List<PositionDetailDto>> GetAllAsync()
        {
            var response = await _httpClient.GetAsync("getall");
            return response.IsSuccessStatusCode
                ? await response.Content.ReadFromJsonAsync<List<PositionDetailDto>>()
                : new List<PositionDetailDto>();
        }
        #endregion

        #region Idye göre Listeleme
        public async Task<ResponseDto<PositionDetailDto>> GetByIdAsync(int id)
        {
            var result = await _httpClient.GetAsync($"getbyid/{id}");
            return result.IsSuccessStatusCode
                 ? await result.Content.ReadFromJsonAsync<ResponseDto<PositionDetailDto>>()
                 : null;
        }
        #endregion

        #region Ekleme İşlemi 
        public async Task<ResponseDto<Position>> AddAsync(Position position)
        {
            var response = await _httpClient.PostAsJsonAsync("add", position);
            var x = await response.Content.ReadFromJsonAsync<ResponseDto<Position>>();
            return x;
        }

        #endregion

        #region Güncelleme 
        public async Task<ResponseDto<Position>> UpdateAsync(Position position)
        {
            var response = await _httpClient.PutAsJsonAsync("update", position);
            var x = await response.Content.ReadFromJsonAsync<ResponseDto<Position>>();
            return x;
        }

        #endregion

        #region Silme İşlemi
        public async Task<ResponseDto<Position>> DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"delete/{id}");
            var x = await response.Content.ReadFromJsonAsync<ResponseDto<Position>>();
            return x;
        }
        #endregion

        #region Filtreye Göre Listeleme 
        public async Task<List<PositionDetailDto>> GetFilteredAsync(string selectedFilter, string filterValue)
        {
            using (var client = new HttpClient())
            {
                string baseUrl = "https://localhost:7054/api/positions/getbydynamicfilter";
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
                    var data = await response.Content.ReadFromJsonAsync<List<PositionDetailDto>>();
                    return data;
                }
                else
                {
                    // Hata yönetimi: loglama veya hata fırlatma yapabilirsin
                    return new List<PositionDetailDto>();
                }
            }
        }
        #endregion


    }
}
