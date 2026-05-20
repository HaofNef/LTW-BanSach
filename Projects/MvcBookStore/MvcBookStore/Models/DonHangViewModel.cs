using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MvcBookStore.Models
{
    public class DonHangViewModel
    {
        public DONDATHANG DonHang { get; set; }
        public KHACHHANG KhachHang { get; set; }
        public List<CHITIETDONTHANG> ChiTietDonHang { get; set; }
        public class DonHangSummaryViewModel
        {
            public int MaDonHang { get; set; }
            public DateTime? Ngaydat { get; set; }
            public DateTime? Ngaygiao { get; set; }
            public bool? Dathanhtoan { get; set; }
            public bool? Tinhtranggiaohang { get; set; }
            public List<ChiTietGiaoHangViewModel> ChiTietGiaoHang { get; set; }
        }

        public class ChiTietGiaoHangViewModel
        {
            public int Masach { get; set; }
            public int? Soluong { get; set; }
            public decimal? Dongia { get; set; }
            public string Tensach { get; set; } // Assuming SACH table has Tensach column
        }

    }
}