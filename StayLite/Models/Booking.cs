using System;

namespace StayLite
{
    public class Booking
    {
        public string GuestName { get; set; }
        public int RoomNumber { get; set; }
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; }

        public int Nights
        {
            get { return (CheckOut.Date - CheckIn.Date).Days; }
        }
    }
}
