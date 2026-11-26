using Microsoft.AspNetCore.Mvc.RazorPages;

public class StatusModel : PageModel
{

    public string currentDate { get; set;} =  DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");

    public void OnGet()
    {
        string currentDate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        
    }

}
