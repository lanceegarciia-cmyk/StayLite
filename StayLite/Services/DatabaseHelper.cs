using System;
using System.Configuration;
using System.Data;
using Npgsql;

namespace StayLite
{
    public class DatabaseHelper
    {
        private readonly string _connectionString;

        public DatabaseHelper()
        {
            ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings["StayLiteDatabase"];

            if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
            {
                throw new ConfigurationErrorsException(
                    "Missing StayLiteDatabase connection string in App.config.");
            }

            _connectionString = settings.ConnectionString;
        }

        public DataTable GetRooms()
        {
            DataTable rooms = new DataTable();

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(_connectionString))
                {
                    string query = "SELECT room_number, type, status, price FROM rooms ORDER BY room_number";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        connection.Open();

                        using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(command))
                        {
                            adapter.Fill(rooms);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error loading rooms: " + ex.Message);
            }

            return rooms;
        }

        public bool SaveBooking(Booking booking)
        {
            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(_connectionString))
                {
                    string query = @"INSERT INTO bookings
                                    (guest_name, room_number, check_in, check_out, nights, total_price, status)
                                    VALUES
                                    (@guest_name, @room_number, @check_in, @check_out, @nights, @total_price, @status)";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@guest_name", booking.GuestName);
                        command.Parameters.AddWithValue("@room_number", booking.RoomNumber);
                        command.Parameters.AddWithValue("@check_in", booking.CheckIn);
                        command.Parameters.AddWithValue("@check_out", booking.CheckOut);
                        command.Parameters.AddWithValue("@nights", booking.Nights);
                        command.Parameters.AddWithValue("@total_price", booking.TotalPrice);
                        command.Parameters.AddWithValue("@status", string.IsNullOrWhiteSpace(booking.Status) ? "Confirmed" : booking.Status);

                        connection.Open();

                        int rows = command.ExecuteNonQuery();
                        return rows > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error saving booking: " + ex.Message);
            }
        }

        public DataTable GetBookings()
        {
            DataTable bookings = new DataTable();

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(_connectionString))
                {
                    string query = @"SELECT guest_name, room_number, check_in, check_out, nights, total_price, status
                                    FROM bookings
                                    ORDER BY check_in DESC, guest_name";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        connection.Open();

                        using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(command))
                        {
                            adapter.Fill(bookings);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error loading bookings: " + ex.Message);
            }

            return bookings;
        }

        public bool HasOverlappingBooking(int roomNumber, DateTime checkIn, DateTime checkOut)
        {
            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(_connectionString))
                {
                    string query = @"SELECT COUNT(*)
                                    FROM bookings
                                    WHERE room_number = @room_number
                                      AND check_in < @check_out
                                      AND check_out > @check_in
                                      AND status <> 'Completed'";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@room_number", roomNumber);
                        command.Parameters.AddWithValue("@check_in", checkIn.Date);
                        command.Parameters.AddWithValue("@check_out", checkOut.Date);
                        connection.Open();

                        long count = Convert.ToInt64(command.ExecuteScalar());
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error checking booking overlap: " + ex.Message);
            }
        }

        public bool AddRoom(Room room)
        {
            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(_connectionString))
                {
                    string query = @"INSERT INTO rooms
                                    (room_number, type, status, price)
                                    VALUES
                                    (@room_number, @type, @status, @price)";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        AddRoomParameters(command, room);
                        connection.Open();

                        int rows = command.ExecuteNonQuery();
                        return rows > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error adding room: " + ex.Message);
            }
        }

        public bool UpdateRoom(Room room)
        {
            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(_connectionString))
                {
                    string query = @"UPDATE rooms
                                    SET type = @type,
                                        status = @status,
                                        price = @price
                                    WHERE room_number = @room_number";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        AddRoomParameters(command, room);
                        connection.Open();

                        int rows = command.ExecuteNonQuery();
                        return rows > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating room: " + ex.Message);
            }
        }

        public bool DeleteRoom(int roomNumber)
        {
            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(_connectionString))
                {
                    string query = "DELETE FROM rooms WHERE room_number = @room_number";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@room_number", roomNumber);
                        connection.Open();

                        int rows = command.ExecuteNonQuery();
                        return rows > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error deleting room: " + ex.Message);
            }
        }

        public bool UpdateRoomStatus(int roomNumber, string status)
        {
            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(_connectionString))
                {
                    string query = "UPDATE rooms SET status = @status WHERE room_number = @room_number";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@room_number", roomNumber);
                        command.Parameters.AddWithValue("@status", status);
                        connection.Open();

                        int rows = command.ExecuteNonQuery();
                        return rows > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating room status: " + ex.Message);
            }
        }

        public bool CompleteBooking(int roomNumber, string guestName, DateTime checkIn, DateTime checkOut)
        {
            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(_connectionString))
                {
                    string query = @"UPDATE bookings
                                    SET status = 'Completed'
                                    WHERE room_number = @room_number
                                      AND guest_name = @guest_name
                                      AND check_in = @check_in
                                      AND check_out = @check_out
                                      AND status <> 'Completed'";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@room_number", roomNumber);
                        command.Parameters.AddWithValue("@guest_name", guestName);
                        command.Parameters.AddWithValue("@check_in", checkIn.Date);
                        command.Parameters.AddWithValue("@check_out", checkOut.Date);
                        connection.Open();

                        int rows = command.ExecuteNonQuery();
                        return rows > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error completing booking: " + ex.Message);
            }
        }

        private void AddRoomParameters(NpgsqlCommand command, Room room)
        {
            command.Parameters.AddWithValue("@room_number", room.RoomNumber);
            command.Parameters.AddWithValue("@type", room.Type);
            command.Parameters.AddWithValue("@status", room.Status);
            command.Parameters.AddWithValue("@price", room.Price);
        }
    }
}
