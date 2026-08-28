namespace versta_test.Models;

public class OrderViewModel  
{
    public string SenderCity { get; set; }
    public string SenderAddress { get; set; }
    public string RecipientCity { get; set; }
    public string RecipientAddress { get; set; }
    public float CargoMass { get; set; }
    public DateTime DateOfReceiving { get; set; }
}