using CRUDOperations.IRepositories;
using CRUDOperations.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using System.Data;
using System.Formats.Asn1;

namespace CRUDOperations.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class UserCRUDOperationsController : ControllerBase
    {
        private readonly IUserRepository _userRepository;

        /// <summary>
        /// constructor to initialize the repository
        /// </summary>
        /// <param name="userRepository">IUserRepository instance</param>
        public UserCRUDOperationsController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        /// <summary>
        /// Get All Users from Db
        /// </summary>
        /// <returns>List of Users or Empty users list</returns>
        [HttpGet]
        [Route("GetUsersList")]
        public async Task<List<User>> GetUsers()
        {
            return await _userRepository.GetUsers();
        }

        /// <summary>
        /// Get User By their Id
        /// </summary>
        /// <param name="Id">UserId</param>
        /// <returns>User by their userId</returns>
        [HttpGet("{Id}")]
        [Description("Get Users by Id")]
        public async Task<User> GetUserById(int Id)
        {
            try
            {
                if (Id != 0)
                {
                    return await _userRepository.GetUserById(Id);
                }
            }
            catch (Exception e)
            {

            }

            return new User();
        }

        /// <summary>
        /// Add user to the system
        /// </summary>
        /// <param name="addUser">New User Values</param>
        /// <returns>success or failure based on the funtion</returns>
        [HttpPost]
        [Route("AddUser")]
        public async Task<int> AddUser(User addUser)
        {
            try
            {
                if (addUser != null)
                {
                    return await _userRepository.AddUser(addUser);
                }
            }
            catch (Exception e)
            {

            }

            return 0;
        }

        /// <summary>
        /// Update the User values
        /// </summary>
        /// <param name="updateUser">User Values</param>
        /// <returns>updated user value</returns>
        [HttpPost]
        [Route("UpdateUser")]
        public async Task<int> UpdateUser(User updateUser)
        {
            try
            {
                if (updateUser != null)
                {
                    return await _userRepository.UpdateUser(updateUser);
                }
            }
            catch (Exception e)
            {

            }

            return 0;
        }

        /// <summary>
        /// Delete the user by passing the UserId
        /// </summary>
        /// <param name="userId">User Id Value</param>
        /// <returns>1 as Success 0 as failure</returns>
        [HttpDelete]
        [Route("DeleteUser")]
        public async Task<int> DeleteUser(int userId)
        {
            try
            {
                if (userId != 0)
                {
                    return await _userRepository.DeleteUser(userId);
                }
            }
            catch (Exception e)
            {

            }

            return 0;
        }
    }
}
