using CalcDistance.Models;
using CalcDistance.Services;
using Npgsql;
using ModelsLocation = CalcDistance.Models.Location;
using ModelsCar = CalcDistance.Models.Car;
namespace CalcDistance
{
    public partial class MainPage : ContentPage
    {

        private readonly DataAccess _db = new DataAccess();
        private List<ModelsLocation> _locations = new();
        private List<ModelsCar> _Car = new();

        public MainPage()
        {
            InitializeComponent();
            LoadData();

        }
        private async void LoadData()
        {
            try
            {
                _locations = await _db.GetLocationsAsync();
                _Car = await _db.GetVehiclesAsync();

                FromPicker.ItemsSource = _locations;
                ToPicker.ItemsSource = _locations;
                PickerCar.ItemsSource = _Car;


            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Error", $"Failed to load data: {ex.Message}", "OK");



            }
        }
    }
}


                
          

 