using System.Security.Cryptography;
using System.Text;

namespace EncDecTool.Crypto
{
    internal static class ASE256
    {
		private const int SaltSize = 16;
		private const int NonceSize = 12;
		private const int TagSize = 16;

		/// <summary>
		/// 派生AES密钥
		/// </summary>
		/// <param name="password">密码</param>
		/// <param name="salt">盐</param>
		/// <param name="byteLength">派生密钥长度</param>
		/// <param name="iterations">迭代次数（越大越安全且越慢</param>
		/// <returns>派生的AES密钥</returns>
		public static byte[] DeriveAesKey(string password, byte[] salt,int iterations= 600_000, byte byteLength = 32) {
			using var kdf = new Rfc2898DeriveBytes(
				password,
				salt,
				iterations,
				HashAlgorithmName.SHA256);

			return kdf.GetBytes(byteLength);
		}

		/// <summary>
		/// v1版本的加密算法
		/// 唯一编号：HgnimCryptoN0
		/// 命名：ASE256-HgimV1
		/// </summary>
		internal static class HgV1 {
			/// <summary>
			/// 字符串加密
			/// </summary>
			/// <param name="inputContent">字符串内容</param>
			/// <param name="password">密码</param>
			/// <returns></returns>
			public static string Encrypt(string inputContent, string password) {
				byte[] iptBytes = Encoding.UTF8.GetBytes(inputContent);

				byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
				byte[] nonce = RandomNumberGenerator.GetBytes(NonceSize);
				byte[] cipher = new byte[iptBytes.Length];
				byte[] tag = new byte[TagSize];

				byte[] key = DeriveAesKey(password, salt);

				using (var aes = new AesGcm(key, TagSize))
					aes.Encrypt(nonce, iptBytes, cipher, tag);

				byte[] outBytes = new byte[SaltSize + NonceSize + cipher.Length + TagSize];
				Buffer.BlockCopy(salt, 0, outBytes, 0, SaltSize);
				Buffer.BlockCopy(nonce, 0, outBytes, SaltSize, NonceSize);
				Buffer.BlockCopy(cipher, 0, outBytes, SaltSize + NonceSize, cipher.Length);
				Buffer.BlockCopy(tag, 0, outBytes, SaltSize + NonceSize + cipher.Length, TagSize);

				return Convert.ToBase64String(outBytes);
			}

			/// <summary>
			/// 字符串加密的密文解密
			/// </summary>
			/// <param name="inputContent">密文输入</param>
			/// <param name="password">密码</param>
			/// <returns></returns>
			public static string Decrypt(string inputContent, string password) {
				byte[] iptBytes = Convert.FromBase64String(inputContent);

				byte[] salt = new byte[SaltSize];
				byte[] nonce = new byte[NonceSize];
				byte[] tag = new byte[TagSize];
				int cipherLen = iptBytes.Length - SaltSize - NonceSize - TagSize;
				byte[] cipher = new byte[cipherLen];

				Buffer.BlockCopy(iptBytes, 0, salt, 0, SaltSize);
				Buffer.BlockCopy(iptBytes, SaltSize, nonce, 0, NonceSize);
				Buffer.BlockCopy(iptBytes, SaltSize + NonceSize, cipher, 0, cipherLen);
				Buffer.BlockCopy(iptBytes, SaltSize + NonceSize + cipherLen, tag, 0, TagSize);

				byte[] key = DeriveAesKey(password, salt);
				byte[] outBytes = new byte[cipher.Length];

				using (var aes = new AesGcm(key, TagSize))
					aes.Decrypt(nonce, cipher, tag, outBytes);

				return Encoding.UTF8.GetString(outBytes);
			}
		}
	}
}
