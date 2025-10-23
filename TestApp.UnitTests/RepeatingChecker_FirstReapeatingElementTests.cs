using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;

namespace TestApp.UnitTests;

public class RepeatingChecker_FirstReapeatingElementTests
{
    [Test]
    public void Test_FindFirstRepeatingElement_EmptyArray_ReturnsNegativeOne()
    {
        // Arrange
        int[] input = Array.Empty<int>();

        // Act
        int result = RepeatingChecker.FindFirstRepeatingElement(input);

        // Assert
        Assert.That(result, Is.EqualTo(-1));
    }

    [Test]
    public void Test_FindFirstRepeatingElement_ArrayWithOneInteger_ReturnsNegativeOne()
    {
        // Arrange
        int[] input = { 1 };

        // Act
        int result = RepeatingChecker.FindFirstRepeatingElement(input);

        // Assert
        Assert.That(result, Is.EqualTo(-1));
    }

    [Test]
    public void Test_FindFirstRepeatingElement_ArrayWithManyNonRepeatingValues_ReturnsNegativeOne()
    {
        // Arrange
        int[] input = { 2, 3, 4, 5, 99, 872535876};

        // Act
        int result = RepeatingChecker.FindFirstRepeatingElement(input);

        // Assert
        Assert.That(result, Is.EqualTo(-1));
    }

    [Test]
    public void Test_FindFirstRepeatingElement_ArrayWithTwoReapeatingNegativeOneValue_ReturnsNegativeOne()
    {
        // Arrange
        int[] input = { 5, 4, -1, 99, -1, 7 };

        // Act
        int result = RepeatingChecker.FindFirstRepeatingElement(input);

        // Assert
        Assert.That(result, Is.EqualTo(-1));
    }

    [Test]
    public void Test_FindFirstRepeatingElement_ArrayWithManyIntegerWithSameValues_ReturnsTheIntegerValue()
    {
        // Arrange
        int[] input = { 7, 7, 7, 7, 7 };

        // Act
        int result = RepeatingChecker.FindFirstRepeatingElement(input);

        // Assert
        Assert.That(result, Is.EqualTo(7));
    }

    [Test]
    public void Test_FindFirstRepeatingElement_ArrayWithAtLeastTwoReaptingValues_ReturnsTheRepeatingValue()
    {
        // Arrange
        int[] input = { 7, 5, 8, 5, 4};

        // Act
        int result = RepeatingChecker.FindFirstRepeatingElement(input);

        // Assert
        Assert.That(result, Is.EqualTo(5));
    }
}
