using System;

public class OrderService
{
    public string ProcessOrder(decimal totalAmount, bool isPremiumCustomer, bool hasCoupon)
    {
        if (!IsValidAmount(totalAmount))
        {
            return "El monto de la orden no es válido.";
        }

        decimal discount = CalculateDiscount(totalAmount, isPremiumCustomer, hasCoupon);
        decimal finalAmount = totalAmount - discount;

        return BuildOrderSummary(totalAmount, discount, finalAmount);
    }

    private bool IsValidAmount(decimal totalAmount)
    {
        return totalAmount > 0;
    }

    private decimal CalculateDiscount(decimal totalAmount, bool isPremiumCustomer, bool hasCoupon)
    {
        decimal discount = 0;

        if (isPremiumCustomer)
        {
            discount += totalAmount * 0.10m;
        }

        if (hasCoupon)
        {
            discount += totalAmount * 0.05m;
        }

        return discount;
    }

    private string BuildOrderSummary(decimal totalAmount, decimal discount, decimal finalAmount)
    {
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