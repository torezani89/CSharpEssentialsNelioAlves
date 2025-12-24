

namespace Interfaces.RentalCar.Entities
{
    class CarRental
    {
        public DateTime Start { get; set; }
        public DateTime Finish { get; set; }
        public Vehicle Vehicle { get; set; }
        public Invoice Invoice { get; set; }

        public CarRental(DateTime start, DateTime finish, Vehicle vehicle)
        {
            Start = start;
            Finish = finish;
            Vehicle = vehicle;
            Invoice = null; // não é necessário declarar como null
        }

        public override string ToString()
        {
            return $"Vehicle: {Vehicle.Model} - Start: {Start} - Finish: {Finish}";
        }
    }
}
