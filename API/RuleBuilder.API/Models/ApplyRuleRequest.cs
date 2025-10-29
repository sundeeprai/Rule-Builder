using FluentValidation;

namespace RuleBuilder.API.Models;

public class ApplyRuleRequest
{
    public int RuleId { get; set; }
    
    public class Validator : AbstractValidator<ApplyRuleRequest>
    {
        public Validator()
        {
            RuleFor(x => x.RuleId)
                .NotNull()
                .GreaterThan(0)
                .WithMessage("RuleId must be greater than zero");
        }
    }
}