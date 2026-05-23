using System.Data;

namespace StayLite
{
    public static class SampleRoomData
    {
        public static DataTable CreateRoomsTable()
        {
            DataTable table = new DataTable();
            table.Columns.Add("room_number", typeof(int));
            table.Columns.Add("type", typeof(string));
            table.Columns.Add("status", typeof(string));
            table.Columns.Add("price", typeof(decimal));

            table.Rows.Add(101, "Single", "Available", 1200m);
            table.Rows.Add(102, "Double", "Available", 1800m);
            table.Rows.Add(103, "Single", "Available", 1200m);
            table.Rows.Add(104, "Family", "Available", 2600m);
            table.Rows.Add(201, "Deluxe", "Available", 3200m);
            table.Rows.Add(202, "Suite", "Available", 4500m);
            table.Rows.Add(203, "Deluxe", "Available", 3200m);
            table.Rows.Add(301, "Executive", "Available", 5200m);
            table.Rows.Add(302, "Executive", "Available", 5200m);

            return table;
        }
    }
}
