using CoreApplication.features.Auth.Commands.CmdRegister;
using CoreApplication.Interface.Register;
using CoreApplication.Models;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace precistance.Repository.Rigister
{
    public class CmdRegisterRepoAsync : ICmdRegisterRepoAsync
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public CmdRegisterRepoAsync(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<int> RegisterAsync(CmdRegister user)
        {
            var newUser = new ApplicationUser
            {
                UserName = user.Username,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
            };

            var result = await _userManager.CreateAsync(newUser, user.Password);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new Exception($"Registration failed: {errors}");
            }

            return 1; // Or user.Id or any indicator
        }
    }
}
