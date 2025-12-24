
namespace ProjectExceptions
{
    class Reservation
    {
        public int RoomNumber { get; set; }
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }

        public Reservation (int roomNumber, DateTime checkIn, DateTime checkOut) {

            if (checkIn < DateTime.Now || checkOut < DateTime.Now)
            {
                throw new DomainException("Data de checkin e de checkout devem ser maiores que a data atual!");
            }
            if (checkOut <= checkIn)
            {
                throw new DomainException("Data de checkout deve ser posterior a data de checkin");
            }

            RoomNumber = roomNumber;
            CheckIn = checkIn;
            CheckOut = checkOut;
        }

        public int Duration ()
        {
            TimeSpan duration = CheckOut.Subtract(CheckIn);
            return (int)duration.TotalDays;
        }

        public void UpdateDates (DateTime checkIn, DateTime checkOut)
        {
            if (checkIn < DateTime.Now || checkOut < DateTime.Now)
            {
                throw new DomainException("Data de checkin e de checkout devem ser maiores que a data atual!");
            }
            if (checkOut <= checkIn)
            {
                throw new DomainException("Data de checkout deve ser posterior a data de checkin");
            }
            CheckIn = checkIn;
            CheckOut = checkOut;
        }

        public override string ToString()
        {
            return $"Room: {RoomNumber}, Check-In: {CheckIn.ToString("dd/MM/yyyy")}, " +
                $"Check-Out: {CheckOut.ToString("dd/MM/yyyy")}, {Duration()} nights.";
        }
    }


}
