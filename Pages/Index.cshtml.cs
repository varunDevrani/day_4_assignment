using day4.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace day4.Pages;

public class IndexModel : PageModel
{
    public List<Food> foods = new List<Food>();
    public void OnGet()
    {
        foods = new List<Food> {
            new Food{ Name = "Pizza",      Category = "Italian",  Calories = 285, Origin = "Italy"  },
            new Food{ Name = "Sushi",      Category = "Japanese", Calories = 200, Origin = "Japan"  },
            new Food{ Name = "Tacos",      Category = "Mexican",  Calories = 210, Origin = "Mexico" },
            new Food{ Name = "Biryani",    Category = "Indian",   Calories = 350, Origin = "India"  },
            new Food{ Name = "Croissant",  Category = "French",   Calories = 272, Origin = "France" },
        };
    }
}
