using NSubstitute;
using NSubstitute.ReturnsExtensions;
using Sparkle.Application.Contracts.Repositories;
using Sparkle.Application.Exceptions;
using Sparkle.Application.Features.DentalOffices.Queries.GetDentalOfficeDetail;
using Sparkle.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sparkle.Test.Application.Features.DentalOffices
{
    [TestClass]
    public class GetDentalOfficeDetailQueryHandlerTests
    {
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        private IDentalOfficeRepository _repository;
        private GetDentalOfficeDetailQueryHandler _handler;
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

        [TestInitialize]
        public void Setup()
        {
            _repository = Substitute.For<IDentalOfficeRepository>();
            _handler = new GetDentalOfficeDetailQueryHandler( _repository );
        }

        [TestMethod]
        public async Task Handle_DentalOfficeExists_ReturnsIt()
        {
            var dentalOffice = DentalOffice.Create("Sinoville Dental Chambers");

            var id = dentalOffice.Id;

            var query = new GetDentalOfficeDetailQuery { Id = id};

            _repository.GetById( id ).Returns(dentalOffice);

            var result = await _handler.Handle( query );
            Assert.IsNotNull( result );
            Assert.AreEqual(id, result.Id );
            Assert.AreEqual("Sinoville Dental Chambers", result.Name);
        }

        [TestMethod]
        [ExpectedException(typeof(NotFoundException))]
        public async Task Handle_DentalOfficeDoesNotExists_Throws()
        {
            var id = Guid.NewGuid();
            var query = new GetDentalOfficeDetailQuery { Id = id};

            _repository.GetById(id).ReturnsNull();

            await _handler.Handle( query );
        }
    }
}
