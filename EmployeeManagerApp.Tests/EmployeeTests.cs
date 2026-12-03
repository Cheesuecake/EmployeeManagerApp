using NUnit.Framework;
using EmployeeManagerApp.Models;
using System;


namespace EmployeeManagerApp.Tests
{
    [TestFixture]
    public class EmployeeTests
    {
        [Test]
        public void CalculateAnnualBonus_ValidSalary_ReturnsTenPercent() 
        
        {
            // Arrange
            var employee = new Employee { Salary = 60000m };
            decimal expectedBonus = 6000m;

            decimal actualBonus = employee.CalculateAnnualBonus();
            Assert.That(actualBonus, Is.EqualTo(expectedBonus));
        }

        [Test]
        public void CalculateAnnualBonus_NegativeSalary_ThrowsArgumentException()
        {
            // Arrange
            var employee = new Employee { Salary = -50000m };
            // Act & Assert
            Assert.Throws<ArgumentException>(() => employee.CalculateAnnualBonus());

        }
    }
}
