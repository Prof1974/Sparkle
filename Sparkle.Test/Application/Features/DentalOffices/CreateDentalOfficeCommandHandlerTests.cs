using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Sparkle.Application.Contracts.Persistence;
using Sparkle.Application.Contracts.Repositories;
using Sparkle.Application.Features.DentalOffices.Commands.CreateDentalOffice;
using Sparkle.Domain.Entities;

namespace Sparkle.Test.Application.Features.DentalOffices
{
    [TestClass]
    public class CreateDentalOfficeCommandHandlerTests
    {
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        private IDentalOfficeRepository _repository;
        private IUnitOfWork _unitOfWork;
        private CreateDentalOfficeCommandHandler _handler;
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

        [TestInitialize]
        public void Setup()
        {
            _repository = Substitute.For<IDentalOfficeRepository>();
            _unitOfWork = Substitute.For<IUnitOfWork>();
            _handler = new CreateDentalOfficeCommandHandler(_repository, _unitOfWork);
        }

        [TestMethod]
        public async Task Handle_ValidCommand_ReturnsDentalOfficeId()
        {
            var command = new CreateDentalOfficeCommand { Name = "Sinoville Dental Chambers" };

            var dentalOffice = DentalOffice.Create("Sinoville Dental Chambers");

            _repository.Add(Arg.Any<DentalOffice>()).Returns(dentalOffice);

            var result = await _handler.Handle(command);

            await _repository.Received(1).Add(Arg.Any<DentalOffice>());
            await _unitOfWork.Received(1).Commit();
            Assert.AreEqual(dentalOffice.Id, result);

        }

        [TestMethod]
        public async Task Handle_WhenTheresAnError_WeRollback()
        {
            var command = new CreateDentalOfficeCommand { Name = "Sinoville Dental Chambers" };

            _repository.Add(Arg.Any<DentalOffice>()).Throws<Exception>();

            await Assert.ThrowsExceptionAsync<Exception>(async () => await _handler.Handle(command));

            await _unitOfWork.Received(1).Rollback();
        }
    }
}
