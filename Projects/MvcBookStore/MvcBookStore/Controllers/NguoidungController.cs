using MvcBookStore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Threading;
using PagedList;
using static MvcBookStore.Models.DonHangViewModel;

namespace MvcBookStore.Controllers
{
    public class NguoidungController : Controller
    {
        dbQLBansachDataContext db = new dbQLBansachDataContext();
        // GET: Nguoidung
        public ActionResult Index()
        {
            if (Session["Taikhoan"] == null)
            {
                return RedirectToAction("Dangnhap", "Nguoidung");
            }

            // Lấy thông tin khách hàng từ session
            KHACHHANG kh = (KHACHHANG)Session["Taikhoan"];

            // Nếu không tìm thấy khách hàng, chuyển hướng đến trang đăng nhập
            if (kh == null)
            {
                return RedirectToAction("Dangnhap", "Nguoidung");
            }

            // Truyền thông tin khách hàng sang view
            return View(kh);
        }
        [HttpGet]
        public ActionResult Edit(int id)
        {
            // Lấy thông tin khách hàng từ cơ sở dữ liệu
            KHACHHANG kh = db.KHACHHANGs.SingleOrDefault(n => n.MaKH == id);

            if (kh == null)
            {
                // Nếu không tìm thấy khách hàng, trả về lỗi 404
                return HttpNotFound();
            }

            // Trả về trang view Edit với thông tin khách hàng
            return View(kh);
        }

        // POST: Nguoidung/Edit/{id}
        [HttpPost]
        public ActionResult Edit(int id, KHACHHANG khachhang)
        {
            try
            {
                // Tìm khách hàng trong cơ sở dữ liệu
                KHACHHANG kh = db.KHACHHANGs.SingleOrDefault(n => n.MaKH == id);

                if (kh == null)
                {
                    // Nếu không tìm thấy khách hàng, trả về lỗi 404
                    return HttpNotFound();
                }

                // Cập nhật thông tin khách hàng
                kh.HoTen = khachhang.HoTen;
                kh.DiachiKH = khachhang.DiachiKH;
                kh.DienthoaiKH = khachhang.DienthoaiKH;
                kh.Email = khachhang.Email;
                kh.Ngaysinh = khachhang.Ngaysinh;

                // Lưu thay đổi vào cơ sở dữ liệu
                db.SubmitChanges();

                // Sau khi chỉnh sửa thành công, chuyển hướng về trang Index
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                // Xử lý lỗi nếu có
                ModelState.AddModelError("", "Có lỗi xảy ra khi cập nhật thông tin!");
                return View(khachhang);
            }
        }
        public ActionResult DetailsDonHang(int id)
        {
            // Find the order by MaDonHang (order ID)
            var donhang = db.DONDATHANGs.SingleOrDefault(dh => dh.MaDonHang == id);

            if (donhang == null)
            {
                return HttpNotFound();
            }

            // Get the order details (list of books in the order)
            var chitietDonhang = db.CHITIETDONTHANGs.Where(ct => ct.MaDonHang == id).ToList();

            // Create a view model to pass the order and order details
            var viewModel = new DonHangViewModel
            {
                DonHang = donhang,
                ChiTietDonHang = chitietDonhang
            };

            return View(viewModel);
        }
        public ActionResult SummaryDonHang(int id)
        {
            var chiTietGiaoHang = db.CHITIETDONTHANGs
                .Where(ct => ct.MaDonHang == id)
                .ToList();

            if (chiTietGiaoHang == null || !chiTietGiaoHang.Any())
            {
                return HttpNotFound();
            }

            // Calculate total quantity and total amount
            var totalQuantity = chiTietGiaoHang.Sum(ct => ct.Soluong ?? 0);
            var totalAmount = chiTietGiaoHang.Sum(ct => (ct.Dongia ?? 0) * (ct.Soluong ?? 0));

            ViewBag.TotalQuantity = totalQuantity;
            ViewBag.TotalAmount = totalAmount;

            return View(chiTietGiaoHang);
        }


        [HttpGet]
        public ActionResult Dangky()
        {
            return View();
        }

