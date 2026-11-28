using DonationHub.Domain.Common.Results;
using DonationHub.Domain.ValueObjects;
using FluentAssertions;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.UnitTests.Domain
{
    public class MoneyTests
    {
        [Theory]
        [InlineData(100,"USD")]
        [InlineData(0,"USD")]
        public void Create_NonNegativeAmount_ReturnsMoney(decimal amount,string currency) 
        {
            //Arrange:
            //Act:
            var result = Money.Create(amount, currency);
            //Assert:
            result.IsSuccess.Should().BeTrue();
            result.Value.Amount.Should().Be(amount);
            result.Value.Currency.Should().Be(currency);

        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("US")]
        [InlineData("USDD")]
        [InlineData("U1D")]
        [InlineData("U$D")]
        public void Create_InvalidCurrency_ReturnsFailure(string currency) 
        {
            // Arrange
            const decimal amount = 100;

            // Act
            var result = Money.Create(amount, currency);

            // Assert
            result.IsError.Should().BeTrue();
            result.TopError.Should().Be(MoneyErrors.InvalidCurrency);

        }

        [Fact]
        public void Create_NegativeAmount_ReturnsFailure() 
        {
            //Arrange:
            const decimal amount = -100m;
            const string currency = "USD";
            //Act:
            var result = Money.Create(amount, currency);

            //Assert:
            result.IsError.Should().BeTrue();

            result.TopError.Should().Be(MoneyErrors.AmountCannotBeNegative);
        }

        [Theory]
        [InlineData("usd", "USD")]
        [InlineData(" usd   ", "USD")]
        public void Create_LowercaseCurrencyWithWhitespace_NormalizesCurrency(string currency,string expected) 
        {
            // Arrange
            const decimal amount = 100;

            // Act
            var result = Money.Create(amount, currency);
            //
            result.IsSuccess.Should().BeTrue();
            result.Value.Currency.Should().Be(expected);
        }

        [Fact]
        public void Add_SameCurrency_ReturnsSum() 
        {
            //Arrange:
            var first = Money.Create(100, "USD").Value;
            var second = Money.Create(50, "USD").Value;
            //Act::
            var result = first.Add(second); //150
            //Assert:
            result.IsSuccess.Should().BeTrue();
            result.Value.Amount.Should().Be(150m);
            result.Value.Currency.Should().Be("USD");
        }

        [Fact]
        public void Add_DifferentCurrencies_ReturnsFailure() 
        {
            //Arrange:
            var first = Money.Create(100, "USD").Value;
            var second = Money.Create(50, "JOD").Value;
            //Act::
            var result = first.Add(second);
            //Assert:
            result.IsError.Should().BeTrue();
            result.TopError.Should().Be(MoneyErrors.CurrencyMismatch);
        }

        [Fact]
        public void Add_NullOther_ReturnsFailure() 
        {
            //Arrange:
            var first = Money.Create(100, "USD").Value;
            
            //Act::
            var result = first.Add(null);
            //Assert:
            result.IsError.Should().BeTrue();
            result.TopError.Should().Be(MoneyErrors.NullOther);

        }

        [Theory]
        [InlineData(100, 50, true)]
        [InlineData(100, 100, true)]
        [InlineData(50, 100, false)]
        public void IsGreaterThanOrEqualTo_SameCurrency_ReturnsComparisonResult(decimal firstAmount, decimal secondAmount, bool expected)
        {
            // Arrange:
            var first = Money.Create(firstAmount, "USD").Value;
            var second = Money.Create(secondAmount, "USD").Value;

            // Act
            var result = first.IsGreaterThanOrEqualTo(second);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Value.Should().Be(expected);
        }

        [Fact]
        public void IsGreaterThanOrEqualTo_DifferentCurrencies_ReturnsFailure()
        {
            // Arrange
            var first = Money.Create(100, "USD").Value;
            var second = Money.Create(50, "JOD").Value;

            // Act
            var result = first.IsGreaterThanOrEqualTo(second);

            // Assert
            result.IsError.Should().BeTrue();
            result.TopError.Should().Be(MoneyErrors.CurrencyMismatch);
        }

        [Fact]
        public void IsGreaterThanOrEqualTo_NullOther_ReturnsFailure()
        {
            // Arrange
            var first = Money.Create(100, "USD").Value;

            // Act
            var result = first.IsGreaterThanOrEqualTo(null);

            // Assert
            result.IsError.Should().BeTrue();
            result.TopError.Should().Be(MoneyErrors.OtherRequired);
        }

        [Fact]
        public void Equals_SameAmountAndCurrency_ReturnsTrue()
        {
            // Arrange
            var first = Money.Create(100, "USD").Value;
            var second = Money.Create(100, "USD").Value;

            // Act
            var result = first.Equals(second);

            // Assert
            result.Should().BeTrue();
        }

        [Theory]
        [InlineData(100, "USD", 200, "USD")]
        [InlineData(100, "USD", 100, "JOD")]
        public void Equals_DifferentAmountOrCurrency_ReturnsFalse(
            decimal firstAmount,
            string firstCurrency,
            decimal secondAmount,
            string secondCurrency)
        {
            // Arrange
            var first = Money.Create(firstAmount, firstCurrency).Value;
            var second = Money.Create(secondAmount, secondCurrency).Value;

            // Act
            var result = first.Equals(second);

            // Assert
            result.Should().BeFalse();
        }
    }
}



//    Equals_MoneyValues_ReturnsEqualityResult


