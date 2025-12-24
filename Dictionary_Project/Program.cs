Dictionary<string, string> cookies = new Dictionary<string, string>();

cookies.Add("user", "maria"); // incluir com Add
cookies["email"] = "maria@email.com"; // outra forma de incluir
cookies["phone"] = "27965847532";
cookies["phone"] = "27954862314"; // sobrescreve o valor anterior da chave "phone"
cookies["phone2"] = "2794587541";
cookies["adress"] = "Sunshine Avenue, 1500, CA";

Console.WriteLine(cookies["user"]);
Console.WriteLine(cookies["email"]);
Console.WriteLine(cookies["phone"]);
Console.WriteLine(cookies["phone2"]);
Console.WriteLine(cookies["adress"]);
Console.WriteLine("########################\n");

//cookies.Remove("phone2");

if (cookies.ContainsKey("phone2"))
{
    Console.WriteLine(cookies["phone2"]); // removida acima
}
else
{
    Console.WriteLine("Chave inesistente");
}
Console.WriteLine("########################\n");

Console.WriteLine("Size: " + cookies.Count);
Console.WriteLine("########################\n");

Console.WriteLine("Imprimir com foreach: ");
//foreach (var item in cookies) // também funciona com var
foreach (KeyValuePair<string, string> item in cookies)
{
    Console.WriteLine(item.Key + ": " + item.Value);
}




