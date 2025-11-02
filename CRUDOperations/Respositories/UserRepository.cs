using CRUDOperations.IRepositories;
using CRUDOperations.Models;
using Microsoft.Data.SqlClient;
using Dapper;
using System.Data;


namespace CRUDOperations.Respositories
{
    /// <summary>
    /// User Repository to handle CRUD Operations on
    /// Users.
    /// </summary>
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;

        public UserRepository(IConfiguration configuration)
        {
            if (_connectionString == null)
            {
                _connectionString = configuration.GetConnectionString("DefaultConnection");
            }
        }

        private IDbConnection GetConnection()
        {
            try
            {
                return new SqlConnection(_connectionString);
            }
            catch (Exception e)
            {
                throw new Exception("request not get");
            }
        }

        public async Task<int> AddUser(User newUser)
        {
            try
            {
                using (var dbConnect = GetConnection())
                {
                    var insertQuery = "INSERT INTO dbo.[User] (Username,Password,CreatedBy,CreatedAt,IsActive) VALUES(@Username,@Password,@CreatedBy,@CreatedAt,1)";
                    var resultUser = await dbConnect.ExecuteScalarAsync<int>(insertQuery, newUser);
                    return resultUser;
                }
            }
            catch (Exception e)
            {

            }
            return 0;
        }

        public async Task<int> DeleteUser(int userId)
        {
            try
            {
                using (var dbConnection = GetConnection())
                {
                    return await dbConnection.ExecuteAsync($"UPDATE [dbo].[User] SET IsActive='0'WHERE ID={userId}");
                    //if (availableUser != null)
                    //{
                    //    //User availableDbUser = availableUser;
                    //    return availableUser;
                    //}
                }
            }
            catch (Exception e)
            {
                throw new Exception($"Exception as :{e.Message}");
            }

            return 0;
        }

        public async Task<User> GetUserById(int id)
        {
            try
            {
                using (var dbConnection = GetConnection())
                {
                    var availableUser = await dbConnection.QuerySingleOrDefaultAsync<User>($"SELECT * FROM [dbo].[User] WHERE ID='{id}' AND IsActive = 1");
                    if (availableUser != null)
                    {
                        //User availableDbUser = availableUser;
                        return availableUser;
                    }
                }
            }
            catch (Exception e)
            {
                throw new Exception($"Exception as :{e.Message}");
            }

            return new User();
        }

        public async Task<List<User>> GetUsers()
        {
            try
            {
                using (var dbConnection = GetConnection())
                {
                    var availableUser = await dbConnection.QueryAsync<User>(@"SELECT * FROM [dbo].[User] WHERE IsActive = 1");

                    if (availableUser != null)
                    {
                        List<User> availableDbUsers = availableUser.ToList();
                        return availableDbUsers;
                    }
                }

            }
            catch (Exception e)
            {
                throw new Exception($"Exception as :{e.Message}");
            }

            return new List<User>();
        }

        public async Task<int> UpdateUser(User updateUser)
        {
            try
            {
                using (var dbConnect = GetConnection())
                {
                    var updateQuery = "UPDATE dbo.[User] SET Password=@Password,CreatedBy=@CreatedBy,CreatedAt=@CreatedAt where ID=@Id";
                    return await dbConnect.ExecuteAsync(updateQuery, updateUser);
                }
            }
            catch (Exception ex)
            {

            }

            return 0;
        }
    }
}
