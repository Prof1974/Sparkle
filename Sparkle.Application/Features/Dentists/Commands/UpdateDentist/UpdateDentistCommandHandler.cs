using Sparkle.Application.Contracts.Persistence;
using Sparkle.Application.Contracts.Repositories;
using Sparkle.Application.Exceptions;
using Sparkle.Application.Utilities.Mediator;
using Sparkle.Domain.ValueObjects;

namespace Sparkle.Application.Features.Dentists.Commands.UpdateDentist
{
    public class UpdateDentistCommandHandler : IRequestHandler<UpdateDentistCommand>
    {
        private readonly IDentistRepository repository;
        private readonly IUnitOfWork unitOfWork;

        public UpdateDentistCommandHandler(IDentistRepository repository, IUnitOfWork unitOfWork)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
        }

        public async Task Handle(UpdateDentistCommand request)
        {
            var Dentist = await repository.GetById(request.Id);

            if (Dentist is null)
            {
                throw new NotFoundException();
            }

            Dentist.UpdateName(request.Name);
            var email = Email.Create(request.Email);
            Dentist.UpdateEmail(email);

            try
            {
                await repository.Update(Dentist);
                await unitOfWork.Commit();
            }
            catch (Exception)
            {
                await unitOfWork.Rollback();
                throw;
            }
        }
    }
}
