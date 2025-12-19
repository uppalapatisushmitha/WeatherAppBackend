using MongoDB.Driver;

public class MongoProfileService
{
    private readonly IMongoCollection<UserProfileImage> _collection;

    public MongoProfileService(IConfiguration config)
    {
        var client = new MongoClient(config["MongoDb:ConnectionString"]);
        var database = client.GetDatabase("WeatherAppDb");
        _collection = database.GetCollection<UserProfileImage>("UserProfiles");
    }

    public async Task SaveProfileImage(string userId, byte[] image, string contentType)
    {
        var profile = new UserProfileImage
        {
            UserId = userId,
            ImageBytes = image,
            ContentType = contentType
        };

        await _collection.ReplaceOneAsync(
            x => x.UserId == userId,
            profile,
            new ReplaceOptions { IsUpsert = true }
        );
    }

    public async Task<UserProfileImage?> GetProfileImage(string userId)
    {
        return await _collection.Find(x => x.UserId == userId).FirstOrDefaultAsync();
    }
}
