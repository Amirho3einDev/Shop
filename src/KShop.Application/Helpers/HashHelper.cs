using System.Security.Cryptography;
using System.Text;

namespace KShop.Application.Helpers; 
internal class HashHelper
{
	public static string EncodeSHA256(string input)
	{
		var inputBytes = Encoding.UTF8.GetBytes(input);
		var inputHash = SHA256.HashData(inputBytes);
		return Convert.ToHexString(inputHash);
	}
}
