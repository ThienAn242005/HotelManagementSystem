using Application.DTOs;
using Application.Interfaces.IServices;
using System.Text.Json;

namespace Infrastructure.Services
{
	public class CountryService : ICountryService
	{
		private readonly List<CountryDto> _countries;

		public CountryService(string jsonPath)
		{
			var json = File.ReadAllText(jsonPath);
			_countries = JsonSerializer.Deserialize<List<CountryDto>>(json)!;
		}

		public List<CountryDto> GetAll() => _countries;
	}
}
