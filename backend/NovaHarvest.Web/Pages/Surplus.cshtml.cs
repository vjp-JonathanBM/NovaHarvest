using Microsoft.AspNetCore.Mvc.RazorPages;
using NovaHarvest.Web.Models;

public class SurplusModel : PageModel
{
    private const decimal SurplusDiscount = 0.30m;
    private const int BoxKg = 5;
    private const int ShelfLifeDays = 7;
    private const int LowStockKg = 50;

    public int KgPerBox;
    public int Packages;
    public int RestKg;

    private readonly string [] status = ["¡Ultimos kilos!", "Agotado", "Disponible"];

    public Surplus surplus = new("Cereza Picota", "Huerta Los Castaños", "Cabezuela del Valle", 
            DateTime.Today.AddDays(-2) , 343, 120, 3.20m, "<b>Recoger antes de las 14:00</b>");

    public void OnGet()
    {
        KgPerBox = BoxKg;
        Packages = surplus.AvailableKg / BoxKg;
        RestKg = surplus.AvailableKg % BoxKg;
    }

    public int CalculateRemainingKg()
    {
        return surplus.AvailableKg - surplus.ReservedKg;
    }

    public decimal ShowPriceWithDiscount()
    {
        return surplus.PricePerKg * (1 - SurplusDiscount);
    }

    public bool IsUrgent()
    {
        return CalculateRemainingDays() <= 2 &&
               surplus.AvailableKg - surplus.ReservedKg > 0;
    }
    public int CalculateRemainingDays()
    {
        DateTime expirationDate = surplus.HarvestDate.AddDays(ShelfLifeDays);

        return (expirationDate.Date - DateTime.Today).Days;
    }

    public DateTime CalculateRemainingDate()
    {
        return surplus.HarvestDate.AddDays(ShelfLifeDays);
    }

    public decimal ShowExcedentPrice()
    {
        return ShowPriceWithDiscount() * CalculateRemainingKg();
    }

    public string ShowStatus()
    {
        return CalculateRemainingKg() switch
        {
            0 => status[1],
            <= LowStockKg => status[0],
            _ => status[2]
        }; 
    }

}