using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Delhivery.Domain.Models;
using Delhivery.Data.Exceptions;
using System.Data.SqlClient;
using System.Data;

namespace Delhivery.Data.Repositories
{
    public class ShipmentRepository
    {
        private readonly string _connectionString;

        public ShipmentRepository(string connectionString)
        {
            _connectionString = connectionString;
        }



        public List<Shipment> GetAll()
        {
            List<Shipment> shipments = new List<Shipment>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand("usp_GetAllShipments", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Shipment shipment;
                            if (reader["DeliveredAt"] == DBNull.Value)
                            {
                                shipment = new Shipment
                                {
                                    ShipmentId = Convert.ToInt32(reader["ShipmentId"]),
                                    AWBNumber = reader["AWBNumber"].ToString(),
                                    SenderName = reader["SenderName"].ToString(),
                                    ReceiverName = reader["ReceiverName"].ToString(),
                                    Origin = reader["Origin"].ToString(),
                                    Destination = reader["Destination"].ToString(),
                                    WeightKg = Convert.ToDouble(reader["WeightKg"]),
                                    Status = reader["Status"].ToString(),
                                    BookedAt = Convert.ToDateTime(reader["BookedAt"]),
                                    DeliveredAt = null
                                };
                            }
                            else
                            {
                                shipment = new Shipment
                                {
                                    ShipmentId = Convert.ToInt32(reader["ShipmentId"]),
                                    AWBNumber = reader["AWBNumber"].ToString(),
                                    SenderName = reader["SenderName"].ToString(),
                                    ReceiverName = reader["ReceiverName"].ToString(),
                                    Origin = reader["Origin"].ToString(),
                                    Destination = reader["Destination"].ToString(),
                                    WeightKg = Convert.ToDouble(reader["WeightKg"]),
                                    Status = reader["Status"].ToString(),
                                    BookedAt = Convert.ToDateTime(reader["BookedAt"]),
                                    DeliveredAt = reader["DeliveredAt"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["DeliveredAt"])
                                };
                            }

                            shipments.Add(shipment);
                        }
                    }
                }
            }

            return shipments;
        }


        public Shipment GetByAWB(string awb)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand("usp_GetShipmentByAWB", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@AWBNumber", awb);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Shipment
                            {
                                ShipmentId = Convert.ToInt32(reader["ShipmentId"]),
                                AWBNumber = reader["AWBNumber"].ToString(),
                                SenderName = reader["SenderName"].ToString(),
                                ReceiverName = reader["ReceiverName"].ToString(),
                                Origin = reader["Origin"].ToString(),
                                Destination = reader["Destination"].ToString(),
                                WeightKg = Convert.ToDouble(reader["WeightKg"]),
                                Status = reader["Status"].ToString(),
                                BookedAt = Convert.ToDateTime(reader["BookedAt"]),
                                DeliveredAt = reader["DeliveredAt"] == DBNull.Value
                                                ? (DateTime?)null
                                                : Convert.ToDateTime(reader["DeliveredAt"])
                            };
                        }
                    }
                }
            }

            throw new ShipmentNotFoundException($"Shipment with AWB '{awb}' was not found.");
        }


        public void Book(Shipment shipment)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = @"INSERT INTO Shipments
                        (AWBNumber, SenderName, ReceiverName, Origin,
                         Destination, WeightKg, Status, BookedAt)
                        VALUES
                        (@AWBNumber, @SenderName, @ReceiverName, @Origin,
                         @Destination, @WeightKg, @Status, @BookedAt)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@AWBNumber", shipment.AWBNumber);
                    command.Parameters.AddWithValue("@SenderName", shipment.SenderName);
                    command.Parameters.AddWithValue("@ReceiverName", shipment.ReceiverName);
                    command.Parameters.AddWithValue("@Origin", shipment.Origin);
                    command.Parameters.AddWithValue("@Destination", shipment.Destination);
                    command.Parameters.AddWithValue("@WeightKg", shipment.WeightKg);
                    command.Parameters.AddWithValue("@Status", shipment.Status);
                    command.Parameters.AddWithValue("@BookedAt", shipment.BookedAt);

                    try
                    {
                        connection.Open();

                        command.ExecuteNonQuery();
                    }
                    catch (SqlException ex)
                    {
                        // SQL Error 2627 = UNIQUE Constraint
                        // SQL Error 2601 = Duplicate Key

                        if (ex.Number == 2627 || ex.Number == 2601)
                        {
                            throw new DuplicateAwbException(
                                $"AWB Number '{shipment.AWBNumber}' already exists.");
                        }

                        throw;
                    }
                }
            }
        }

        public void UpdateStatus(string awb, string status)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand("usp_UpdateShipmentStatus", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@AWBNumber", awb);
                    command.Parameters.AddWithValue("@NewStatus", status);

                    connection.Open();

                    command.ExecuteNonQuery();
                }
            }
        }

        //public void Cancel(int id)
        //{
        //    using (SqlConnection connection = new SqlConnection(_connectionString))
        //    {
        //        string query = "DELETE FROM Shipments WHERE ShipmentId = @ShipmentId";

        //        using (SqlCommand command = new SqlCommand(query, connection))
        //        {
        //            command.Parameters.AddWithValue("@ShipmentId", id);

        //            connection.Open();

        //            command.ExecuteNonQuery();
        //        }
        //    }
        //}


        public bool Cancel(int id)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "DELETE FROM Shipments WHERE ShipmentId = @ShipmentId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ShipmentId", id);

                    connection.Open();

                    int rowsAffected = command.ExecuteNonQuery();

                    return rowsAffected > 0;
                }
            }
        }
    }
}