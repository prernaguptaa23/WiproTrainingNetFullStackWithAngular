using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp1.Models;
using Microsoft.IdentityModel.Protocols;

namespace ConsoleApp1.Models
{

    public class CRUD
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["MyConnection"].ToString());
        public List<Booking> GetBookings()
        {
            List<Booking> bookinglist = new List<Booking>();
            SqlCommand cmd = new SqlCommand("select * from bookings", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            foreach (DataRow drow in dt.Rows)
            {
                Booking b = new Booking()
                {
                    BookingId = int.Parse(drow["BookingId"].ToString()),
                    TripID = int.Parse(drow["TripID"].ToString()),
                    PassengerID = int.Parse(drow["PassengerID"].ToString()),
                    Status = drow["Status"].ToString()
                };
                bookinglist.Add(b);
            }
            return bookinglist;
        }
    }
}