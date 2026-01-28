using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace task9.Models;

[Table("Country")]
public class Country
{
    [Key]
    public int IdCountry { get; set; }
    
    [Required]
    [MaxLength(120)]
    public string Name { get; set; } = string.Empty;
    public ICollection<CountryTrip> CountryTrips { get; set; } = new List<CountryTrip>();
}

[Table("Trip")]
public class Trip
{
    [Key]
    public int IdTrip { get; set; }
    
    [Required]
    [MaxLength(120)]
    public string Name { get; set; } = string.Empty;
    
    [MaxLength(220)]
    public string Description { get; set; } = string.Empty;
    
    [Required]
    public DateTime DateFrom { get; set; }
    
    [Required]
    public DateTime DateTo { get; set; }
    
    [Required]
    public int MaxPeople { get; set; }
    
    public ICollection<CountryTrip> CountryTrips { get; set; } = new List<CountryTrip>();
    public ICollection<ClientTrip> ClientTrips { get; set; } = new List<ClientTrip>();
}

[Table("Client")]
public class Client
{
    [Key]
    public int IdClient { get; set; }
    
    [Required]
    [MaxLength(120)]
    public string FirstName { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(120)]
    public string LastName { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(120)]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(120)]
    public string Telephone { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(120)]
    public string Pesel { get; set; } = string.Empty;
    
    // Navigation properties
    public ICollection<ClientTrip> ClientTrips { get; set; } = new List<ClientTrip>();
}

[Table("Country_Trip")]
public class CountryTrip
{
    [Key, Column(Order = 0)]
    public int IdCountry { get; set; }
    
    [Key, Column(Order = 1)]
    public int IdTrip { get; set; }
    

    [ForeignKey(nameof(IdCountry))]
    public Country Country { get; set; } = null!;
    
    [ForeignKey(nameof(IdTrip))]
    public Trip Trip { get; set; } = null!;
}

[Table("Client_Trip")]
public class ClientTrip
{
    [Key, Column(Order = 0)]
    public int IdClient { get; set; }
    
    [Key, Column(Order = 1)]
    public int IdTrip { get; set; }
    
    [Required]
    public DateTime RegisteredAt { get; set; }
    
    public DateTime? PaymentDate { get; set; }
    
    // Navigation properties
    [ForeignKey(nameof(IdClient))]
    public Client Client { get; set; } = null!;
    
    [ForeignKey(nameof(IdTrip))]
    public Trip Trip { get; set; } = null!;
}