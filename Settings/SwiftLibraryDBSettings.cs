namespace SwiftLibrary.Settings;

public class SwiftLibraryDBSettings : MongoDBSettings
{
    public string ConnectionString { get; set; } = string.Empty;
}