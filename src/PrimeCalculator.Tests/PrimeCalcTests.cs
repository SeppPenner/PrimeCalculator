// --------------------------------------------------------------------------------------------------------------------
// <copyright file="PrimeCalcTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to test the <see cref="PrimeCalc" /> class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace PrimeCalculator.Tests;

/// <summary>
/// A class to test the <see cref="PrimeCalc"/> class.
/// </summary>
[TestClass]
public class PrimeCalcTests
{
    /// <summary>
    /// The upper bound of the numbers that are compared against the sieve.
    /// </summary>
    private const int SieveLimit = 100000;

    /// <summary>
    /// The calculator under test.
    /// </summary>
    private readonly IPrimeCalc calculator = new PrimeCalc();

    /// <summary>
    /// Checks whether every number below two is rejected. Zero and one are not prime by definition, and a
    /// negative number cannot be prime either.
    /// </summary>
    /// <param name="number">The number that is checked.</param>
    [TestMethod]
    [DataRow(int.MinValue)]
    [DataRow(-7)]
    [DataRow(-1)]
    [DataRow(0)]
    [DataRow(1)]
    public void CalcReturnsFalseForEveryNumberBelowTwo(int number)
    {
        Assert.IsFalse(this.calculator.Calc(number));
    }

    /// <summary>
    /// Checks whether the small prime numbers are recognized. Two and three are the interesting ones, they are
    /// the only primes that are smaller than the first composite number the loop can reach.
    /// </summary>
    /// <param name="number">The number that is checked.</param>
    [TestMethod]
    [DataRow(2)]
    [DataRow(3)]
    [DataRow(5)]
    [DataRow(7)]
    [DataRow(11)]
    [DataRow(13)]
    [DataRow(97)]
    public void CalcReturnsTrueForAPrimeNumber(int number)
    {
        Assert.IsTrue(this.calculator.Calc(number));
    }

    /// <summary>
    /// Checks whether composite numbers are rejected. Four is the smallest one, the squares of primes are the
    /// numbers whose only divisor to be found sits exactly at the square root.
    /// </summary>
    /// <param name="number">The number that is checked.</param>
    [TestMethod]
    [DataRow(4)]
    [DataRow(6)]
    [DataRow(9)]
    [DataRow(15)]
    [DataRow(25)]
    [DataRow(49)]
    [DataRow(121)]
    [DataRow(100)]
    public void CalcReturnsFalseForACompositeNumber(int number)
    {
        Assert.IsFalse(this.calculator.Calc(number));
    }

    /// <summary>
    /// Checks whether the largest prime that fits into an <see cref="int"/> is recognized. This is the number
    /// that decides whether the search runs up to the square root or up to the number itself, the second one
    /// blocks the user interface thread for seconds.
    /// </summary>
    [TestMethod]
    [Timeout(5000)]
    public void CalcReturnsTrueForTheLargestPrimeOfAnInt()
    {
        Assert.IsTrue(this.calculator.Calc(int.MaxValue));
    }

    /// <summary>
    /// Checks whether a large composite number is rejected.
    /// </summary>
    [TestMethod]
    [Timeout(5000)]
    public void CalcReturnsFalseForALargeCompositeNumber()
    {
        Assert.IsFalse(this.calculator.Calc(int.MaxValue - 1));
    }

    /// <summary>
    /// Checks whether the result matches a sieve of Eratosthenes for every number up to <see cref="SieveLimit"/>.
    /// The sieve is built here on purpose, so that the expected values do not come from the class under test.
    /// </summary>
    [TestMethod]
    public void CalcAgreesWithASieveOfEratosthenes()
    {
        var isComposite = BuildSieve();

        for (var number = 0; number <= SieveLimit; number++)
        {
            var expected = number >= 2 && !isComposite[number];
            Assert.AreEqual(expected, this.calculator.Calc(number), $"The result for {number} is wrong.");
        }
    }

    /// <summary>
    /// Builds a sieve of Eratosthenes up to <see cref="SieveLimit"/>.
    /// </summary>
    /// <returns>An array in which every index of a composite number is set to <c>true</c>.</returns>
    private static bool[] BuildSieve()
    {
        var isComposite = new bool[SieveLimit + 1];

        for (var divisor = 2; divisor * divisor <= SieveLimit; divisor++)
        {
            if (isComposite[divisor])
            {
                continue;
            }

            for (var multiple = divisor * divisor; multiple <= SieveLimit; multiple += divisor)
            {
                isComposite[multiple] = true;
            }
        }

        return isComposite;
    }
}
