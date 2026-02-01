using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class StudentController : Controller
    {
        // Danh sách lưu tạm sinh viên (demo)
        private static List<Student> danhSachSV = new List<Student>();
        public IActionResult Index()
        {
            return View();
        }

        // POST: /Student/Index
        [HttpPost]
        public IActionResult Index(Student sv)
        {
            danhSachSV.Add(sv);

            // đếm số SV cùng chuyên ngành
            int soLuong = danhSachSV
                .Count(s => s.ChuyenNganh == sv.ChuyenNganh);

            ViewBag.SoLuong = soLuong;

            return View("ShowKQ", sv);
        }

        // GET: /Student/ShowKQ
        public IActionResult ShowKQ()
        {
            return View();
        }
    }
}
