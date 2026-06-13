using Application.DTOs;

namespace Application.Interfaces.IServices
{
	public interface ICountryService
	{
		List<CountryDto> GetAll();
	}

}
