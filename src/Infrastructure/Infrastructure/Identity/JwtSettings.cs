namespace Infrastructure.identity;

public class JwtSettings
{
    public const string SectionName = "Jwt";
    
    public string Audience { get; set; } 
    
    public string Issuer { get; set; }
    
    public string Key { get; set; }
    
    public int TokenExpiryMinutes  { get; set; }
    
    
}