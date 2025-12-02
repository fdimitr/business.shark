using System.Collections.Frozen;
using BusinessSharkService.DataAccess.Models;
using BusinessSharkService.DataAccess.Models.Divisions;
using BusinessSharkService.DataAccess.Models.Divisions.RawMaterialProducers;
using BusinessSharkService.DataAccess.Models.Items;
using BusinessSharkService.Handlers.Context;
using BusinessSharkService.Handlers.Divisions;
using BusinessSharkService.Handlers.Interfaces;
using BusinessSharkShared;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace BusinessSharkTests.Handlers
{
    [TestFixture]
    public class SawmillHandlerTests
    {
        private SawmillHandler _sawmillHandler;
        private Sawmill _sawmill;

        [SetUp]
        public void SetUp()
        {
            var prodDefinitions = new List<ProductDefinition>
            {
                new ProductDefinition
                {
                    ProductDefinitionId = (int)ProductType.Wood,
                    ProductCategoryId = 1,
                    Name = "Wood",
                    BaseProductionCount = 10,
                    BaseProductionPrice = 5,
                    DeliveryPrice = (decimal)0.6,
                    Volume = 1.2,
                    TechImpactQuality = 0.4,
                    ToolImpactQuality = 0.3,
                    WorkerImpactQuality = 0.3,

                    TechImpactQuantity = 0.4,
                    ToolImpactQuantity = 0.3,
                    WorkerImpactQuantity = 0.3
                }
            };

            var worldContext = new WorldContext
            {
                ProductDefinitions = prodDefinitions.ToDictionary(i => i.ProductDefinitionId, i => i)
                    .ToFrozenDictionary()

            };
            var dataContext = new Mock<BusinessSharkService.DataAccess.DataContext>();
            _sawmillHandler = new SawmillHandler(worldContext, dataContext.Object);

            _sawmill = new Sawmill
            {
                Name = "Test Sawmill",
                DivisionId = 1,
                ProductDefinitionId = prodDefinitions.First().ProductDefinitionId,
                ProductDefinition = prodDefinitions.First(),
                ResourceDepositQuality = 0.8,
                RawMaterialReserves = 100,
                TechLevel = 1.5,
                Tools = new Tools { TechLevel = 1.2, WarrantyDays = 1 },
                Employees = new Employees { Qualification = 1.1, TotalQuantity = 2},
                DivisionSize = new DivisionSize{ Size = 10, MaxToolsQuantity = 1, MaxEmployeesQuantity = 2, WarehouseVolume = 100 },
                Warehouses =
                [
                    new Warehouse
                    {
                        Type = (int)WarehouseType.Input,
                        VolumeCapacity = 100
                    },
                    new Warehouse
                    {
                        Type = (int)WarehouseType.Output,
                        VolumeCapacity = 100
                    }
                ]
            };
        }

        [Test]
        public void StartCalculation_ValidSawmill_AddsProductToWarehouseInput()
        {
            // Act
            _sawmillHandler.StartCalculation(_sawmill);

            // Assert
            Assert.That(_sawmill.WarehouseProductInput!.Count, Is.EqualTo(1));
            var product = _sawmill.WarehouseProductInput.First();
            Assert.That(product.Quantity, Is.GreaterThan(0));
            Assert.That(product.Quality, Is.GreaterThan(0));
            Assert.That(product.WarehouseId, Is.EqualTo(_sawmill.InputWarehouse!.WarehouseId));
            Assert.That(product.ProductDefinitionId, Is.EqualTo(_sawmill.ProductDefinitionId));
        }

        [Test]
        public void StartCalculation_NullSawmill_ThrowsArgumentNullException()
        {
            // Act & Assert
            Assert.That(() => _sawmillHandler.StartCalculation(null!), Throws.ArgumentNullException);
        }

        [Test]
        public void StartCalculation_UnknownProductDefinition_DoesNotAddToWarehouseInput()
        {
            // Arrange
            _sawmill.ProductDefinitionId = -1;

            // Act
            _sawmillHandler.StartCalculation(_sawmill);

            // Assert
            Assert.That(_sawmill.WarehouseProductInput, Is.Empty);
        }

        [Test]
        public void CompleteCalculation_ValidSawmill_TransfersProductToWarehouseOutput()
        {
            // Arrange
            _sawmillHandler.StartCalculation(_sawmill);

            // Act
            _sawmillHandler.CompleteCalculation(_sawmill);

            // Assert
            Assert.That(_sawmill.WarehouseProductOutput!.Count, Is.EqualTo(1));
            var product = _sawmill.WarehouseProductOutput.First();
            Assert.That(product.Quantity, Is.GreaterThan(0));
            Assert.That(product.Quality, Is.GreaterThan(0));
            Assert.That(product.WarehouseId, Is.EqualTo(_sawmill.OutputWarehouse!.WarehouseId));
            Assert.That(product.ProductDefinitionId, Is.EqualTo(_sawmill.ProductDefinitionId));
            Assert.That(_sawmill.WarehouseProductInput, Is.Empty);
        }

        [Test]
        public void CompleteCalculation_NoInputProduct_DoesNotModifyWarehouseOutput()
        {
            // Act
            _sawmillHandler.CompleteCalculation(_sawmill);

            // Assert
            Assert.That(_sawmill.WarehouseProductOutput, Is.Empty);
        }

        [Test]
        public void CompleteCalculation_DeductsRawMaterialReserves()
        {
            // Arrange
            _sawmillHandler.StartCalculation(_sawmill);
            var initialReserves = _sawmill.RawMaterialReserves;

            // Act
            _sawmillHandler.CompleteCalculation(_sawmill);

            // Assert
            Assert.That(_sawmill.RawMaterialReserves, Is.LessThan(initialReserves));
        }
    }
}