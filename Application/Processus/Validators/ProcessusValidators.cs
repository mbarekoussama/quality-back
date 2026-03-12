using back.Application.Common.Interfaces;
using back.Application.Processus.Commands;
using back.Domain.Enums;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace back.Application.Processus.Validators;

public class CreateProcessusCommandValidator
    : AbstractValidator<CreateProcessusCommand>
{
    public CreateProcessusCommandValidator(IApplicationDbContext db)
    {
        RuleFor(x => x.OrganisationId)
            .NotEmpty()
            .MustAsync(async (id, ct) =>
                await db.Organisations.AnyAsync(
                    o => o.Id == id && o.Statut == StatutOrganisation.ACTIF, ct))
            .WithMessage("Organisation introuvable ou inactive.");

        RuleFor(x => x.Code)
            .NotEmpty().MaximumLength(10)
            .Matches(@"^P-\d{2,3}$")
            .WithMessage("Format requis : P-01, P-02, P-10...")
            .MustAsync(async (cmd, code, ct) =>
                !await db.Processus.AnyAsync(p =>
                    p.OrganisationId == cmd.OrganisationId &&
                    p.Code == code, ct))
            .WithMessage("Ce code existe déjà dans cette organisation.");

        RuleFor(x => x.Nom)
            .NotEmpty().MaximumLength(200);

        RuleFor(x => x.PiloteId)
            .NotEmpty()
            .MustAsync(async (id, ct) =>
                await db.Utilisateurs.AnyAsync(u => u.Id == id && u.Actif, ct))
            .WithMessage("Pilote introuvable ou inactif.");

        RuleFor(x => x.Finalites)
            .NotNull().NotEmpty()
            .WithMessage("Au moins une finalité est requise.");

        RuleFor(x => x.Objectifs)
            .NotNull().NotEmpty()
            .WithMessage("Au moins un objectif est requis.");
    }
}

public class UpdateProcessusCommandValidator
    : AbstractValidator<UpdateProcessusCommand>
{
    public UpdateProcessusCommandValidator(IApplicationDbContext db)
    {
        RuleFor(x => x.Id).NotEmpty();

        RuleFor(x => x.Code)
            .NotEmpty().MaximumLength(10)
            .Matches(@"^P-\d{2,3}$")
            .WithMessage("Format requis : P-01, P-02, P-10...");

        RuleFor(x => x.Nom)
            .NotEmpty().MaximumLength(200);

        RuleFor(x => x.PiloteId)
            .NotEmpty()
            .MustAsync(async (id, ct) =>
                await db.Utilisateurs.AnyAsync(u => u.Id == id && u.Actif, ct))
            .WithMessage("Pilote introuvable ou inactif.");
    }
}
