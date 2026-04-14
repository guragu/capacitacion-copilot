using System;
using System.Text.RegularExpressions;

var service = new UserService();

Console.WriteLine($"test@email.com => {service.IsValidEmail("test@email.com")}");
Console.WriteLine($"test@@email.com => {service.IsValidEmail("test@@email.com")}");
Console.WriteLine($"test@email => {service.IsValidEmail("test@email")}");

Console.WriteLine($"correo_invalido => {service.IsValidEmail("correo_invalido")}");
Console.WriteLine($"\"\" => {service.IsValidEmail("")}");
Console.WriteLine($"\"   \" => {service.IsValidEmail("   ")}");

public class UserService
{
    // Valida si el correo electronico tiene un formato valido.
    public bool IsValidEmail(string email)
    {
        return false;
    }
}
