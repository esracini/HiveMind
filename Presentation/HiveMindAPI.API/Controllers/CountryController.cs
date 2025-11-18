using HiveMindAPI.Application.Repositories;
using HiveMindAPI.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HiveMindAPI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountryController : ControllerBase
    {
        private readonly IReadRepository<Country> _readRepository;
        private readonly IWriteRepository<Country> _writeRepository;

        public CountryController(IReadRepository<Country> readRepository, IWriteRepository<Country> writeRepository)
        {
            _readRepository = readRepository;
            _writeRepository = writeRepository;
        }

        [HttpPost]
        public async Task<IActionResult> AddCountry([FromBody] Country model)
        {
            var result = await _writeRepository.AddAsync(model);
            await _writeRepository.SaveAsync();
            if (result)
            {
                return Ok(model);
            }
            else
            {
                return BadRequest("Country eklenemedi");
            }
        }

        [HttpGet]
        public IActionResult GetAllCountry()
        {
            var data=_readRepository.GetAll().ToList();
            return Ok(data);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var country = await _readRepository.GetByIdAsync(id);
            if (country == null)
            {
                return NotFound("id'ye ait kayıt bulunamadı");
            }
            else
            {

                return Ok(country);
            }
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCountry(int id,[FromBody] Country model)
        {
            var country = await _readRepository.GetByIdAsync(id);
            if (country == null)
            {
                return NotFound("güncellenecek kayıt bulunamadı.");
            }
            country.Name=model.Name;
            country.CreatedDate=model.CreatedDate;

             _writeRepository.Update(country) ;
            await _writeRepository.SaveAsync();
            return Ok(country);
        }
    }
}
