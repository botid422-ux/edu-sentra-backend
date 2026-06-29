using Microsoft.EntityFrameworkCore;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.ReferenceData.Models.Dtos;

namespace SchoolManagement.Modules.v1.ReferenceData.Services
{
    public class LocationService
    {
        private readonly ApplicationDbContext _context;

        public LocationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<CountryListItemDto>> GetCountriesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Countries
                .AsNoTracking()
                .Where(x => x.IsActive)
                .OrderBy(x => x.Name)
                .Select(x => new CountryListItemDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Code = x.IsoCode
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<List<StateListItemDto>> GetStatesByCountryIdAsync(string countryId, CancellationToken cancellationToken = default)
        {
            return await _context.States
                .AsNoTracking()
                .Where(x => x.CountryId == countryId && x.IsActive)
                .OrderBy(x => x.Name)
                .Select(x => new StateListItemDto
                {
                    Id = x.Id,
                    CountryId = x.CountryId,
                    Name = x.Name
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<List<CityListItemDto>> GetCitiesByStateIdAsync(string stateId, CancellationToken cancellationToken = default)
        {
            return await _context.Cities
                .AsNoTracking()
                .Where(x => x.StateId == stateId && x.IsActive)
                .OrderBy(x => x.Name)
                .Select(x => new CityListItemDto
                {
                    Id = x.Id,
                    StateId = x.StateId,
                    Name = x.Name
                })
                .ToListAsync(cancellationToken);
        }
    }
}
