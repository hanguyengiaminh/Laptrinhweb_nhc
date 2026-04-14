using HaNguyenGiaMinh_4890.Models;

namespace HaNguyenGiaMinh_4890.Services;

public class InMemoryPhanAnhRepository : IPhanAnhRepository
{
    private readonly List<PhanAnh> _items = new();
    private int _nextId = 1;

    public int PeekNextId() => _nextId;

    public IEnumerable<PhanAnh> GetAll()
        => _items.OrderByDescending(x => x.Id);

    public PhanAnh? GetById(int id)
        => _items.FirstOrDefault(x => x.Id == id);

    public PhanAnh Add(PhanAnh item)
    {
        item.Id = _nextId++;
        _items.Add(item);
        return item;
    }

    public void Update(PhanAnh item)
    {
        var idx = _items.FindIndex(x => x.Id == item.Id);
        if (idx >= 0) _items[idx] = item;
    }

    public bool Delete(int id)
    {
        var x = GetById(id);
        if (x == null) return false;
        _items.Remove(x);
        return true;
    }
}