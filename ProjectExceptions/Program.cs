using ProjectExceptions;

try
{
    // criação da reserva
    Console.Write("Room number: ");
    int room = int.Parse(Console.ReadLine());
    Console.Write("Check-In (dd/mm/aaaa): ");
    DateTime checkIn = DateTime.Parse(Console.ReadLine());
    Console.Write("Check-Out (dd/mm/aaaa): ");
    DateTime checkOut = DateTime.Parse(Console.ReadLine());
    Reservation reservation = new Reservation(room, checkIn, checkOut);
    Console.WriteLine("Reservation: " + reservation);

    // atualização da reserva
    Console.Write("Atualizar Check-In (dd/mm/aaaa): ");
    checkIn = DateTime.Parse(Console.ReadLine());
    Console.Write("Atualizar Check-Out (dd/mm/aaaa): ");
    checkOut = DateTime.Parse(Console.ReadLine());
    reservation.UpdateDates(checkIn, checkOut);
    Console.WriteLine("Reservation: " + reservation);
}
catch (DomainException ex)
{
    Console.WriteLine($"Erro na reserva: {ex.Message}");
}
catch (FormatException ex) // erro de formatação
{
    Console.WriteLine($"Erro de formatação: {ex.Message}");
}
catch (Exception ex) // erro genérico
{
    Console.WriteLine($"Erro: {ex.Message}");
}

