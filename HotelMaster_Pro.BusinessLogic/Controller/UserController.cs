using HotelMaster_Pro.BusinessLogic.Repository;
using HotelMaster_Pro.Model;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace HotelMaster_Pro.BusinessLogic.Controller
{
    public class UserController
    {
        private readonly UserRepository userRepository;

        public UserController() { userRepository = new UserRepository(); }

        public void CheckUser(UserModel currentUser)
        {
            if (currentUser != null)
            {
                if (!currentUser.isActive)
                {
                    throw new Exception("00003");
                    //return;
                }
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
            try
            {
                if (string.IsNullOrWhiteSpace(username))
                {
                    throw new Exception("00001");
                }
                if (string.IsNullOrWhiteSpace(password))
                {
                    throw new Exception("00002");
                }
            }
            catch (InvalidCastException ex)
            {
                //logs the error
            }
            return userRepository.ValidateUser(username, password);
        }
    }
}
