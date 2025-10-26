using HotelMaster_Pro.BusinessLogic.Exceptions;
using HotelMaster_Pro.BusinessLogic.Repository;
using HotelMaster_Pro.Common.Utilities;
using HotelMaster_Pro.Model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Threading.Tasks;

namespace HotelMaster_Pro.BusinessLogic.Controller
{
    public class UserController
    {
        private readonly UserRepository userRepository;
        public readonly int maxLoginAttempts;

        public UserController()
        {
            userRepository = new UserRepository();
            maxLoginAttempts = int.Parse(ConfigurationManager.AppSettings["MaxAttempts"] ?? "3");
        }

        public bool CheckAttempts(int loginAttempts)
        {
            if (loginAttempts >= maxLoginAttempts)
                return true;
            else
                return false;
        }

        public UserModel CheckUser(UserModel currentUser)
        {
            if (currentUser != null)
            {
                if (!currentUser.isActive)
                    throw new AccountDeactivatedException("Your account has been deactivated. Please contact administrator.");
            }
            else
            {
                throw new Exception("Invalid Credentials");
            }
            return currentUser;
        }

        public List<UserModel> GetUsers()
        {
            return new List<UserModel> { new UserModel() };
        }

        public async Task<UserModel> ValidateUser(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new InvalidUsernameException();
            if (string.IsNullOrWhiteSpace(password))
                throw new InvalidPasswordException();
            return CheckUser(await userRepository.ValidateUser(username, EncryptionHelper.EncryptPassword(password)));
        }
    }
}
