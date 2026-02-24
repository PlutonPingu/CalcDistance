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
            "Host=10.0.2.2;Port=5432;Database=BerakningDistans;Username=postgres;Password=Password123;"; // Anslutningssträng för att ansluta till PostgreSQL-databasen


        public async Task<List<CalcDistance.Models.Location>> GetLocationsAsync() // Metod för att hämta en lista av platser från databasen
        {
            var List = new List<CalcDistance.Models.Location>(); // Skapa en tom lista för att lagra platserna

            using var conn = new NpgsqlConnection(_connectionString); // Skapa en anslutning till databasen med hjälp av anslutningssträngen
            await conn.OpenAsync();

            using var cmd = new NpgsqlCommand("SELECT name, lat, lng  FROM location ORDER BY name", conn); // Skapa en SQL-kommandosträng för att hämta namn, latitud och longitud från tabellen "location" och sortera resultaten efter namn
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync()) // Loop för att läsa varje rad i resultatet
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

        public async Task<List<Car>> GetVehiclesAsync() // Metod för att hämta en lista av bilar från databasen
        {
            var list = new List<Car>();
             
            using var conn = new NpgsqlConnection(_connectionString); // Skapa en anslutning till databasen med hjälp av anslutningssträngen
            await conn.OpenAsync();

            using var cmd = new NpgsqlCommand("SELECT brand, consumption, fuel_type  FROM Car ORDER BY brand", conn); // Skapa en SQL-kommandosträng för att hämta märke, förbrukning och bränsletyp från tabellen "Car" och sortera resultaten efter märke
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync()) // Loop för att läsa varje rad i resultatet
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
