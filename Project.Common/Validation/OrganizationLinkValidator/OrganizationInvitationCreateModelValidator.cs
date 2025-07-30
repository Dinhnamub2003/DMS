using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using Project.Model.Model.OrganizationLink;
using Project.Model.Model.OrganizationModel.OrganizationInvitationModel;

namespace Project.Common.Validation.OrganizationLinkValidator
{
    public class OrganizationInvitationCreateModelValidator : AbstractValidator<OrganizationInvitationCreateModel>
    {
        public OrganizationInvitationCreateModelValidator()
        {
            RuleFor(x => x.ReceiverOrganizationId)
                .GreaterThan(0)
                .WithMessage("Receiver Organization ID must be greater than 0");

            RuleFor(x => x.Message)
                .MaximumLength(1000)
                .WithMessage("Message cannot exceed 1000 characters");

            RuleFor(x => x.ExpiryDays)
                .InclusiveBetween(1, 30)
                .WithMessage("Expiry days must be between 1 and 30");
        }
    }

    public class OrganizationInvitationResponseModelValidator : AbstractValidator<OrganizationInvitationResponseModel>
    {
        public OrganizationInvitationResponseModelValidator()
        {
            RuleFor(x => x.InvitationId)
                .GreaterThan(0)
                .WithMessage("Invitation ID must be greater than 0");

            RuleFor(x => x.Action)
                .IsInEnum()
                .WithMessage("Invalid action specified");

            RuleFor(x => x.ResponseMessage)
                .MaximumLength(500)
                .WithMessage("Response message cannot exceed 500 characters");
        }
    }
}
