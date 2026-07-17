using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Net;
using System.Web;
using System.Web.Mvc;
using FlightBookingWeb.Models;

namespace FlightBookingWeb.Areas.Admin.Controllers
{
    [Authorize(Roles = "SuperAdmin, Admin")]
    public class FlightsAdminController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Admin/FlightsAdmin
        public async Task<ActionResult> Index()
        {
            var flights = db.Flights.Include(f => f.Airline).Include(f => f.ArrivalAirport).Include(f => f.DepartureAirport);
            return View(await flights.ToListAsync());
        }

        // GET: Admin/FlightsAdmin/Details/5
        public async Task<ActionResult> Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Flight flight = await db.Flights.FindAsync(id);
            if (flight == null)
            {
                return HttpNotFound();
            }
            return View(flight);
        }

        // GET: Admin/FlightsAdmin/Create
        public ActionResult Create()
        {
            ViewBag.AirlineID = new SelectList(db.Airlines, "AirlineID", "AirlineName");
            ViewBag.ArrivalAirportID = new SelectList(db.Airports, "AirportID", "AirportName");
            ViewBag.DepartureAirportID = new SelectList(db.Airports, "AirportID", "AirportName");
            return View();
        }

        // POST: Admin/FlightsAdmin/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "FlightID,FlightNumber,DepartureAirportID,ArrivalAirportID,AirlineID,DepartureTime,ArrivalTime,Price,AvailableSeats,Promotion,ImageUrl")] Flight flight)
        {
            if (ModelState.IsValid)
            {
                db.Flights.Add(flight);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            ViewBag.AirlineID = new SelectList(db.Airlines, "AirlineID", "AirlineName", flight.AirlineID);
            ViewBag.ArrivalAirportID = new SelectList(db.Airports, "AirportID", "AirportName", flight.ArrivalAirportID);
            ViewBag.DepartureAirportID = new SelectList(db.Airports, "AirportID", "AirportName", flight.DepartureAirportID);
            return View(flight);
        }

        // GET: Admin/FlightsAdmin/Edit/5
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Flight flight = db.Flights.Find(id);
            if (flight == null)
            {
                return HttpNotFound();
            }
            ViewBag.AirlineID = new SelectList(db.Airlines, "AirlineID", "AirlineName", flight.AirlineID);
            ViewBag.ArrivalAirportID = new SelectList(db.Airports, "AirportID", "AirportName", flight.ArrivalAirportID);
            ViewBag.DepartureAirportID = new SelectList(db.Airports, "AirportID", "AirportName", flight.DepartureAirportID);
            return View(flight);
        }

        // POST: Admin/FlightsAdmin/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "FlightID,FlightNumber,DepartureAirportID,ArrivalAirportID,AirlineID,DepartureTime,ArrivalTime,Price,AvailableSeats,Promotion,ImageUrl")] Flight flight)
        {
            if (ModelState.IsValid)
            {
                db.Entry(flight).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.AirlineID = new SelectList(db.Airlines, "AirlineID", "AirlineName", flight.AirlineID);
            ViewBag.ArrivalAirportID = new SelectList(db.Airports, "AirportID", "AirportName", flight.ArrivalAirportID);
            ViewBag.DepartureAirportID = new SelectList(db.Airports, "AirportID", "AirportName", flight.DepartureAirportID);
            return View(flight);
        }

        // GET: Admin/FlightsAdmin/Delete/5
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Flight flight = await db.Flights.FindAsync(id);
            if (flight == null)
            {
                return HttpNotFound();
            }
            return View(flight);
        }

        // POST: Admin/FlightsAdmin/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            Flight flight = await db.Flights.FindAsync(id);
            db.Flights.Remove(flight);
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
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
