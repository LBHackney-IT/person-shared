using FluentValidation;
using Hackney.Core.Validation;
using Hackney.Shared.Person.Domain;

namespace Hackney.Shared.Person.Boundary.Request.Validation
{
    public class AdditionalNeedValidator : AbstractValidator<AdditionalNeed>
    {
        public AdditionalNeedValidator()
        {
            RuleFor(x => x.Category).NotNull().SetValidator(new AdditionalNeedItemValidator(codeRequired: true));
            RuleFor(x => x.Attribute).NotNull().SetValidator(new AdditionalNeedItemValidator(codeRequired: true));
            RuleFor(x => x.AttributeValue).NotNull().SetValidator(new AdditionalNeedItemValidator(codeRequired: false));
        }
    }

    public class AdditionalNeedItemValidator : AbstractValidator<AdditionalNeedItem>
    {
        public AdditionalNeedItemValidator(bool codeRequired = true)
        {
            if (codeRequired)
            {
                RuleFor(x => x.Code)
                    .NotNull()
                    .NotEmpty();
            }

            RuleFor(x => x.Code)
                .NotXssString()
                .WithErrorCode(ErrorCodes.XssCheckFailure)
                .When(y => !string.IsNullOrWhiteSpace(y.Code));

            RuleFor(x => x.Value)
                .NotNull()
                .NotEmpty();
            RuleFor(x => x.Value)
                .NotXssString()
                .WithErrorCode(ErrorCodes.XssCheckFailure)
                .When(y => !string.IsNullOrWhiteSpace(y.Value));
        }
    }
}
