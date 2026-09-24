using System;
using System.Text.Json;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using OsirisDiscordActivity.Data;
using System.Diagnostics;

namespace OsirisDiscordActivity
{
    public class OsirisHandler
    {
        private static readonly string API_URL = "https://roca12.osiris-student.nl/student/osiris/";
        private string token;

        public async Task<Gebruiker> LoginWithToken(string token)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string fullUrl = $"{API_URL}/gebruiker";

                    client.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Bearer", token);

                    HttpResponseMessage response = await client.GetAsync(fullUrl);

                    if (!response.IsSuccessStatusCode)
                    {
                        return null;
                    }

                    string json = await response.Content.ReadAsStringAsync();

                    Gebruiker gebruiker = JsonSerializer.Deserialize<Gebruiker>(
                        json,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });

                    this.token = token;
                    return gebruiker;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during login: {ex.Message}");
                return null;
            }
        }

        public async Task<RoosterResponse> GetRooster(int limit = 5)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string fullUrl = $"{API_URL}/student/rooster/per_week?limit={limit}";
                    client.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Bearer", token);
                    HttpResponseMessage response = await client.GetAsync(fullUrl);
                    if (!response.IsSuccessStatusCode)
                    {
                        return null;
                    }
                    string json = await response.Content.ReadAsStringAsync();
                    RoosterResponse roosterResponse = JsonSerializer.Deserialize<RoosterResponse>(
                        json,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
                    return roosterResponse;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching rooster: {ex.Message}");
                return null;
            }
        }
    }
}
