using System;
using System.Collections.Generic;
using System.Text;

namespace AlgorithmWorker.StrategyAndBuilder;

public interface IPricingStrategy
{
    decimal CalculatePrice(decimal basePrice, int quantity);
}

public class RegularPricing : IPricingStrategy
{
    public decimal CalculatePrice(decimal basePrice, int quantity)
    {
        return basePrice * quantity;
    }
}

public class BulkPricing : IPricingStrategy
{
    public decimal CalculatePrice(decimal basePrice, int quantity)
    {
        decimal total = basePrice * quantity;

        if (quantity >= 50)
        {
            return total * 0.8m; // 20% discount
        }
        else if (quantity >= 10)
        {
            return total * 0.9m; // 10% discount
        }

        return total;
    }
}

public class SeasonalPricing : IPricingStrategy
{
    private readonly decimal _discountPercent;

    public SeasonalPricing(decimal discountPercent)
    {
        _discountPercent = discountPercent;
    }

    public decimal CalculatePrice(decimal basePrice, int quantity)
    {
        decimal total = basePrice * quantity;
        decimal discount = total * _discountPercent / 100m;
        return total - discount;
    }
}

public class PriceCalculator
{
    private readonly IPricingStrategy _strategy;

    public PriceCalculator(IPricingStrategy strategy)
    {
        _strategy = strategy;
    }

    public decimal Calculate(decimal basePrice, int quantity)
    {
        return _strategy.CalculatePrice(basePrice, quantity);
    }
}


public static class Solution
{
    // Factory method to create strategy based on type
    public static decimal CalculatePrice(string strategyType, decimal basePrice, int quantity, decimal discount)
    {
        IPricingStrategy strategy;

        switch (strategyType?.ToLower())
        {
            case "regular":
                strategy = new RegularPricing();
                break;

            case "bulk":
                strategy = new BulkPricing();
                break;

            case "seasonal":
                strategy = new SeasonalPricing(discount);
                break;

            default:
                throw new ArgumentException($"Unknown strategy: {strategyType}");
        }

        var calculator = new PriceCalculator(strategy);
        return calculator.Calculate(basePrice, quantity);
    }
}