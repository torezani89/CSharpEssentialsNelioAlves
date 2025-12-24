using Enums.Entities;

Order order = new Order
{
    Id = 1,
    Moment = DateTime.Now,
    Status = EnumOrderStatus.PendingPayment
};

Console.WriteLine(order);

string txt = EnumOrderStatus.PendingPayment.ToString();

EnumOrderStatus os = Enum.Parse<EnumOrderStatus>("Delivered");

Console.WriteLine($"{txt}");

Console.WriteLine(os);
