// --------------------------------------------------------------------------------------------------------------------
// <copyright file="PrimeCalc.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to calculate whether the given number is prime or not.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace PrimeCalculator;

/// <inheritdoc cref="IPrimeCalc"/>
/// <summary>
/// A class to calculate whether the given number is prime or not.
/// </summary>
/// <seealso cref="IPrimeCalc"/>
public class PrimeCalc : IPrimeCalc
{
    /// <inheritdoc cref="IPrimeCalc"/>
    /// <summary>
    /// Checks whether the given number is prime or not.
    /// </summary>
    /// <param name="n">The number.</param>
    /// <returns><c>true</c> if the number is prime, <c>false</c> else.</returns>
    /// <seealso cref="IPrimeCalc"/>
    public bool Calc(int n)
    {
        if (n <= 1)
        {
            return false;
        }

        if (n <= 3)
        {
            return true;
        }

        if (n % 2 == 0)
        {
            return false;
        }

        // A composite number always has a divisor that is not greater than its square root, so the search can
        // stop there instead of running up to the number itself. The product is calculated as a long, because
        // divisor * divisor overflows an int shortly below int.MaxValue.
        for (var divisor = 3; (long)divisor * divisor <= n; divisor += 2)
        {
            if (n % divisor == 0)
            {
                return false;
            }
        }

        return true;
    }
}
