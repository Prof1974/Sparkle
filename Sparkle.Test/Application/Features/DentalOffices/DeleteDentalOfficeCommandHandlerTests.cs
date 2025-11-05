using NSubstitute;
using NSubstitute.ExceptionExtensions;
using NSubstitute.ReturnsExtensions;
using Sparkle.Application.Contracts.Persistence;
using Sparkle.Application.Contracts.Repositories;
using Sparkle.Application.Exceptions;
using Sparkle.Application.Features.DentalOffices.Commands.DeleteDentalOffice;
using Sparkle.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sparkle.Test.Application.Features.DentalOffices
{
    [TestClass]
    public class DeleteDentalOfficeCommandHandlerTests
    {
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        private IDentalOfficeRepository _repository;
        private IUnitOfWork _unitOfWork;
        private DeleteDentalOfficeCommandHandler _handler;
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

        [TestInitialize]
        public void Setup()
        {
            _repository = Substitute.For<IDentalOfficeRepository>();
            _unitOfWork = Substitute.For<IUnitOfWork>();
            _handler = new DeleteDentalOfficeCommandHandler(_repository, _unitOfWork);
        }


        [TestMethod]
        public async Task Handle_WhenDentalOfficeExists_DeleteAndCommitAreCalled()
        {
            var dentalOffice = DentalOffice.Create("Sinoville Dental Chambers");
            var command = new DeleteDentalOfficeCommand { Id = dentalOffice.Id };

            _repository.GetById(command.Id).Returns(dentalOffice);

            await _handler.Handle(command);

            await _repository.Received(1).Delete(dentalOffice);
            await _unitOfWork.Received(1).Commit();
        }

        [TestMethod]
        [ExpectedException(typeof(NotFoundException))]
        public async Task Handle_WhenDentalOfficeDoNotExists_Throws()
        {
            var command = new DeleteDentalOfficeCommand { Id = Guid.NewGuid() };
            _repository.GetById(command.Id).ReturnsNull();
            await _handler.Handle(command);
        }

        [TestMethod]
        public async Task Handle_WhenAnExceptionOccursWhileUpdating_RollbackIsCalled()
        {
            var dentalOffice = DentalOffice.Create("Dental Office A");
            var command = new DeleteDentalOfficeCommand { Id = dentalOffice.Id };

            _repository.GetById(command.Id).Returns(dentalOffice);
            _repository.Delete(dentalOffice).Throws(new InvalidOperationException("Exception"));

            await Assert.ThrowsExceptionAsync<InvalidOperationException>(() => _handler.Handle(command));
            await _unitOfWork.Received(1).Rollback();
        }
    }
}
