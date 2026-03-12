using back.Application.Procedures.Commands;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using back.Application.Common.Interfaces;

namespace back.Application.Procedures.Validators;

public class CreateProcedureCommandValidator : AbstractValidator<CreateProcedureCommand>
{
    public CreateProcedureCommandValidator(IApplicationDbContext db)
    {
        RuleFor(x => x.OrganisationId)
            .MustAsync(async (id, ct) =>
                await db.Organisations.AnyAsync(o => o.Id == id && o.Statut == Domain.Enums.StatutOrganisation.ACTIF, ct))
            .WithMessage("Organisation introuvable ou inactive.");

        RuleFor(x => x.ProcessusId)
            .MustAsync(async (cmd, id, ct) =>
                await db.Processus.AnyAsync(p => p.Id == id && p.OrganisationId == cmd.OrganisationId, ct))
            .WithMessage("Processus introuvable dans cette organisation.");

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Le code est obligatoire.")
            .MaximumLength(20)
            .MustAsync(async (cmd, code, ct) =>
                !await db.Procedures.AnyAsync(p =>
                    p.OrganisationId == cmd.OrganisationId &&
                    p.Code == code.ToUpper(), ct))
            .WithMessage("Ce code est déjà utilisé dans cette organisation.");

        RuleFor(x => x.Titre)
            .NotEmpty().WithMessage("Le titre est obligatoire.")
            .MaximumLength(200);

        RuleFor(x => x.Objectif)
            .NotEmpty().WithMessage("L'objectif est obligatoire.");

        RuleFor(x => x.ResponsableId)
            .MustAsync(async (cmd, id, ct) =>
                await db.Utilisateurs.AnyAsync(u => u.Id == id && u.OrganisationId == cmd.OrganisationId && u.Actif, ct))
            .WithMessage("Responsable introuvable ou inactif.");
    }
}

public class UpdateProcedureCommandValidator : AbstractValidator<UpdateProcedureCommand>
{
    public UpdateProcedureCommandValidator(IApplicationDbContext db)
    {
        RuleFor(x => x.Code)
            .NotEmpty()
            .MaximumLength(20)
            .MustAsync(async (cmd, code, ct) =>
                !await db.Procedures.AnyAsync(p =>
                    p.Id != cmd.Id &&
                    p.Code == code.ToUpper(), ct))
            .WithMessage("Ce code est déjà utilisé.");

        RuleFor(x => x.Titre)
            .NotEmpty().MaximumLength(200);

        RuleFor(x => x.Objectif)
            .NotEmpty();
    }
}
