using NSubstitute;
using Sparkle.Application.Contracts.Repositories;
using Sparkle.Application.Features.Patients.Queries.GetPatientList;
using Sparkle.Domain.Entities;
using Sparkle.Domain.ValueObjects;

namespace Sparkle.Test.Application.Features.Patients
{
    [TestClass]
    public class GetPatientsListQueryHandlerTests
    {
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        private IPatientRepository repository;
        private GetPatientsListQueryHandler handler;
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

        [TestInitialize]
        public void Setup()
        {
            repository = Substitute.For<IPatientRepository>();
            handler = new GetPatientsListQueryHandler(repository);
        }

        [TestMethod]
        public async Task Handle_ValidQuery_ReturnsPatientsPaginated()
        {
            var page = 1;
            var recordsPerPage = 2;

            var patient1 = Patient.Create("Patient 1", Email.Create("patient1@example.com"));
            var patient2 = Patient.Create("Patient 2", Email.Create("patient2@example.com"));

            IEnumerable<Patient> patients = new List<Patient> { patient1, patient2 };

            repository.GetFiltered(Arg.Any<PatientsFilterDTO>()).Returns(Task.FromResult(patients));

            repository.GetTotalNumberOfRecords().Returns(Task.FromResult(10));

            var query = new GetPatientsListQuery { Page = page, RecordsPerPage = recordsPerPage };

            var result = await handler.Handle(query);


            Assert.AreEqual(10, result.TotalAmountOfRecords);
            Assert.AreEqual(2, result.Elements.Count);

        }

        [TestMethod]
        public async Task Handle_WhenThereAreNoPatients_ReturnsEmptyListAndZero()
        {
            IEnumerable<Patient> patients = new List<Patient>();

            repository.GetFiltered(Arg.Any<PatientsFilterDTO>()).Returns(Task.FromResult(patients));

            repository.GetTotalNumberOfRecords().Returns(Task.FromResult(0));

            var query = new GetPatientsListQuery { Page = 1, RecordsPerPage = 5 };

            var result = await handler.Handle(query);

            Assert.AreEqual(0, result.TotalAmountOfRecords);
            Assert.IsNotNull(result.Elements);
            Assert.AreEqual(0, result.Elements.Count);
        }

    }
}
