using HotelMaster_Pro.BusinessLogic.Exceptions;
using HotelMaster_Pro.BusinessLogic.Repository;
using HotelMaster_Pro.Model;
using System;
using System.Collections.Generic;
using System.Configuration;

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

        public void CheckUser(UserModel currentUser)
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
        }

        public List<UserModel> GetUsers()
        {
            return new List<UserModel> { new UserModel() };
        }

        public UserModel ValidateUser(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new InvalidUsernameException();
            if (string.IsNullOrWhiteSpace(password))
                throw new InvalidPasswordException();
            //try
            //{
            //    if (string.IsNullOrWhiteSpace(username))
            //    {
            //        throw new InvalidUsernameException();
            //    }
            //    if (string.IsNullOrWhiteSpace(password))
            //    {
            //        throw new InvalidPasswordException();
            //    }
            //}
            //catch (InvalidCastException ex)
            //{
            //    //logs the error
            //}
            return userRepository.ValidateUser(username, password);
        }
    }
}
