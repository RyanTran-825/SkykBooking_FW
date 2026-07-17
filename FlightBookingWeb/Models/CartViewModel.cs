using System.Collections.Generic;
using System.Linq;

namespace FlightBookingWeb.Models 
{
    public class CartItem
    {
        public Flight Flight { get; set; }
        public int Quantity { get; set; }
    }

    public class CartViewModel
    {
        public List<CartItem> Items { get; private set; }

        public float TotalPrice => Items.Sum(i => i.Flight.Price * i.Quantity);

        public CartViewModel()
        {
            Items = new List<CartItem>();
        }

        public void AddItem(Flight flight, int quantity)
        {
            var existingItem = Items.FirstOrDefault(i => i.Flight.FlightID == flight.FlightID);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                Items.Add(new CartItem { Flight = flight, Quantity = quantity });
            }
        }

        public void RemoveItem(int flightId)
        {
            Items.RemoveAll(i => i.Flight.FlightID == flightId);
        }
    }
}