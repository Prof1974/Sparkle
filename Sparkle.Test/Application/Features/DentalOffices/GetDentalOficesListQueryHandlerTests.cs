using NSubstitute;
using Sparkle.Application.Contracts.Repositories;
using Sparkle.Application.Features.DentalOffices.Queries.GetDentalOfficesList;
using Sparkle.Domain.Entities;

namespace Sparkle.Test.Application.Features.DentalOffices
{
    [TestClass]
    public class GetDentalOficesListQueryHandlerTests
    {
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        private IDentalOfficeRepository _repository;
        private GetDentalOfficesListQueryHandler _handler;
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

        [TestInitialize]
        public void Setup()
        {
            _repository = Substitute.For<IDentalOfficeRepository>();
            _handler = new GetDentalOfficesListQueryHandler(_repository);
        }

        [TestMethod]
        public async Task Handle_WhenThereAreDentalOffices_ReturnsListOfThem()
        {
            var dentalOffices = new List<DentalOffice>
            {
                DentalOffice.Create("Sinoville Dental Chambers"),
                DentalOffice.Create("Gezina Dental Chambers")
            };

            _repository.GetAll().Returns(dentalOffices);

            var expected = dentalOffices.Select(d => new DentalOfficesListDTO
            {
                Id = d.Id,
                Name = d.Name
            }).ToList();

            var result = await _handler.Handle(new GetDentalOfficesListQuery());

            Assert.AreEqual(expected.Count, result.Count);

            for (int i = 0; i < expected.Count(); i++)
            {
                Assert.AreEqual(expected[i].Id, result[i].Id);
                Assert.AreEqual(expected[i].Name, result[i].Name);
            }
        }

        [TestMethod]
        public async Task Handle_WhenThereAreNoDentalOffices_ItReturnsAnEmptyList()
        {
            _repository.GetAll().Returns(new List<DentalOffice>());

            var result = await _handler.Handle(new GetDentalOfficesListQuery());

            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count);
        }

    }
}
