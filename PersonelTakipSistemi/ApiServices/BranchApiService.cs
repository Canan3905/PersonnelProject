using Entities.Concrete;
using System.Net.Http;
using System.Net.Http.Json;

namespace PersonnelTracking.ApiServices
{
    public class BranchApiService
    {
        private readonly HttpClient _httpClient;

        public BranchApiService()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7054/api/branches/");
        }

        #region Tümünü Listele 
        public async Task<List<Branch>> GetAllAsync()
        {
            var response = await _httpClient.GetAsync("getall");
            return response.IsSuccessStatusCode
                ? await response.Content.ReadFromJsonAsync<List<Branch>>()
                : new List<Branch>();
        }
        #endregion

        #region Idye Göre Listeleme
        public async Task<Branch> GetByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"getbyid?id={id}");
            return response.IsSuccessStatusCode
                ? await response.Content.ReadFromJsonAsync<Branch>()
                : null;
        }
        #endregion

        #region Ekleme 
        public async Task<string> AddAsync(Branch branch)
        {
            var response = await _httpClient.PostAsJsonAsync("add", branch);
            return await response.Content.ReadAsStringAsync();
        }
        #endregion

        #region Güncelleme 
        public async Task<string> UpdateAsync(Branch branch)
        {
            var response = await _httpClient.PutAsJsonAsync("update", branch);
            return await response.Content.ReadAsStringAsync();
        }
        #endregion

        #region Silme
        public async Task<string> DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"delete/{id}");
            return await response.Content.ReadAsStringAsync();
        }
        #endregion

        #region Sehre Göre Listeleme
        public async Task<List<Branch>> GetByCityAsync(string city)
        {
            var response = await _httpClient.GetAsync($"getbycity?city={city}");
            return response.IsSuccessStatusCode
                ? await response.Content.ReadFromJsonAsync<List<Branch>>()
                : new List<Branch>();
        }
        #endregion
    }
}