using System;
using System.Linq;
using System.Web.Mvc;
using FlightBookingWeb.Models; 
using System.Data.Entity;
using PagedList;
using System.Collections.Generic;

namespace FlightBookingWeb.Controllers
{
    public class FlightsController : Controller
    {
        private readonly ApplicationDbContext db = new ApplicationDbContext();
        // GET: Flights
        public ActionResult Index(string fromCity, string toCity, DateTime? departureDate, int? airlineId, string sortOrder, int? page)
        {
            ViewBag.CurrentFromCity = fromCity;
            ViewBag.CurrentToCity = toCity;
            ViewBag.CurrentDepartureDate = departureDate;
            ViewBag.CurrentSort = sortOrder;
            ViewBag.CurrentAirlineId = airlineId;
            ViewBag.PriceSortParam = String.IsNullOrEmpty(sortOrder) ? "price_desc" : "";

            bool isSearch = !String.IsNullOrEmpty(fromCity) || !String.IsNullOrEmpty(toCity) || (departureDate != null) || (airlineId != null && airlineId > 0);
            ViewBag.IsSearch = isSearch;

            var airlineList = db.Airlines.ToList();
            airlineList.Insert(0, new Airline { AirlineID = 0, AirlineName = "Tất cả Hãng bay" });
            ViewBag.Airlines = new SelectList(airlineList, "AirlineID", "AirlineName", airlineId);

            var flightsQuery = db.Flights.Include(f => f.Airline)
                                         .Include(f => f.DepartureAirport)
                                         .Include(f => f.ArrivalAirport)
                                         .AsQueryable();
            flightsQuery = flightsQuery.Where(f => f.DepartureTime > DateTime.Now);

            var allAirports = db.Airports.ToList();

            if (!String.IsNullOrEmpty(fromCity))
            {
                var normalizedFrom = StringUtils.RemoveDiacritics(fromCity);
                var matchingDepIds = allAirports
                    .Where(a => StringUtils.RemoveDiacritics(a.City).Contains(normalizedFrom))
                    .Select(a => a.AirportID).ToList();
                flightsQuery = flightsQuery.Where(f => matchingDepIds.Contains(f.DepartureAirportID));
            }

            if (!String.IsNullOrEmpty(toCity))
            {
                var normalizedTo = StringUtils.RemoveDiacritics(toCity);
                var matchingArrIds = allAirports
                    .Where(a => StringUtils.RemoveDiacritics(a.City).Contains(normalizedTo))
                    .Select(a => a.AirportID).ToList();
                flightsQuery = flightsQuery.Where(f => matchingArrIds.Contains(f.ArrivalAirportID));
            }

            if (departureDate != null)
            {
                flightsQuery = flightsQuery.Where(f => DbFunctions.TruncateTime(f.DepartureTime) == DbFunctions.TruncateTime(departureDate));
            }

            if (airlineId != null && airlineId > 0)
            {
                flightsQuery = flightsQuery.Where(f => f.AirlineID == airlineId);
            }

            var flightList = flightsQuery.ToList();

            decimal GetRealPrice(Flight f)
            {
                decimal originalPrice = (decimal)f.Price;
                if (string.IsNullOrEmpty(f.Promotion)) return originalPrice;

                var match = System.Text.RegularExpressions.Regex.Match(f.Promotion, @"\d+");
                if (match.Success)
                {
                    int percent = int.Parse(match.Value);
                    if (percent > 0 && percent < 100)
                    {
                        return originalPrice * (100 - percent) / 100;
                    }
                }
                return originalPrice;
            }

            switch (sortOrder)
            {
                case "price_desc":
                    flightList = flightList.OrderByDescending(f => GetRealPrice(f)).ToList();
                    break;
                default:
                    flightList = flightList.OrderBy(f => GetRealPrice(f)).ToList();
                    break;
            }

            // 6. PHÂN TRANG
            int pageSize = 6;
            int pageNumber = (page ?? 1);

            return View(flightList.ToPagedList(pageNumber, pageSize));
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}