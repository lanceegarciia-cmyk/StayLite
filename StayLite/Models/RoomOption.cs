namespace StayLite
{
    public class RoomOption
    {
        public RoomOption(int roomNumber, string type, decimal price)
        {
            RoomNumber = roomNumber;
            Type = type;
            Price = price;
        }

        public int RoomNumber { get; private set; }
        public string Type { get; private set; }
        public decimal Price { get; private set; }

        public override string ToString()
        {
            return RoomNumber + " - " + Type;
        }
    }
}
