namespace NovaHarvest.Web.Models;

public class Surplus(string product, string producer, string village, DateTime harvestDate, int availableKg, 
                        int reservedKg, decimal pricePerKg, string? note = null)
{
    public string Product { get; set; } = product;
    public string Producer { get; set; } = producer;
    public string Village { get; set; } = village;
    public DateTime HarvestDate { get; set; } = harvestDate;
    public int AvailableKg { get; set; } = availableKg;
    public int ReservedKg { get; set; } = reservedKg;
    public decimal PricePerKg { get; set; } = pricePerKg;
    public string? Note { get; set; } = note;

}
