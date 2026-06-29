using System.Text.Json;
using SchoolManagement.Modules.v1.Fees.Models.Dtos;

namespace SchoolManagement.Modules.v1.Fees.Services
{
    public class CurrencyService
    {
        private List<CurrencyDto>? _cachedCurrencies;
        private readonly object _lock = new();
        private readonly string _jsonPath;

        public CurrencyService(IWebHostEnvironment env)
        {
            _jsonPath = Path.Combine(env.ContentRootPath, "Modules", "v1", "Fees", "Models", "Enums", "countries_currency_symbols.json");
        }

        public Task<List<CurrencyDto>> GetAllAsync()
        {
            var currencies = LoadCurrencies();
            return Task.FromResult(currencies);
        }

        public Task<List<CurrencyDto>> SearchAsync(string? query)
        {
            var currencies = LoadCurrencies();

            if (string.IsNullOrWhiteSpace(query))
                return Task.FromResult(currencies);

            return Task.FromResult(currencies
                .Where(c => c.CountryName.Contains(query, StringComparison.OrdinalIgnoreCase)
                         || c.Currency.Contains(query, StringComparison.OrdinalIgnoreCase)
                         || c.CurrencyName.Contains(query, StringComparison.OrdinalIgnoreCase))
                .ToList());
        }

        private List<CurrencyDto> LoadCurrencies()
        {
            if (_cachedCurrencies != null)
                return _cachedCurrencies;

            lock (_lock)
            {
                if (_cachedCurrencies != null)
                    return _cachedCurrencies;

                if (!File.Exists(_jsonPath))
                {
                    _cachedCurrencies = new List<CurrencyDto>();
                    return _cachedCurrencies;
                }

                var json = File.ReadAllText(_jsonPath);
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                _cachedCurrencies = JsonSerializer.Deserialize<List<CurrencyDto>>(json, options)
                    ?? new List<CurrencyDto>();

                return _cachedCurrencies;
            }
        }
    }
}
