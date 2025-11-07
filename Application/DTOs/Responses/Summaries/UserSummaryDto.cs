namespace WebApplication3.Application.DTOs.Responses.Summaries;

public class UserSummaryDto
{
    public int UserId { get; set; }
    
    // Derived property for easy display
    public string FullName { get; set; } 
    
    public string Role { get; set; }
}