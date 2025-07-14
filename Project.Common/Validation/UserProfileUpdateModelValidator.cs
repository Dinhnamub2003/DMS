using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.Model.Model.UserModel;
using FluentValidation;


namespace Project.Common.Validation
{
    public class UserProfileUpdateModelValidator : AbstractValidator<UserProfileUpdateModel>
    {
        public UserProfileUpdateModelValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("Tên không được để trống")
                .MaximumLength(100).WithMessage("Tên không được vượt quá 100 ký tự");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Họ không được để trống")
                .MaximumLength(100).WithMessage("Họ không được vượt quá 100 ký tự");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email không được để trống")
                .EmailAddress().WithMessage("Email không đúng định dạng")
                .MaximumLength(255).WithMessage("Email không được vượt quá 255 ký tự");

            RuleFor(x => x.Dob)
                .LessThan(DateTime.Now.AddYears(-16))
                .When(x => x.Dob.HasValue)
                .WithMessage("Người dùng phải trên 16 tuổi");

            RuleFor(x => x.Gender)
                .Must(x => x == true || x == false)
                .WithMessage("Giới tính phải được chọn");

            // Validation cho OrganizationId và DeptId nếu cần
            RuleFor(x => x.OrganizationId)
                .GreaterThan(0)
                .When(x => x.OrganizationId.HasValue)
                .WithMessage("Organization ID phải lớn hơn 0");

            RuleFor(x => x.DeptId)
                .GreaterThan(0)
                .When(x => x.DeptId.HasValue)
                .WithMessage("Department ID phải lớn hơn 0");
        }
    }
}
