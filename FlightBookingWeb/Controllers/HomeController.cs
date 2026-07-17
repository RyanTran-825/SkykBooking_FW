using FlightBookingWeb.Models;
using PagedList;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;

namespace FlightBookingWeb.Controllers
{
    public class HomeController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext(); 

        public ActionResult Index()
        {
            var featuredFlights = db.Flights
                                    .Include(f => f.Airline)
                                    .Include(f => f.DepartureAirport)
                                    .Include(f => f.ArrivalAirport)
                                    .Where(f => f.DepartureTime > DateTime.Now)
                                    .OrderBy(f => f.DepartureTime) 
                                    .Take(6) 
                                    .ToList();

            return View(featuredFlights);
        }
        public ActionResult About()
        {
            return View();
        }
        public ActionResult Contact(string fromCity, string toCity, int? airlineId, string discountRange, string sortOrder, int? page)
        {
            ViewBag.CurrentFromCity = fromCity;
            ViewBag.CurrentToCity = toCity;
            ViewBag.CurrentAirlineId = airlineId;
            ViewBag.CurrentDiscountRange = discountRange;
            ViewBag.CurrentSort = sortOrder;

            var airlineList = db.Airlines.ToList();
            airlineList.Insert(0, new Airline { AirlineID = 0, AirlineName = "Tất cả Hãng bay" });
            ViewBag.Airlines = new SelectList(airlineList, "AirlineID", "AirlineName", airlineId ?? 0);

            ViewBag.Vouchers = db.Vouchers
                            .Where(v => v.IsActive && v.ExpiryDate >= DateTime.Now && v.Quantity > 0)
                            .OrderBy(v => v.ExpiryDate)
                            .ToList();

            string NormalizeText(string text)
            {
                if (string.IsNullOrWhiteSpace(text)) return string.Empty;
                text = text.ToLowerInvariant().Normalize(System.Text.NormalizationForm.FormD);
                var sb = new System.Text.StringBuilder();
                foreach (var c in text)
                    if (System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark) sb.Append(c);
                return System.Text.RegularExpressions.Regex.Replace(sb.ToString().Normalize(System.Text.NormalizationForm.FormC).Replace('đ', 'd'), @"\s+", " ").Trim();
            }

            var flights = db.Flights
                .Include(f => f.Airline)
                .Include(f => f.DepartureAirport)
                .Include(f => f.ArrivalAirport)
                .Where(f => !string.IsNullOrEmpty(f.Promotion))
                .Where(f => f.DepartureTime > DateTime.Now)
                .ToList();

            var calculatedFlights = flights.Select(f => {
                decimal originalPrice = (decimal)f.Price;
                decimal finalPrice = originalPrice;
                int pPercent = 0;

                if (!string.IsNullOrEmpty(f.Promotion))
                {
                    var matches = System.Text.RegularExpressions.Regex.Matches(f.Promotion, @"\d+");
                    foreach (System.Text.RegularExpressions.Match match in matches)
                    {
                        if (int.TryParse(match.Value, out int val) && val > 0 && val < 100)
                        {
                            pPercent = val;
                            finalPrice = originalPrice * (100 - pPercent) / 100;
                            break;
                        }
                    }
                }

                return new
                {
                    FlightObject = f,
                    CityFromNorm = NormalizeText(f.DepartureAirport.City),
                    CityToNorm = NormalizeText(f.ArrivalAirport.City),
                    RealPrice = finalPrice,
                    Percent = pPercent 
                };
            }).ToList();


            if (!string.IsNullOrWhiteSpace(fromCity))
            {
                string term = NormalizeText(fromCity);
                calculatedFlights = calculatedFlights.Where(x => x.CityFromNorm.Contains(term)).ToList();
            }
            if (!string.IsNullOrWhiteSpace(toCity))
            {
                string term = NormalizeText(toCity);
                calculatedFlights = calculatedFlights.Where(x => x.CityToNorm.Contains(term)).ToList();
            }
            if (airlineId.HasValue && airlineId.Value > 0)
            {
                calculatedFlights = calculatedFlights.Where(x => x.FlightObject.AirlineID == airlineId.Value).ToList();
            }

            if (!string.IsNullOrEmpty(discountRange))
            {
                switch (discountRange)
                {
                    case "small": // Dưới 20%
                        calculatedFlights = calculatedFlights.Where(x => x.Percent < 20).ToList();
                        break;
                    case "medium": // 20% - 50%
                        calculatedFlights = calculatedFlights.Where(x => x.Percent >= 20 && x.Percent <= 50).ToList();
                        break;
                    case "large": // Trên 50%
                        calculatedFlights = calculatedFlights.Where(x => x.Percent > 50).ToList();
                        break;
                }
            }

            if (sortOrder == "price_desc")
                calculatedFlights = calculatedFlights.OrderByDescending(x => x.RealPrice).ToList();
            else
                calculatedFlights = calculatedFlights.OrderBy(x => x.RealPrice).ToList();

            int pageSize = 6;
            int pageNumber = page ?? 1;
            var resultList = calculatedFlights.Select(x => x.FlightObject).ToPagedList(pageNumber, pageSize);

            ViewBag.IsSearch = !string.IsNullOrEmpty(fromCity) || !string.IsNullOrEmpty(toCity) || airlineId > 0 || !string.IsNullOrEmpty(discountRange);

            return View(resultList);
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        public JsonResult SearchAirports(string term)
        {
            if (string.IsNullOrEmpty(term))
            {
                return Json(new List<string>(), JsonRequestBehavior.AllowGet);
            }

            var normalizedTerm = StringUtils.RemoveDiacritics(term);

            var airports = db.Airports.ToList()
                .Where(a =>
                    StringUtils.RemoveDiacritics(a.City).Contains(normalizedTerm) ||
                    StringUtils.RemoveDiacritics(a.AirportName).Contains(normalizedTerm) ||
                    a.IataCode.ToLower().Contains(normalizedTerm)) 
                .Select(a => new {
                    label = a.City + " (" + a.IataCode + ") - " + a.AirportName,
                    value = a.City
                })
                .Take(10)
                .ToList();

            return Json(airports, JsonRequestBehavior.AllowGet);
        }
    }
}