using System.ComponentModel.DataAnnotations;

namespace versta_test.Models;

public class Order
{
    public int Id { get; set;}

    [Required]
    public string SenderCity { get; set;}
    
    [Required]
    public string SenderAddress{ get; set;}

   [Required]
    public string RecipientCity { get; set;}
    
   [Required]
    public string RecipientAddress { get; set;}

   [Required]
    public float CargoMass { get; set;}

    [Required]
    public DateTime DateOfReceiving { get; set;} = DateTime.Now;

    [Required]
    public DateTime CreatedAt { get; set;} = DateTime.Now;
}