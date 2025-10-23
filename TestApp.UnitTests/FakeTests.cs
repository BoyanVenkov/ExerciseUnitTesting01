using NUnit.Framework;

using System;

namespace TestApp.UnitTests;

public class FakeTests
{
    [Test]
    public void Test_RemoveStringNumbers_RemovesDigitsFromCharArray()
    {
        //Arrange
        char[] inputArray = { 'a', '2','s', '3'};
        char[] expectedArray = { 'a', 's' };

        //Act
        char[] resultArray = Fake.RemoveStringNumbers(inputArray);

        //Assert
        Assert.That(resultArray, Is.EqualTo(expectedArray));
    }

    [Test]
    public void Test_RemoveStringNumbers_NoDigitsInInput_ReturnsSameArray()
    {
        //Arrange
        char[] input = { 's', 'A', 'B', 'c' };

        //Act
        char[] result = Fake.RemoveStringNumbers(input);

        //Assert
        Assert.That(result, Is.EqualTo(input));
    }

    [Test]
    public void Test_RemoveStringNumbers_EmptyArray_ReturnsEmptyArray()
    {
        // Arrange
        char[] input = Array.Empty<char>();

        // Act
        char[] result = Fake.RemoveStringNumbers(input);
        // Assert
        Assert.That(result, Is.Empty);
    }
}
