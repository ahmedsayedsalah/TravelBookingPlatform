using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Domain.Common;
using TBP.Domain.Common.Results;

namespace TBP.Application.Common.Behaviours
{
	public class ValidationBehaviour<TRequest, TResonse>(IValidator<TRequest> validator = null)
		: IPipelineBehavior<TRequest, TResonse>
		where TRequest: IRequest<TResonse>
		where TResonse:IResult
	{
		private readonly IValidator<TRequest> validator = validator;

		public async Task<TResonse> Handle(TRequest request, RequestHandlerDelegate<TResonse> next, CancellationToken ct)
		{
			if(validator is null)
				return await next(ct);

			var result= await validator.ValidateAsync(request,ct);
			
			if(result.IsValid)
				return await next(ct);

			// convert List<ValidationFailure> into List<Error>
			var errors = result.Errors
				.ConvertAll(error=> Error.
				Validation(code: error.ErrorCode
				,description: error.ErrorMessage));

			return (dynamic)errors;
		}
	}
}
