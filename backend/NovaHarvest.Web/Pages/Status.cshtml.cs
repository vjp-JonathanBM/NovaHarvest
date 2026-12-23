using Microsoft.AspNetCore.Mvc.RazorPages;
using NovaHarvest.Web.Models;

public class StatusModel : PageModel
{

    public string CurrentDate { get; set;} =  DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");

    public string ServerName = "";
    public void OnGet()
    {
        string CurrentDate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        ServerName = Environment.MachineName;
        SiteStats.Visits++;
    }

}
