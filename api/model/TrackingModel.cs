using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Api.model.enums;

namespace Api.model;

[Table("Tracking")]
public class TrackingModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [Required]
    public string TrackingCode { get; set; }

    public TrackingStateEnum CurrentState { get; set; }

    public string? Description { get; set; }

    public string? Location { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    [Required]
    public long OrderId { get; set; }

    public OrderModel Order { get; set; } = null!;


    public TrackingModel() { }

    public TrackingModel(long orderId, string? description, string? location)
    {
        TrackingCode = GenerateTrackingCode();
        CurrentState = TrackingStateEnum.Collected;
        Description = description ?? string.Empty;
        Location = location ?? string.Empty;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
        OrderId = orderId;
    }

    private static string GenerateTrackingCode()
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        char[] code = new char[17];
        for (int i = 0; i < 17; i++)
        {
            if (i == 6 || i == 13)
            {
                code[i] = '-';
            }
            else
            {
                code[i] = chars[Random.Shared.Next(chars.Length)];
            }
        }

        return new string(code);
    }

    public static bool ValidateTrackingCode(string? code)
    {
        if (string.IsNullOrWhiteSpace(code))
            return false;

        if (code.Length != 17)
            return false;

        if (code[6] != '-' || code[13] != '-')
            return false;

        for (int i = 0; i < 17; i++)
        {
            if (i == 6 || i == 13) continue;

            if (!char.IsLetterOrDigit(code[i]))
            {
                return false;
            }
        }

        return true;
    }
}