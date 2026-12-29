using Microsoft.AspNetCore.Mvc.RazorPages;
using NovaHarvest.Web.Models;

public class SurplusModel : PageModel
{
    private const decimal SurplusDiscount = 0.30m;
    private const int BoxKg = 5;
    private const int ShelfLifeDays = 7;
    private const int LowStockKg = 50;

    public int RemainingKg;
    public string RemainingKgText = "";
    public int KgPerBox;
    public int Packages;
    public int RestKg;
    public bool Urgent;

    private readonly string [] status = ["¡Ultimos kilos!", "Agotado", "Disponible"];

    public Surplus Surplus {get; } = new("Cereza Picota", "Huerta Los Castaños", "Cabezuela del Valle", 
            DateTime.Today.AddDays(-2) , 343, 120, 3.20m, "<b>Recoger antes de las 14:00</b>");

    public DateTime RemainingDate { get; private set; }
    public int RemainingDays { get; private set; }
    public decimal PriceWithDiscount { get; private set; }
    public decimal ExcedentPrice { get; private set; }

    public void OnGet()
    {
        KgPerBox = BoxKg;
        RemainingKg = Surplus.AvailableKg - Surplus.ReservedKg;
        Packages = RemainingKg / BoxKg;
        RestKg = RemainingKg % BoxKg;

        RemainingDate = Surplus.HarvestDate.AddDays(ShelfLifeDays);
        RemainingDays = (RemainingDate.Date - DateTime.Today).Days;
        PriceWithDiscount = Surplus.PricePerKg * (1 - SurplusDiscount);
        ExcedentPrice = PriceWithDiscount * RemainingKg;

        Urgent = RemainingDays <= 2 && RemainingKg > 0;
        RemainingKgText = RemainingKg switch
        {
            0 => status[1],
            <= LowStockKg => status[0],
            _ => status[2]
        }; 

    }

}