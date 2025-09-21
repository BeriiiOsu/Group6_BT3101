using HotelMaster_Pro.BusinessLogic.Exceptions;
using HotelMaster_Pro.BusinessLogic.Repository;
using HotelMaster_Pro.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelMaster_Pro.BusinessLogic.Controller
{
    public class UserController
    {
        private readonly UserRepository userRepository;

        public UserController() { userRepository = new UserRepository(); }

        public bool CheckAttempts(int loginAttempts)
        {
            throw new NotImplementedException();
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
