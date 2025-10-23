using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;

namespace TestApp.UnitTests;

public class TopIntegersTests
{
    [Test]
    public void Test_FindTopIntegers_EmptyArrayParameter_ReturnEmptyString()

    {
        // Arrange
        int[] input = Array.Empty<int>();

        // Act
        TopIntegers topInt = new TopIntegers();
        string result = topInt.FindTopIntegers(input);

        // Assert
        Assert.That(result, Is.EqualTo(input));

    }

    [Test]
    public void Test_FindTopIntegers_AllElementsAreTopIntegers_ReturnStringWithAllElements()
    {
        // Arrange
        TopIntegers topInt = new TopIntegers();
        int[] input = { 20, 19, 17, 15, 12 };
        string expected = "20 19 17 15 12";

        // Act
        string result = topInt.FindTopIntegers(input);

        // Assert
        Assert.That(result, Is.EqualTo(expected));

    }

    [Test]
    public void Test_FindTopIntegers_OnlyOneElementArray_ReturnStringWithOneInteger()
    {
        // Arrange
        TopIntegers topInt = new TopIntegers();
        int[] input = { 20 };
        string expected = "20";

        // Act
        string result = topInt.FindTopIntegers(input);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void Test_FindTopIntegers_OnlySomeElementsAreTopIntegers_ReturnStringWithOnlyTopIntegers()
    {
        // Arrange
        TopIntegers topInt = new TopIntegers();
        int[] input = { 2, 15, 99, 43, 1, 12 };
        string expected = "99 43 12";

        // Act
        string result = topInt.FindTopIntegers(input);

        // Assert
        Assert.That(result, Is.EqualTo(expected));

    }
}

