using CalcDistance.Models;
using CalcDistance.Services;
using Npgsql;
using ModelsLocation = CalcDistance.Models.Location;
using ModelsCar = CalcDistance.Models.Car;
using System.ComponentModel;
namespace CalcDistance
{
    public partial class MainPage : ContentPage
    {

        private readonly DataAccess _db = new DataAccess(); // Skapa en instans av DataAccess-klassen
        private List<ModelsLocation> _locations = new();    //Lista för att lagra platser       
        private List<ModelsCar> _Car = new();               //Lista för att lagra bilar

        private ModelsLocation SelectedFromLocation => FromPicker.SelectedItem as ModelsLocation; 
        private ModelsLocation SelectedToLocation => ToPicker.SelectedItem as ModelsLocation;
        private ModelsCar SelectedCar => PickerCar.SelectedItem as ModelsCar;

        public MainPage()
        {
            InitializeComponent();
            LoadData();

        }
        private async void LoadData() // Asynkron metod för att ladda data från databasen
        {
            try
            {
                _locations = await _db.GetLocationsAsync(); // Hämta platser från databasen och lagra i listan
                _Car = await _db.GetVehiclesAsync();        // Hämta bilar från databasen och lagra i listan

                FromPicker.ItemsSource = _locations;
                ToPicker.ItemsSource = _locations;
                PickerCar.ItemsSource = _Car;


            }
            catch (Exception ex) // Fånga eventuella fel som kan uppstå under dataladdningen
            {
                await DisplayAlertAsync("Error", $"Failed to load data: {ex.Message}", "OK");
            }
        }
       
        

        static double ToRadians(double degrees)
        {
            return degrees * Math.PI / 180;
        }
            
        static double CalculateDistance(double lat1, double lon1, double lat2, double lon2)      
        { 

            double rlat1 = ToRadians(lat1);
            double rlat2 = ToRadians(lat2);
            double rlon1 = ToRadians(lon1);
            double rlon2 = ToRadians(lon2);

            double distance = 6371 * Math.Acos(
                Math.Cos(rlat1) *
                Math.Cos(rlat2) *
                Math.Cos(rlon2 - rlon1) +
                Math.Sin(rlat1) *
                Math.Sin(rlat2)
            );
            return distance;
        }
        static double CalculateFuelCost(double distanceKm, double consumptionPerMil, double fuelPrice)
        {
            double distanceMil = distanceKm / 10; 
            return distanceMil * consumptionPerMil * fuelPrice;
        }

        private void OnCalculateFuelCostClicked(object sender, EventArgs e)
        // 1. Hämta bensinpris
        {
            if (!double.TryParse(FuelPriceEntry.Text, out double fuelPrice))
            {
                CostLabel.Text = "Ogiltigt bensinpris."; 
                return;
            }

            if (SelectedFromLocation == null || SelectedToLocation == null)
            {
                CostLabel.Text = "Vänligen välj både start och slutdestination.";
                return;
            }

            if (SelectedCar == null)
            {
                CostLabel.Text = "Vänligen välj en bil.";
                return;
            }

            //Hämta kordinater från pickers
            double fromLat = SelectedFromLocation.lat;
            double fromLon = SelectedFromLocation.lng;
            double toLat = SelectedToLocation.lat;
            double toLon = SelectedToLocation.lng;

            //beräkna avstånd
            double distanceKm = CalculateDistance(fromLat, fromLon, toLat, toLon);

            //Hämta bilens förbrukning
            double consumption = SelectedCar.consumption; // t.ex. 0.67

            //Beräkna kostnad 
            double totalCost = CalculateFuelCost(distanceKm, consumption, fuelPrice);

            // 6. Visa resultat
            DistanceLabel.Text = $"Avstånd: {distanceKm:F1} km"; 
            CostLabel.Text = $"Total bränslekostnad: {totalCost:F2} kr";

        }
        private void OnCarChanged(object sender, EventArgs e)
        {
            if (PickerCar.SelectedItem is ModelsCar selectedCar)
            {

                //Byt bild när du byter bil
                string brand = selectedCar.brand?.ToLower() ?? "";

                // Bild baserat på bil
                string imageName = brand switch
                {
                    "volvo v60" => "v60.png",
                    "volkswagen passat" => "passat.png",
                    "polestar" => "polestar.png",
                    "renault clio" => "clio.png",
                    "subaru outback" => "outback.png",
                    _ => "garage.svg"

                };

                //uppdatera bilden i UI
                CarImage.Source = imageName;

                //Uppdatera bilprofilen
                CarBrandLabel.Text = selectedCar.brand;
                CarFuelTypeLabel.Text = $"Bränsletyp: {selectedCar.fuel_type}";
                CarConsumptionLabel.Text = $"Förbrukning: {selectedCar.DisplayConsumption}";

                //Ändrar placeholders beroende på Liter eller kWh
                if (selectedCar.brand.Contains("Polestar", StringComparison.OrdinalIgnoreCase))
                {
                    FuelPriceEntry.Placeholder = "Ange pris per kWh";
                }
                else 
                {
                    FuelPriceEntry.Placeholder = "Ange bränslepris (kr/Liter)";
                }

                CarProfile.IsVisible = true;
            }
        }
    }
}