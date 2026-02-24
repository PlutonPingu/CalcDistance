using CalcDistance.Models;
using CalcDistance.Services;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace CalcDistance.Services
{
    public class DataAccess
    {
        private readonly string _connectionString =
            "Host=10.0.2.2;Port=5432;Database=BerakningDistans;Username=postgres;Password=Password123;";


        public async Task<List<CalcDistance.Models.Location>> GetLocationsAsync()
        {
            var List = new List<CalcDistance.Models.Location>();

            using var conn = new NpgsqlConnection(_connectionString);
            await conn.OpenAsync();

            using var cmd = new NpgsqlCommand("SELECT name, lat, lng  FROM location ORDER BY name", conn);
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                List.Add(new CalcDistance.Models.Location
                {

                    name = reader.GetString(0),
                    lat = reader.GetDouble(1),
                    lng = reader.GetDouble(2)
                });
            }
            return List;

        }

        public async Task<List<Car>> GetVehiclesAsync()
        {
            var list = new List<Car>();

            using var conn = new NpgsqlConnection(_connectionString);
            await conn.OpenAsync();

            using var cmd = new NpgsqlCommand("SELECT brand, consumption, fuel_type  FROM Car ORDER BY brand", conn);
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new Car
                {
                   
                    brand = reader.GetString(0),
                    consumption = reader.GetDouble(1),
                    fuel_type = reader.GetString(2)
                });
            }
            return list;

        }
    }
}
