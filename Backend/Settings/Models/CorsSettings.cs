namespace Settings.Models;

public class CorsSettings : Base
{
    [JsonIgnore]
    public override string Key { get; } = "CORS";

    [Description("The list of origins allowed to make cross-origin requests to the API.")]
    public string[] AllowedOrigins { get; set; } = ["http://localhost:4200"];
}
