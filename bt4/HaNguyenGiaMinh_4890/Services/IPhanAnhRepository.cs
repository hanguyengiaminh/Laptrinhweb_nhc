using HaNguyenGiaMinh_4890.Models;

namespace HaNguyenGiaMinh_4890.Services;

public interface IPhanAnhRepository
{
    int PeekNextId();
    IEnumerable<PhanAnh> GetAll();
    PhanAnh? GetById(int id);

    PhanAnh Add(PhanAnh item);
    void Update(PhanAnh item);
    bool Delete(int id);
}