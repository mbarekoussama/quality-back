using back.Application.Common.Interfaces;
using back.Application.Documents.Commands;
using back.Domain.Enums;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace back.Application.Documents.Validators;

public class CreateDocumentCommandValidator
    : AbstractValidator<CreateDocumentCommand>
{
    public CreateDocumentCommandValidator(IApplicationDbContext db)
    {
        RuleFor(x => x.OrganisationId)
            .NotEmpty()
            .MustAsync(async (id, ct) =>
                await db.Organisations.AnyAsync(
                    o => o.Id == id && o.Statut == StatutOrganisation.ACTIF, ct))
            .WithMessage("Organisation introuvable ou inactive.");

        RuleFor(x => x.Code)
            .NotEmpty().MaximumLength(20)
            .MustAsync(async (cmd, code, ct) =>
                !await db.Documents.AnyAsync(d =>
                    d.OrganisationId == cmd.OrganisationId &&
                    d.Code == code.ToUpper(), ct))
            .WithMessage("Ce code de document existe déjà dans cette organisation.");

        RuleFor(x => x.Titre)
            .NotEmpty().MaximumLength(200);

        RuleFor(x => x.NumeroVersion)
            .NotEmpty().MaximumLength(10)
            .Matches(@"^v\d+(\.\d+)*$")
            .WithMessage("Format de version requis : v1.0, v2.1, v1.0.1...");

        RuleFor(x => x.EtabliParId)
            .NotEmpty()
            .MustAsync(async (id, ct) =>
                await db.Utilisateurs.AnyAsync(u => u.Id == id && u.Actif, ct))
            .WithMessage("Utilisateur introuvable ou inactif.");

        When(x => x.ProcessusId.HasValue, () =>
        {
            RuleFor(x => x.ProcessusId!.Value)
                .MustAsync(async (id, ct) =>
                    await db.Processus.AnyAsync(p => p.Id == id, ct))
                .WithMessage("Processus introuvable.");
        });
    }
}

public class UpdateDocumentCommandValidator
    : AbstractValidator<UpdateDocumentCommand>
{
    public UpdateDocumentCommandValidator(IApplicationDbContext db)
    {
        RuleFor(x => x.Id).NotEmpty();

        RuleFor(x => x.Code)
            .NotEmpty().MaximumLength(20);

        RuleFor(x => x.Titre)
            .NotEmpty().MaximumLength(200);

        When(x => x.ProcessusId.HasValue, () =>
        {
            RuleFor(x => x.ProcessusId!.Value)
                .MustAsync(async (id, ct) =>
                    await db.Processus.AnyAsync(p => p.Id == id, ct))
                .WithMessage("Processus introuvable.");
        });
    }
}

public class AjouterVersionCommandValidator
    : AbstractValidator<AjouterVersionCommand>
{
    public AjouterVersionCommandValidator(IApplicationDbContext db)
    {
        RuleFor(x => x.DocumentId)
            .NotEmpty()
            .MustAsync(async (id, ct) =>
                await db.Documents.AnyAsync(d => d.Id == id, ct))
            .WithMessage("Document introuvable.");

        RuleFor(x => x.NumeroVersion)
            .NotEmpty().MaximumLength(10)
            .Matches(@"^v\d+(\.\d+)*$")
            .WithMessage("Format de version requis : v1.0, v2.1...");

        RuleFor(x => x.EtabliParId)
            .NotEmpty()
            .MustAsync(async (id, ct) =>
                await db.Utilisateurs.AnyAsync(u => u.Id == id && u.Actif, ct))
            .WithMessage("Utilisateur introuvable ou inactif.");
    }
}
