#nullable disable
namespace CAFEAPP.Models
{
	public interface IUser
	{

		int UserId { get; set; }
		string UserName { get; set; }
		string Email { get; set; }
		string Password { get; set; }


	}
	public class User : IUser
	{
		public int UserId { get; set; }
		public string UserName { get; set; }
		public string Email { get; set; }
		public string Password { get; set; }

	}
}
