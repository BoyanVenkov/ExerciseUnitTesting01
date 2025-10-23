using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;

namespace TestApp.UnitTests;

public class RepeatingChecker_LastReapeatingElementTests
{
    [Test]
    public void Test_FindLastRepeatingElement_EmptyArray_ReturnsNegativeOne()
    {
        // Arrange
        int[] input = Array.Empty<int>();

        // Act
        int result = RepeatingChecker.FindLastRepeatingElement(input);

        // Assert
        Assert.That(result, Is.EqualTo(-1));
    }

    [Test]
    public void Test_FindLastRepeatingElement_ArrayWithOneInteger_ReturnsNegativeOne()
    {
        // Arrange
        int[] input = { 3 };

        // Act
        int result = RepeatingChecker.FindLastRepeatingElement(input);

        // Assert
        Assert.That(result, Is.EqualTo(-1));
    }

    [Test]
    public void Test_FindLastRepeatingElement_ArrayWithManyNonRepeatingValues_ReturnsNegativeOne()
    {
        // Arrange
        int[] input = { 2, 3, 4, 7, 9};

        // Act
        int result = RepeatingChecker.FindLastRepeatingElement(input);

        // Assert
        Assert.That(result, Is.EqualTo(-1));
    }

    [Test]
    public void Test_FindLastRepeatingElement_ArrayWithTwoReapeatingNegativeOneValue_ReturnsNegativeOne()
    {
        // Arrange
        int[] input = { 2, -1, 5, -6, -1, 9};

        // Act
        int result = RepeatingChecker.FindLastRepeatingElement(input);

        // Assert
        Assert.That(result, Is.EqualTo(-1));
    }

    [Test]
    public void Test_FindLastRepeatingElement_ArrayWithManyIntegerWithSameValues_ReturnsTheIntegerValue()
    {
        // Arrange
        int[] input = { 2, 2, 2, 2, 2, 2, 2};

        // Act
        int result = RepeatingChecker.FindLastRepeatingElement(input);

        // Assert
        Assert.That(result, Is.EqualTo(2));
    }

    [Test]
    public void Test_FindLastRepeatingElement_ArrayWithAtLeastTwoReaptingValues_ReturnsTheRepeatingValue()
    {
        // Arrange
        int[] input = { 2, 2, 5, 5, 7, 5, 2, 4, 7, 7 };

        // Act
        int result = RepeatingChecker.FindLastRepeatingElement(input);

        // Assert
        Assert.That(result, Is.EqualTo(7));
    }
}
