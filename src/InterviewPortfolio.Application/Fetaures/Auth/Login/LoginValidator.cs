using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace InterviewPortfolio.Application.Fetaures.Auth.Login
{
    public class LoginValidator : AbstractValidator<LoginCommand>
    {
        public LoginValidator()
        {
            RuleFor(x => x.UserName)
                .NotEmpty();

            RuleFor(x => x.Password)
                .NotEmpty();
        }
    }
}
