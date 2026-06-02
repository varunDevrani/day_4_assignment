# Day 4 Practical

## Output
![Output](./images/output.png)

## Models/Food.cs
```cs
public struct Food
{
    public string Name;
    public string Category;
    public int Calories;
    public string Origin;
}
```

## Pages/index.cshtml.cs
```cs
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
```

## Pages/index.cshtml
```
<h1>Food Table</h1>

<table>
    <thead>
        <tr>
            <th>Name</th>
            <th>Category</th>
            <th>Calories</th>
            <th>Origin</th>
        </tr>
    </thead>
    <tbody>
        @foreach (var food in Model.foods)
        {
            <tr>
                <td>@food.Name</td>
                <td>@food.Category</td>
                <td>@food.Calories</td>
                <td>@food.Origin</td>
            </tr>
        }
    </tbody>
</table>
```