#nullable disable
using Dapper;
using Microsoft.Data.SqlClient;
using CAFEAPP.Models;
using System.Data;

namespace CAFEAPP.DBContext
{
	public class LoginConnection
	{
		private readonly IConfiguration _config;
		public LoginConnection(IConfiguration config)
		{
			_config = config;
		}

		public User Login(IUser user)
		{
			using var connection = new SqlConnection(_config.GetConnectionString("ACO"));
			var sqlStr = "[dbo].[Login]";
			var param = new DynamicParameters();
			param.Add("@UserName", user.UserName, DbType.String, ParameterDirection.Input);
			param.Add("@Password", user.Password, DbType.String, ParameterDirection.Input);
			return connection.QueryFirstOrDefault<User>(sqlStr, param);

		}
	}
}
