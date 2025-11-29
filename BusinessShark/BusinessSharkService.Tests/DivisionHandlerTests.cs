using System;
using NUnit.Framework;
using BusinessSharkService.DataAccess.Models;
using BusinessSharkService.DataAccess.Models.Divisions;
using BusinessSharkService.Handlers.Divisions;
using BusinessSharkService.DataAccess;
using BusinessSharkService.Extensions;

namespace BusinessSharkService.Tests
{
    // Minimal concrete Division for testing
    internal class TestDivision : Division
    {
        // Required non-null properties for base
        public TestDivision()
        {
            Name = "Test Division";
        }
    }

    // Concrete handler to access the protected logic in abstract DivisionHandler<T>
    internal class TestDivisionHandler : DivisionHandler<TestDivision>
    {
        public TestDivisionHandler() : base(worldContext: null!, dbContext: null!) { }

        public override void StartCalculation(TestDivision division) { /* not needed for tests */ }
        public override void CompleteCalculation(TestDivision division) { /* not needed for tests */ }
        public override void CalculateCosts(TestDivision division, int quantityProduced, double qualityProduced) { /* not needed for tests */ }

        // Expose the method under test for convenience in tests
        public void InvokeCalculationOfToolWear(TestDivision division) => CalculationOfToolWear(division);
    }

    [TestFixture]
    public class DivisionHandlerTests
    {
        private TestDivisionHandler _handler = null!;

        [SetUp]
        public void SetUp()
        {
            _handler = new TestDivisionHandler();
        }

        [Test]
        public void CalculationOfToolWear_DoesNothing_WhenToolsIsNull()
        {
            var division = new TestDivision
            {
                Tools = null
            };

            Assert.DoesNotThrow(() => _handler.InvokeCalculationOfToolWear(division));
            Assert.IsNull(division.Tools);
        }

        [Test]
        public void CalculationOfToolWear_SetsTechLevelToOne_WhenBelowOne()
        {
            var tools = new Tools
            {
                TechLevel = 0.5,
                WarrantyDays = 0,
                WearCoefficient = 0
            };
            var division = new TestDivision { Tools = tools };

            _handler.InvokeCalculationOfToolWear(division);

            Assert.That(division.Tools!.TechLevel, Is.EqualTo(1).Within(1e-9));
        }

        [Test]
        public void CalculationOfToolWear_DecrementsWarrantyDays_AndSkipsWear_WhenWarrantyActive()
        {
            var initialWarranty = 5;
            var tools = new Tools
            {
                TechLevel = 3,            // should not matter while warranty active
                WarrantyDays = initialWarranty,
                WearCoefficient = 0.2
            };
            var division = new TestDivision { Tools = tools };

            _handler.InvokeCalculationOfToolWear(division);

            Assert.That(division.Tools!.WarrantyDays, Is.EqualTo(initialWarranty - 1));
            // Wear should not change while warranty is active
            Assert.That(division.Tools.WearCoefficient, Is.EqualTo(0.2).Within(1e-9));
        }

        [Test]
        public void CalculationOfToolWear_AppliesWear_WhenNoWarranty()
        {
            var tools = new Tools
            {
                TechLevel = 5,
                WarrantyDays = 0,
                WearCoefficient = 0 // start clean
            };
            var division = new TestDivision { Tools = tools };

            _handler.InvokeCalculationOfToolWear(division);

            // Expected wear increment: 0.1 * Exp(-k * (TechLevel - 1)), k = ln(10)/99
            double k = Math.Log(10) / 99.0;
            double expectedWearIncrement = 0.1 * Math.Exp(-k * (tools.TechLevel - 1));

            Assert.That(division.Tools!.WearCoefficient, Is.EqualTo(expectedWearIncrement).Within(1e-12));
            Assert.That(division.Tools.WarrantyDays, Is.EqualTo(0));
        }

        [Test]
        public void CalculationOfToolWear_ClampsWearCoefficient_AtOne()
        {
            var tools = new Tools
            {
                TechLevel = 1,     // maximal wear increment = 0.1 * Exp(0) = 0.1 per call
                WarrantyDays = 0,
                WearCoefficient = 0.95
            };
            var division = new TestDivision { Tools = tools };

            _handler.InvokeCalculationOfToolWear(division);

            Assert.That(division.Tools!.WearCoefficient, Is.EqualTo(1.0).Within(1e-12));
        }
    }
}