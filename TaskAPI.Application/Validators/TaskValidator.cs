using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskAPI.Application.DTOs;
using TaskAPI.Application.Responses;

namespace TaskAPI.Application.Validators
{
    public class TaskValidator : AbstractValidator<TaskItemDTO>
    {
        public TaskValidator()
        {
            RuleFor(t => t.Title)
               .NotEmpty().WithMessage("Title is required.")
                          .WithErrorCode(((int)Error_Codes.TitleRequired).ToString())

               .MaximumLength(200).WithMessage("Title cannot exceed 200 characters.")
                         .WithErrorCode(((int)Error_Codes.TitleTooLong).ToString());


            RuleFor(t => t.Description)
                .NotEmpty().WithMessage("description is required.")
                           .WithErrorCode(((int)Error_Codes.DescriptionRequired).ToString())

                .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters.")
                           .WithErrorCode(((int)Error_Codes.DescriptionTooLong).ToString());


            RuleFor(t => t.CreatedAt)
                .LessThanOrEqualTo(DateTime.Now)
                .WithMessage("Startdate cannot be in the future.")
                        .WithErrorCode(((int)Error_Codes.InvalidCreatedAt).ToString());


            RuleFor(t => t.DueDate)
                .GreaterThanOrEqualTo(t => t.CreatedAt)
                .When(t => t.DueDate.HasValue)
                .WithMessage("DueDate must be after CreatedAt.")
                        .WithErrorCode(((int)Error_Codes.InvalidDueDate).ToString());

        }

    }
}
