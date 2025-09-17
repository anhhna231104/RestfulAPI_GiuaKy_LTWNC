using mvc_banhang.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace mvc_banhang.Controllers
{
    public class TrangChuController : Controller
    {
        // GET: TrangChu
        public ActionResult Index()
        {
            return View();

        }
        public ActionResult pageChiTietMon(int id)
        {
            mvc_banhang.Models.dbQUANLYNHAHANGEntities1 db = new mvc_banhang.Models.dbQUANLYNHAHANGEntities1();
            var tbSanpham = from tbMENU in db.tbMENUs
                            where tbMENU.IDMON == id
                            select tbMENU;
            return View(tbSanpham.ToList<mvc_banhang.Models.tbMENU>());
        }

        public ActionResult pageDanhSachMon(int id)
        {
            ViewBag.ID = id;
            return View ();
        }
    }
}