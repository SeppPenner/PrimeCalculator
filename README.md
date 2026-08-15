PrimeCalculator
===============

PrimeCalculator is a Windows Forms application that checks whether a number is a prime number.

PrimeCalc is the class that does the check. It has no dependencies and can be used on its own, see
the basic usage below.

[![Build status](https://ci.appveyor.com/api/projects/status/f171s7bi5k9qwi5x?svg=true)](https://ci.appveyor.com/project/SeppPenner/primecalculator)
[![GitHub issues](https://img.shields.io/github/issues/SeppPenner/PrimeCalculator.svg)](https://github.com/SeppPenner/PrimeCalculator/issues)
[![GitHub forks](https://img.shields.io/github/forks/SeppPenner/PrimeCalculator.svg)](https://github.com/SeppPenner/PrimeCalculator/network)
[![GitHub stars](https://img.shields.io/github/stars/SeppPenner/PrimeCalculator.svg)](https://github.com/SeppPenner/PrimeCalculator/stargazers)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](https://raw.githubusercontent.com/SeppPenner/PrimeCalculator/master/License.txt)
[![Known Vulnerabilities](https://snyk.io/test/github/SeppPenner/PrimeCalculator/badge.svg)](https://snyk.io/test/github/SeppPenner/PrimeCalculator)
[![Blogger](https://img.shields.io/badge/Follow_me_on-blogger-orange)](https://franzhuber23.blogspot.de/)
[![Patreon](https://img.shields.io/badge/Patreon-F96854?logo=patreon&logoColor=white)](https://patreon.com/SeppPennerOpenSourceDevelopment)
[![PayPal](https://img.shields.io/badge/PayPal-00457C?logo=paypal&logoColor=white)](https://paypal.me/th070795)

## Basic usage
```csharp
public void Test()
{
    IPrimeCalc calculator = new PrimeCalc();
    bool isPrime = calculator.Calc(7);
}
```

## Screenshot from the executable
![Screenshot from the executable](https://github.com/SeppPenner/PrimeCalculator/blob/master/Screenshot.PNG "Screenshot from the executable")

Change history
--------------

See the [Changelog](https://github.com/SeppPenner/PrimeCalculator/blob/master/Changelog.md).