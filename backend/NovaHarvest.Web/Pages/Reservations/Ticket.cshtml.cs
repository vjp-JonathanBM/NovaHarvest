using Microsoft.AspNetCore.Mvc.RazorPages;

public class TicketModel : PageModel
{
    public string Reservation = "RES-0001";
    public string Product = "Cereza Picota";
    public int Kg = 20;
    public string Harvest = "Cooperativa del Valle del Jerte";

    public DateTime DateGenerated { get; set; }

        public void OnGet()
        {
            DateGenerated = DateTime.Now;
        }
}