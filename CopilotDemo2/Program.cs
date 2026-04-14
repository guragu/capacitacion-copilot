using System;

var service = new OrderService();

Console.WriteLine(service.ProcessOrder(1200, true, true));

public class OrderService
{
    public string ProcessOrder(decimal totalAmount, bool isPremiumCustomer, bool hasCoupon)
    {
        if (totalAmount <= 0)
        {
            return "El monto de la orden no es válido.";
        }

        decimal discount = 0;

        if (isPremiumCustomer)
        {
            discount += totalAmount * 0.10m;
        }

        if (hasCoupon)
        {
            discount += totalAmount * 0.05m;
        }

        decimal finalAmount = totalAmount - discount;

        string message = "Resumen de la orden:\n";
        message += $"Monto original: {totalAmount}\n";
        message += $"Descuento aplicado: {discount}\n";
        message += $"Monto final: {finalAmount}\n";

        if (finalAmount >= 1000)
        {
            message += "La orden incluye envío gratis.";
        }
        else
        {
            message += "La orden no incluye envío gratis.";
        }

        return message;
    }
}