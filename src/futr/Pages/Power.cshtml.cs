using Microsoft.AspNetCore.Mvc;

namespace futr.Pages;

public class PowerModel : FutrPageModel
{
    public Models.Power? Item { get; private set; }
    public List<Models.Universe> Universes { get; private set; } = new();

    public PowerModel(FutrApp app) : base(app, nameof(PowerModel)) { }

    public IActionResult OnGet(string? id)
    {
        if (id == null) {
            Universes = Ui.ListedUniverses(App.Data).Where(u => u.Powers.Count > 0).ToList();
        } else {
            var item = App.Data.GetPower(id);
            if (item == null) {
                return NotFound();
            }
            Item = item;
        }

        return Page();
    }
}
