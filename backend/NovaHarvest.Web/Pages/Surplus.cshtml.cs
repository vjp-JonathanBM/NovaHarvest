using Microsoft.AspNetCore.Mvc.RazorPages;
using NovaHarvest.Web.Models;

public class SurplusModel : PageModel
{
    private const decimal SURPLUSDISCOUNT = 0.30m;
    private const int BOXKG = 5;
    private const int SHELFLIFEDAYS = 7;
    private const int LOWSTOCKKG = 50;

    private readonly string [] status = ["¡Ultimos kilos!", "Agotado", "Disponible"];

    public Surplus surplus = new("Cereza Picota", "Huerta Los Castaños", "Cabezuela del Valle", 
            DateTime.Today.AddDays(-2) , 343, 120, 3.20m, "<b>Recoger antes de las 14:00</b>");

    public string ShowPackaging()
    {
        int packages, restKg;
        packages = surplus.AvailableKg / BOXKG;
        restKg = surplus.AvailableKg % BOXKG;
        return (restKg != 0)
        ? $"{packages} cajas de {BOXKG} kg y {restKg} kg sueltos"
        : $"{packages} cajas de {BOXKG} kg";
    }

    public int CalculateRemainingKg()
    {
        return surplus.AvailableKg - surplus.ReservedKg;
    }

    public decimal ShowPriceWithDiscount()
    {
        return surplus.PricePerKg * (1 - SURPLUSDISCOUNT);
    }

    public bool IsUrgent()
    {
        return CalculateRemainingDays() <= 2 &&
               surplus.AvailableKg - surplus.ReservedKg > 0;
    }
    public int CalculateRemainingDays()
    {
        DateTime expirationDate = surplus.HarvestDate.AddDays(SHELFLIFEDAYS);

        return (expirationDate.Date - DateTime.Today).Days;
    }

    public DateTime CalculateRemainingDate()
    {
        return surplus.HarvestDate.AddDays(SHELFLIFEDAYS);
    }

    public decimal ShowExcedentPrice()
    {
        return ShowPriceWithDiscount() * CalculateRemainingKg();
    }

    public string ShowStatus()
    {
        return CalculateRemainingKg() switch
        {
            0 => "Agotado",
            <= LOWSTOCKKG => "¡Últimos kilos!",
            _ => "Disponible"
        }; 
    }

}