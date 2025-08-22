using Microsoft.Extensions.Options;
using Siona.Auth.Models.Configurations;
using Siona.Auth.Models.DTOs;
using Siona.Auth.Services.Interfaces;
using System.Net.Http.Headers;
using System.Text.Json;

namespace Siona.Auth.Services.Implementations
{
	public class GraphUserService(HttpClient httpClient, IOptions<MicrosoftGraphOptions> options) : IGraphUserService
	{
		private readonly HttpClient _httpClient = httpClient;
		private readonly MicrosoftGraphOptions _options = options.Value;

		private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
		{
			PropertyNameCaseInsensitive = true
		};

		public async Task<GraphUserDto> GetUserByPrincipalNameAsync(string accessToken, string userPrincipalName)
		{
			var requestUrl = $"{_options.Endpoint}/{userPrincipalName}";
			var request = new HttpRequestMessage(HttpMethod.Get, requestUrl);
			request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

			var response = await _httpClient.SendAsync(request);
			if (!response.IsSuccessStatusCode)
				throw new HttpRequestException($"Graph API call failed: {response.StatusCode}");

			var content = await response.Content.ReadAsStringAsync();

			var user = JsonSerializer.Deserialize<GraphUserDto>(content, _jsonOptions)
					   ?? throw new InvalidOperationException("Failed to deserialize Graph user.");

			return user;
		}
	}
}
