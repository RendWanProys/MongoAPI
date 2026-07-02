using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MongoAPI.Models;

namespace MongoAPI.Services
{
    public class MongoDBService
    {
        private readonly IMongoCollection<Registration> _registrationCollection;
        private readonly IMongoCollection<Baggage> _baggageCollection;

        public MongoDBService(IOptions<MongoDBSettings> mongoDBSettings)
        {
            MongoClient client = new MongoClient(mongoDBSettings.Value.ConnectionURI);
            IMongoDatabase database = client.GetDatabase(mongoDBSettings.Value.DatabaseName);

            _baggageCollection = database.GetCollection<Baggage>(mongoDBSettings.Value.BaggageCollectionName);
            _registrationCollection = database.GetCollection<Registration>(mongoDBSettings.Value.RegistrationCollectionName);
        }

        public async Task<List<PassengerResult>> GetPassengersByFlightAsync(string flightNumber)
        {
            var filter = Builders<Registration>.Filter.Eq(r => r.FlightNumber, flightNumber);
            var registrations = await _registrationCollection.Find(filter).ToListAsync();

            return registrations.Select(r => new PassengerResult
            {
                PassengerName = r.PassengerName,
                TotalWeight = r.TotalWeight,
                TotalPayment = r.TotalPayment
            }).ToList();
        }


        public async Task CreateBaggageAsync(Baggage baggage)
        {
            await _baggageCollection.InsertOneAsync(baggage);
        }

        public async Task CreateRegistrationAsync(Registration registration)
        {
            await _registrationCollection.InsertOneAsync(registration);
        }
    }
}