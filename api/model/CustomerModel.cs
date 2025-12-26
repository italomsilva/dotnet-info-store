using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Api.model;

[Table("Customer")]
public class CustomerModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [Required]
    [MaxLength(70)]
    public string Name { get; set; }

    [Required]
    [MaxLength(50)]
    public string Email { get; set; }

    [Required]
    [MaxLength(30)]
    public string Phone { get; set; }

    [Required]
    public string Address { get; set; }

    [JsonIgnore]
    public ICollection<OrderModel> Orders { get; set; } = new List<OrderModel>();

    public CustomerModel() { }
    public CustomerModel(string name, string email, string phone, string address)
    {
        Name = name;
        Email = email;
        Phone = phone;
        Address = address;
    }

    public void Update(string name, string email, string phone, string address)
    {
        Name = name;
        Email = email;
        Phone = phone;
        Address = address;
    }
}