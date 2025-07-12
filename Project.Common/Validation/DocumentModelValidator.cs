using FluentValidation;
using Project.Model.Model.DocumentModel;

namespace Project.Common.Validation
{
    public class DocumentModelValidator : AbstractValidator<DocumentGoAddModel>
    {
        public DocumentModelValidator()
        {
            RuleFor(x => x.Summary)
                .NotEmpty().WithMessage("Trích yếu không được để trống")
                .MaximumLength(500).WithMessage("Trích yếu không được vượt quá 500 ký tự");
            
               
            RuleFor(x => x.CategoryId)
                .GreaterThan(0).WithMessage("Hình thức không hợp lệ");

            RuleFor(x => x.DeptId)
                .GreaterThan(0).WithMessage("Phòng ban không hợp lệ");

            RuleFor(x => x.OrganizationId)
                .GreaterThan(0).WithMessage("Đơn vị soạn thảo không hợp lệ");
            // Validate enum values
            RuleFor(x => x.Urgency)
                .IsInEnum().WithMessage("Độ khẩn không hợp lệ");

            RuleFor(x => x.Security)
                .IsInEnum().WithMessage("Mức độ mật không hợp lệ");


            RuleFor(x => x.ProcessingEndDate)
                .NotNull().WithMessage("Ngày xử lý không được để trống")
                .Must(date => BeAFutureOrTodayDate(date))
                .WithMessage("Ngày xử lý không được là ngày trong quá khứ");


            // Optional: Validate file uploads
            RuleForEach(x => x.Files).ChildRules(file =>
            {
                file.RuleFor(f => f.Length)
                    .LessThanOrEqualTo(100 * 1024 * 1024) // 10MB
                    .WithMessage("File không được vượt quá 100MB");

                file.RuleFor(f => f.FileName)
                    .NotEmpty().WithMessage("Tên file không hợp lệ");
            });
        }

        private bool BeAFutureOrTodayDate(DateTime? date)
        {
            return date.HasValue && date.Value.Date >= DateTime.Now.Date;
        }

    }
}
