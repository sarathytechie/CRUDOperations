using CRUDOperations.Models;

namespace CRUDOperations.IRepositories
{
    public interface IUserRepository
    {

        public Task<List<User>> GetUsers();

        public Task<User> GetUserById(int id);

        public Task<int> AddUser(User newUser);

        public Task<int> UpdateUser(User updateUser);

        public Task<int> DeleteUser(int userId);



    }
}
