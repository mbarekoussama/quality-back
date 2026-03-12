using back.Application.NonConformites.Commands;
using FluentValidation;

namespace back.Application.NonConformites.Validators;

public class CreateNcCommandValidator : AbstractValidator<CreateNcCommand>
{
    public CreateNcCommandValidator()
    {
        RuleFor(x => x.OrganisationId).NotEmpty();
        RuleFor(x => x.ProcessusId).NotEmpty();
        RuleFor(x => x.Description).NotEmpty().MaximumLength(2000)
            .MinimumLength(10).WithMessage("La description doit faire au moins 10 caractères.");
        RuleFor(x => x.Nature).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Type).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ResponsableTraitementId).NotEmpty();
        RuleFor(x => x.DetecteParId).NotEmpty();
        RuleFor(x => x.DateEcheance)
            .NotEmpty()
            .GreaterThan(DateTime.UtcNow.Date)
            .WithMessage("La date d'échéance doit être dans le futur.");
    }
}

public class UpdateNcCommandValidator : AbstractValidator<UpdateNcCommand>
{
    public UpdateNcCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Description).NotEmpty().MaximumLength(2000).MinimumLength(10);
        RuleFor(x => x.Nature).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Type).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ResponsableTraitementId).NotEmpty();
        RuleFor(x => x.DateEcheance).NotEmpty();
    }
}

public class AddAnalyseCauseCommandValidator : AbstractValidator<AddAnalyseCauseCommand>
{
    public AddAnalyseCauseCommandValidator()
    {
        RuleFor(x => x.NcId).NotEmpty();
        RuleFor(x => x.Description).NotEmpty().MaximumLength(2000).MinimumLength(10);
        RuleFor(x => x.AnalyseParId).NotEmpty();
    }
}

public class AddActionCorrectiveCommandValidator
    : AbstractValidator<AddActionCorrectiveCommand>
{
    public AddActionCorrectiveCommandValidator()
    {
        RuleFor(x => x.NcId).NotEmpty();
        RuleFor(x => x.Type).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(2000).MinimumLength(5);
        RuleFor(x => x.ResponsableId).NotEmpty();
        RuleFor(x => x.DateEcheance)
            .NotEmpty()
            .GreaterThan(DateTime.UtcNow.Date)
            .WithMessage("La date d'échéance doit être dans le futur.");
    }
}
