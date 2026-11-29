using Microsoft.AspNetCore.Mvc.RazorPages;
using NovaHarvest.Web.Models;

public class StatusModel : PageModel
{

    public string currentDate { get; set;} =  DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
    public int Visits { get; set; }

    public int visitas { get; set; } = 0;
    public void OnGet()
    {
        string currentDate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        SiteStats.Visits++;
        Visits = SiteStats.Visits;
        visitas++;
    }

}
