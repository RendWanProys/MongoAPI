using Microsoft.AspNetCore.Mvc;
using MongoAPI.Models;
using MongoAPI.Services;

namespace MongoAPI.Controllers
{
    [ApiController] 
    [Route("api/[controller]")]
    public class FlightController : ControllerBase
    {
        private readonly MongoDBService _mongoDBService;

        public FlightController(MongoDBService mongoDBService)
        {
            _mongoDBService = mongoDBService;
        }

        [HttpGet("passengers/{flightNumber}")]
        public async Task<ActionResult<List<PassengerResult>>> GetPassengersInfo(string flightNumber)
        {
            var passengers = await _mongoDBService.GetPassengersByFlightAsync(flightNumber);

            if (passengers == null || passengers.Count == 0)
            {
                return NotFound($"Пассажиры для рейса {flightNumber} не найдены.");
            }

            return Ok(passengers);
        }


        [HttpPost("baggage")]
        public async Task<IActionResult> PostBaggage([FromBody] Baggage baggage)
        {
            await _mongoDBService.CreateBaggageAsync(baggage);
            return Ok("Данные о багаже добавлены");
        }

        [HttpPost("registration")]
        public async Task<IActionResult> PostRegistration([FromBody] Registration registration)
        {
            await _mongoDBService.CreateRegistrationAsync(registration);
            return Ok("Данные о регистрации добавлены");
        }
    }
}