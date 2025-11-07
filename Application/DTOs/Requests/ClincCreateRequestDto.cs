namespace WebApplication3.Application.DTOs.Requests;

using System.ComponentModel.DataAnnotations;

public class ClinicCreateRequestDto
{
    [Required] public string Name { get; set; }

    [Required] public string Address { get; set; }

    [Required] [Phone] public string ContactPhone { get; set; }

    [Required] public int SubscriptionId { get; set; }
}