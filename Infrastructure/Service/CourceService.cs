using Domain.Models;

namespace Infrastructure.Service;

public class CourceService
{
    List<Cource> cources = new List<Cource>();

    public List<Cource> GetCources()
    {
        return cources;
    }

    public void AddCource(Cource cource)
    {
        cources.Add(cource);
    }
    public void UpdateCource(Cource cource)
    {
        var existing = cources.Find(c => c.Id == cource.Id);
        if(existing != null)
        {
            existing.Description = cource.Description;
            existing.Fee = cource.Fee;
            existing.Title = cource.Title;
            existing.HasDiscount = cource.HasDiscount;
        }
    }

    public void DeleteCource(int id)
    {
        var existing = cources.Find(c=>c.Id == id);
        if(existing != null)
        {
            cources.Remove(existing);
        }
    }
}