        //POST: Ham Dangky(post) nhan du lieu tu trang Dangky và thuc hien viec thuc hien tao moi du lieu
        [HttpPost]
        public ActionResult Dangky(FormCollection collection,KHACHHANG kh)
        {
            //Gan cac gia tri nguoi dung nhap nhap du lieu cho cac bien
            var hoten = collection["HotenKH"];
            var tendn = collection["TenDN"];
            var matkhau = collection["Matkhau"];
            var matkhaunhaplai = collection["Matkhaunhaplai"];
            var email = collection["Email"];
            var diachi = collection["Diachi"];
            var dienthoai = collection["Dienthoai"];
            var ngaysinh = String.Format("{0:MM/dd/yyyy}", collection["Ngaysinh"]);
            if (String.IsNullOrEmpty(hoten))
            {
                ViewData["Loi1"] = "Họ tên khách hàng không được để trống!";
            }
            else if(String.IsNullOrEmpty(tendn))
            {
                ViewData["Loi2"] = "Tên đăng nhập không thể để trống!";
            }
            else if (String.IsNullOrEmpty(matkhau))
            {
                ViewData["Loi3"] = "Mật khẩu không thể để trống!";
            }
            else if (String.IsNullOrEmpty(matkhaunhaplai))
            {
                ViewData["Loi4"] = "Mật khẩu nhập lại không thể để trống!";
            }
            else if (matkhaunhaplai != matkhau)
            {
                ViewData["Loi4"] = "Mật khẩu nhập lại khác mật khẩu";
            }
            else if (String.IsNullOrEmpty(email))
            {
                ViewData["Loi5"] = "Email không thể để trống!";
            }
            else if (String.IsNullOrEmpty(diachi))
            {
                ViewData["Loi6"] = "Địa chỉ không thể để trống!";
            }
            else if (String.IsNullOrEmpty(dienthoai))
            {
                ViewData["Loi7"] = "Số quần áo không thể để trống!";
            }
            else
            {
                dbQLBansachDataContext db = new dbQLBansachDataContext();
                //Gan gia tri cho doi tuong duoc tao moi (kh)
                kh.HoTen = hoten;
                kh.Taikhoan = tendn;
                kh.Matkhau = matkhau;
                kh.Email = email;
                kh.DiachiKH = diachi;
                kh.DienthoaiKH = dienthoai;
                kh.Ngaysinh = DateTime.Parse(ngaysinh);
                db.KHACHHANGs.InsertOnSubmit(kh);
                db.SubmitChanges();
                return RedirectToAction("Dangnhap");
            }
            return this.Dangky();
        }
        [HttpGet]
        public ActionResult Dangnhap()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Dangnhap(FormCollection collection)
        {
            //Gan cac gia tri nguoi dung nhap vao cac bien
            var tendn = collection["TenDN"];
            var matkhau = collection["Matkhau"];
            if (String.IsNullOrEmpty(tendn))
            {
                ViewData["Loi1"] = "Chưa nhập tên đăng nhập!";
            }   
            else if (String.IsNullOrEmpty(matkhau))
            {
                ViewData["Loi2"] = "Chưa nhập mật khẩu!";
            }
            else
            {
                dbQLBansachDataContext db = new dbQLBansachDataContext();
                //Gan cac doi tuong duoc tao moi(kh)
                KHACHHANG kh = db.KHACHHANGs.SingleOrDefault(n => n.Taikhoan == tendn && n.Matkhau == matkhau);
                if (kh != null)
                {
                    //ViewBag.Thongbao = "Chúc mừng đăng nhập thành công!";
                    Session["Taikhoan"] = kh;
                    Session["TDN"] = kh.HoTen;
                    return RedirectToAction("DatHang", "Giohang");
                }
                else
                    ViewBag.Thongbao = "Tên đăng nhập hoặc mật khẩu không đúng!";
            }
            return View();
        }
        public ActionResult DonHang(int? page)
        {
            if (Session["TDN"] == null)
            {
                return RedirectToAction("Dangnhap", "Nguoidung");
            }
            int pageNumber = (page ?? 1);
            int pageSize = 10;
            //return View(db.SACHes.ToList());
            return View(db.DONDATHANGs.ToList().OrderBy(n => n.MaDonHang).ToPagedList(pageNumber, pageSize));
        }
        public ActionResult DonHangSummary(int? page)
        {
            if (Session["Taikhoan"] == null)
            {
                return RedirectToAction("Dangnhap", "Nguoidung");
            }

            // Get customer info from session
            KHACHHANG kh = (KHACHHANG)Session["Taikhoan"];

            // Fetch orders for the logged-in customer
            var orders = db.DONDATHANGs.Where(dh => dh.MaKH == kh.MaKH).ToList();

            // Prepare the summary view model
            var orderSummaries = orders.Select(order => new DonHangViewModel.DonHangSummaryViewModel
            {
                MaDonHang = order.MaDonHang,
                Ngaydat = order.Ngaydat,
                Ngaygiao = order.Ngaygiao,
                Dathanhtoan = order.Dathanhtoan,
                Tinhtranggiaohang = order.Tinhtranggiaohang,
                ChiTietGiaoHang = db.CHITIETDONTHANGs
                    .Where(ct => ct.MaDonHang == order.MaDonHang)
                    .Select(ct => new DonHangViewModel.ChiTietGiaoHangViewModel
                    {
                        Masach = ct.Masach,
                        Soluong = ct.Soluong,
                        Dongia = ct.Dongia,
                        Tensach = db.SACHes.Single(s => s.Masach == ct.Masach).Tensach // Ensure the SACH table is referenced properly
                    }).ToList()
            }).ToList();

            int pageNumber = (page ?? 1);
            int pageSize = 10;

            return View(orderSummaries.ToPagedList(pageNumber, pageSize));
        }
    }
}