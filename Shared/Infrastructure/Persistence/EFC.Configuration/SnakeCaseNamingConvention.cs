using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;

namespace Stripe.Payments.Platform.U201621873.Shared.Infrastructure.Persistence.EFC.Configuration;

/// <summary>
/// Physical naming strategy to convert entity and property names to snake_case.
/// </summary>
/// <remarks>Author: Student U201621873</remarks>
public static class SnakeCaseNamingConvention
{
    public static string ToSnakeCase(this string input)
    {
        if (string.IsNullOrEmpty(input)) return input;
        var startUnderscores = Regex.Match(input, @"^_+");
        return startUnderscores + Regex.Replace(input, @"([a-z0-9])([A-Z])", "$1_$2").ToLower();
    }
}