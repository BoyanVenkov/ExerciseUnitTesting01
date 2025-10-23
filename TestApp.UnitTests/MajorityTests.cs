using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;

namespace TestApp.UnitTests;

public class MajorityTests
{
    [Test]
    public void Test_IsEvenOrOddMajority_EmpryArray_ReturnsZero()
    {
        // Arrange
        int[] input = Array.Empty<int>();

        // Act
        int result = Majority.IsEvenOrOddMajority(input);

        // Assert
        Assert.That(result, Is.EqualTo(0));

    }

    [Test]
    public void Test_IsEvenOrOddMajority_ArrayOnlyWithZeros_ReturnsZero()
    {
        // Arrange
        int[] input = { 0, 0, 0, 0};

        // Act
        int result = Majority.IsEvenOrOddMajority(input);

        // Assert
        Assert.That(result, Is.EqualTo(0));

    }

    [Test]
    public void Test_IsEvenOrOddMajority_EqualOddAndEvenNumbers_ReturnsZero()
    {
        // Arrange
        int[] input = { 2, 3, 4, 5, 6, 7};

        // Act
        int result = Majority.IsEvenOrOddMajority(input);

        // Assert
        Assert.That(result, Is.EqualTo(0));

    }

    [Test]
    public void Test_IsEvenOrOddMajority_EvenMajority_ReturnsPositiveNumber()
    {
        // Arrange
        int[] input = { 2, 3, 4, 8, 6, 7 };

        // Act
        int result = Majority.IsEvenOrOddMajority(input);

        // Assert
        Assert.That(result, Is.Positive);

    }

    [Test]
    public void Test_IsEvenOrOddMajority_OddMajority_ReturnsNegativeNumber()
    {
        // Arrange
        int[] input = { 2, 3, 4, 8, 6, 7, 9, 3, 1 };

        // Act
        int result = Majority.IsEvenOrOddMajority(input);

        // Assert
        Assert.That(result, Is.Negative);

    }
}
