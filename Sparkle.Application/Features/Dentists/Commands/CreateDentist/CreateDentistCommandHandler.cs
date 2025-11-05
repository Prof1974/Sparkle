using Sparkle.Application.Contracts.Persistence;
using Sparkle.Application.Contracts.Repositories;
using Sparkle.Application.Utilities.Mediator;
using Sparkle.Domain.Entities;
using Sparkle.Domain.ValueObjects;

namespace Sparkle.Application.Features.Dentists.Commands.CreateDentist
{
    public class CreateDentistCommandHandler : IRequestHandler<CreateDentistCommand, Guid>
    {
        private readonly IDentistRepository repository;
        private readonly IUnitOfWork unitOfWork;

        public CreateDentistCommandHandler(IDentistRepository repository, IUnitOfWork unitOfWork)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
        }

        public async Task<Guid> Handle(CreateDentistCommand request)
        {
            var email = Email.Create(request.Email);
            var dentist = Dentist.Create(request.Name, email);

            try
            {
                var result = await repository.Add(dentist);
                await unitOfWork.Commit();
                return result.Id;
            }
            catch (Exception)
            {
                await unitOfWork.Rollback();
                throw;
            }
        }
    }

}
