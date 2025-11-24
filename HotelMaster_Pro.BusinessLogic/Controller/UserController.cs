using HotelMaster_Pro.BusinessLogic.Exceptions;
using HotelMaster_Pro.BusinessLogic.Exceptions.UserForm;
using HotelMaster_Pro.BusinessLogic.Repository;
using HotelMaster_Pro.Common.Utilities;
using HotelMaster_Pro.Model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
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
            return CheckUser(await userRepository.ValidateUser(EncryptionHelper.EncryptText(username), EncryptionHelper.EncryptText(password)));
        }

        public bool ValidateAddUser(UserModel newUser, string text)
        {
            UserRepository userRepository = new UserRepository();
            if (newUser == null) throw new UserNullException();
            if(string.IsNullOrWhiteSpace(newUser.username)) throw new UserInvalidUsernameException();
            if(string.IsNullOrWhiteSpace(newUser.fullname)) throw new UserInvalidFullnameException();
            if(string.IsNullOrWhiteSpace(newUser.role)) throw new UserInvalidRoleException();
            if(string.IsNullOrWhiteSpace(text)) throw new UserInvalidPasswordException();
            if (text.Length <= 7) throw new UserInvalidPasswordException("Password must be 8 characters long!");
            return true;
        }

        public async Task<string> SaveUser(UserModel newUser, string text)
        {
            return await userRepository.SaveUser(newUser, EncryptionHelper.EncryptText(text));
        }

        public async Task<DataTable> GetSearchUser(string searchTerm)
        {
            if(string.IsNullOrWhiteSpace(searchTerm)) return await userRepository.GetAllUsers(); 
            else return await userRepository.SearchUsers(searchTerm); 
        }

        public async Task DeleteUser(int selectedUserId)
        {
            if (selectedUserId <= 0)
            {
                throw new DeleteUserException("Invalid User ID provided.");
            }
            await userRepository.DeleteUser(selectedUserId);
        }
    }
}
