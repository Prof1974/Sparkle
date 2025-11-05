using FluentValidation;
using FluentValidation.Results;
using Sparkle.Application.Exceptions;


namespace Sparkle.Application.Utilities.Mediator
{
    public class SimpleMediator : IMediator
    {
        private readonly IServiceProvider _serviceProvider;

        public SimpleMediator(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request)
        {
            // Get the validator type that corresponds to the request parameter
            await ValidateRequest(request);
            return await SubmitRequestExpectingResponse(request);
        }

        public async Task Send(IRequest request)
        {
            await ValidateRequest(request);
            await SubmitRequestExpectingNoResponse(request);
        }

        private async Task<TResponse> SubmitRequestExpectingResponse<TResponse>(IRequest<TResponse> request)
        {
            // Get the data type of the handler that corresponds to the incoming request
            var handlerType = typeof(IRequestHandler<,>).MakeGenericType(request.GetType(), typeof(TResponse));

            // Get an instance of the handler
            var handler = _serviceProvider.GetService(handlerType) ??
                throw new MediatorException($"Handler was not found for {request.GetType().Name}");

            var method = handlerType.GetMethod("Handle")!;
            return await (Task<TResponse>)method.Invoke(handler, [request])!;
        }

        private async Task SubmitRequestExpectingNoResponse(IRequest request)
        {
            // Get the data type of the handler that corresponds to the incoming request
            var handlerType = typeof(IRequestHandler<>).MakeGenericType(request.GetType());

            // Get an instance of the handler
            var handler = _serviceProvider.GetService(handlerType) ??
                throw new MediatorException($"Handler was not found for {request.GetType().Name}");

            var method = handlerType.GetMethod("Handle")!;
            await (Task)method.Invoke(handler, [request])!;
        }

        private async Task ValidateRequest(object request)
        {
            var validatorType = typeof(IValidator<>).MakeGenericType(request.GetType());

            // Get an instance of the valdator
            var validator = _serviceProvider.GetService(validatorType);

            if (validator is not null)
            {
                var validateMethod = validatorType.GetMethod("ValidateAsync");
                var taskToValidate = (Task)validateMethod!.Invoke(validator, [request, CancellationToken.None])!;
                await taskToValidate;
                var result = taskToValidate.GetType().GetProperty("Result");
                var validationResult = (ValidationResult)result!.GetValue(taskToValidate)!;

                if (!validationResult.IsValid)
                {
                    throw new CustomValidationException(validationResult);
                }
            }
        }
    }
}
