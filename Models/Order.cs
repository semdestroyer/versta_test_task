using System.ComponentModel.DataAnnotations;

namespace versta_test.Models;

public class Order
{
    [Required]
    public int Id { get; set;}

    [Required]
    public string SenderCity;
    
    [Required]
    public string SenderAddress;

   [Required]
    public string RecipientCity;
    
   [Required]
    public string RecipientAddress;

   [Required]
    public float CargoMass;

    [Required]
    public DateTime DateOfReceiving { get; set;} = DateTime.Now;

    [Required]
    public DateTime CreatedAt { get; set;} = DateTime.Now;
}