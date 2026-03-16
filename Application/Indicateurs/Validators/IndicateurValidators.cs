using back.Application.Indicateurs.Commands;
using FluentValidation;

namespace back.Application.Indicateurs.Validators;

public class CreateIndicateurCommandValidator : AbstractValidator<CreateIndicateurCommand>
{
    public CreateIndicateurCommandValidator()
    {
        RuleFor(x => x.OrganisationId).NotEmpty();
        RuleFor(x => x.ProcessusId).NotEmpty();
        RuleFor(x => x.Code).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Nom).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ResponsableId).NotEmpty();
        RuleFor(x => x.ValeurCible).GreaterThanOrEqualTo(0);
        RuleFor(x => x.SeuilAlerte).GreaterThanOrEqualTo(0);
        RuleFor(x => x.SeuilAlerte).LessThanOrEqualTo(x => x.ValeurCible);
        RuleFor(x => x.FrequenceMesure).IsInEnum();
    }
}

public class UpdateIndicateurCommandValidator : AbstractValidator<UpdateIndicateurCommand>
{
    public UpdateIndicateurCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.ProcessusId).NotEmpty();
        RuleFor(x => x.Code).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Nom).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ResponsableId).NotEmpty();
        RuleFor(x => x.ValeurCible).GreaterThanOrEqualTo(0);
        RuleFor(x => x.SeuilAlerte).GreaterThanOrEqualTo(0);
        RuleFor(x => x.SeuilAlerte).LessThanOrEqualTo(x => x.ValeurCible);
        RuleFor(x => x.FrequenceMesure).IsInEnum();
        RuleFor(x => x.Statut).IsInEnum();
    }
}

public class AddIndicateurValeurCommandValidator : AbstractValidator<AddIndicateurValeurCommand>
{
    public AddIndicateurValeurCommandValidator()
    {
        RuleFor(x => x.IndicateurId).NotEmpty();
        RuleFor(x => x.Periode).NotEmpty().MaximumLength(20);
        RuleFor(x => x.SaisiParId).NotEmpty();
        RuleFor(x => x.Valeur).GreaterThanOrEqualTo(0);
    }
}
