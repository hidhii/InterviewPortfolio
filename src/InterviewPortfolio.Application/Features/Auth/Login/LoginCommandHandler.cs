using BCrypt.Net;
using InterviewPortfolio.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace InterviewPortfolio.Application.Fetaures.Auth.Login
{
    public class LoginCommandHandler
    : IRequestHandler<LoginCommand, LoginResponse>
    {
        private readonly IUserRepository _userRepository;

        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public LoginCommandHandler(
            IUserRepository userRepository,
            IJwtTokenGenerator jwtTokenGenerator)
        {
            _userRepository = userRepository;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<LoginResponse> Handle(
            LoginCommand request,
            CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByUserNameAsync(
            request.UserName,
            cancellationToken);

            if (user is null)
            {
                throw new UnauthorizedAccessException("Invalid username or password.");
            }

            var isValid =
                BCrypt.Net.BCrypt.Verify(
                    request.Password,
                    user.PasswordHash);

            if (!isValid)
            {
                throw new UnauthorizedAccessException("Invalid username or password.");
            }

            var token = _jwtTokenGenerator.Generate(user);

            //return new LoginResponse
            //{
            //    AccessToken = token,
            //    ExpiresOn = DateTime.UtcNow.AddHours(1)
            //};
            throw new Exception("Testing logging");
        }
    }
}
