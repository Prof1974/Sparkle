using Sparkle.Application.Contracts.Persistence;
using Sparkle.Application.Contracts.Repositories;
using Sparkle.Application.Exceptions;
using Sparkle.Application.Utilities.Mediator;

namespace Sparkle.Application.Features.Dentists.Commands.DeleteDentist
{
    public class DeleteDentistCommandHandler : IRequestHandler<DeleteDentistCommand>
    {
        private readonly IDentistRepository repository;
        private readonly IUnitOfWork unitOfWork;

        public DeleteDentistCommandHandler(IDentistRepository repository, IUnitOfWork unitOfWork)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
        }

        public async Task Handle(DeleteDentistCommand request)
        {
            var Dentist = await repository.GetById(request.Id);

            if (Dentist is null)
            {
                throw new NotFoundException();
            }

            try
            {
                await repository.Delete(Dentist);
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
