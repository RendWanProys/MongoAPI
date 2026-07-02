namespace MongoAPI.Models
{
    public class MongoDBSettings
    {
        public string ConnectionURI { get; set; } = null!;
        public string DatabaseName { get; set; } = null!;
        public string BaggageCollectionName { get; set; } = null!;
        public string RegistrationCollectionName { get; set; } = null!;
    }
}