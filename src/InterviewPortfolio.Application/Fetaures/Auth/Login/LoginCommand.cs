using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace InterviewPortfolio.Application.Fetaures.Auth.Login
{
    public class LoginCommand : IRequest<LoginResponse>
    {
        public string UserName { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;
    }
}
