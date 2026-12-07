using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using OsirisDiscordActivity.Data;

namespace OsirisDiscordActivity.Scripts
{
    public class OsirisHandler
    {
        private string apiUrl;
        private string token;

        public void SetSchoolSubdomain(string schoolSubdomain)
        {
            if (string.IsNullOrWhiteSpace(schoolSubdomain))
                throw new ArgumentException("Vul een school-subdomein in.");

            schoolSubdomain = schoolSubdomain.Trim()
                .ToLowerInvariant()
                .Replace("https://", string.Empty)
                .Replace("http://", string.Empty)
                .Replace(".osiris-student.nl", string.Empty)
                .Trim('/');

            if (!Regex.IsMatch(schoolSubdomain, "^[a-z0-9](?:[a-z0-9-]*[a-z0-9])?$"))
                throw new ArgumentException(
                    "Het school-subdomein mag alleen letters, cijfers en verbindingsstreepjes bevatten.");

            apiUrl = $"https://{schoolSubdomain}.osiris-student.nl/student/osiris";
        }

        public async Task<Gebruiker> LoginWithToken(string token)
        {
            if (string.IsNullOrWhiteSpace(apiUrl))
                throw new InvalidOperationException("Er is nog geen school ingesteld.");

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string fullUrl = $"{apiUrl}/gebruiker";

                    client.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Bearer", token);

                    HttpResponseMessage response = await client.GetAsync(fullUrl);

                    if (!response.IsSuccessStatusCode)
                        return null;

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
            if (string.IsNullOrWhiteSpace(apiUrl))
                return null;

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string fullUrl = $"{apiUrl}/student/rooster/per_week?limit={limit}";

                    client.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Bearer", token);

                    HttpResponseMessage response = await client.GetAsync(fullUrl);

                    if (!response.IsSuccessStatusCode)
                        return null;

                    string json = await response.Content.ReadAsStringAsync();

                    return JsonSerializer.Deserialize<RoosterResponse>(
                        json,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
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
