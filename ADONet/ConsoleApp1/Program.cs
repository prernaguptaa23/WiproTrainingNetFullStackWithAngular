using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp1.Models;
using ConsoleApp1;

namespace ConsoleApp2
    {

        class Program
        {
            static void Main(string[] args)
            {
                CRUD c = new CRUD();
                List<Booking> bookings = c.GetBookings();
                foreach (Booking b in bookings)
                {
                    Console.WriteLine($"BookingId:{b.BookingId} | TripID:{b.TripID} | PassengerID:{b.PassengerID}|Status:{b.Status}");
                }
            }
        }
    }
}