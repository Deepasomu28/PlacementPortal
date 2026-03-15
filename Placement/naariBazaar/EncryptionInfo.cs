using Microsoft.AspNetCore.WebUtilities;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using naariBazaar.Models;

namespace naariBazaar
{
    public static class EncryptionInfo
    {
        const string SPASSPHRASEKEY = "!@#$%^&naariBazaar!@#$%^&";

        public static string EncryptString(string plainText)
        {
            SHA256 mySHA256 = SHA256Managed.Create();
            byte[] key = mySHA256.ComputeHash(Encoding.ASCII.GetBytes(SPASSPHRASEKEY));

            byte[] iv = new byte[16] { 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0 };

            Aes encryptor = Aes.Create();

            encryptor.Mode = CipherMode.CBC;
            encryptor.Key = key;
            encryptor.IV = iv;

            MemoryStream memoryStream = new MemoryStream();

            ICryptoTransform aesEncryptor = encryptor.CreateEncryptor();

            // Instantiate a new CryptoStream object to process the data and write it to the 
            // memory stream
            CryptoStream cryptoStream = new CryptoStream(memoryStream, aesEncryptor, CryptoStreamMode.Write);

            // Convert the plainText string into a byte array
            byte[] plainBytes = Encoding.ASCII.GetBytes(plainText);

            // Encrypt the input plaintext string
            cryptoStream.Write(plainBytes, 0, plainBytes.Length);

            // Complete the encryption process
            cryptoStream.FlushFinalBlock();

            // Convert the encrypted data from a MemoryStream to a byte array
            byte[] cipherBytes = memoryStream.ToArray();

            // Close both the MemoryStream and the CryptoStream
            memoryStream.Close();
            cryptoStream.Close();

			// Convert the encrypted byte array to a base64 encoded string
			//string cipherText = Convert.ToBase64String(cipherBytes, 0, cipherBytes.Length);

			string cipherText = WebEncoders.Base64UrlEncode(cipherBytes, 0, cipherBytes.Length);
			// Return the encrypted data as a string
			return cipherText;
        }

        public static string DecryptString(string cipherText)
        {
            SHA256 mySHA256 = SHA256Managed.Create();
            byte[] key = mySHA256.ComputeHash(Encoding.ASCII.GetBytes(SPASSPHRASEKEY));

            // Create secret IV
            byte[] iv = new byte[16] { 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0 };

            // Instantiate a new Aes object to perform string symmetric encryption
            Aes encryptor = Aes.Create();

            encryptor.Mode = CipherMode.CBC;
            //encryptor.KeySize = 256;
            //encryptor.BlockSize = 128;
            //encryptor.Padding = PaddingMode.Zeros;

            // Set key and IV
            encryptor.Key = key;
            encryptor.IV = iv;

            // Instantiate a new MemoryStream object to contain the encrypted bytes
            MemoryStream memoryStream = new MemoryStream();

            // Instantiate a new encryptor from our Aes object
            ICryptoTransform aesDecryptor = encryptor.CreateDecryptor();

            // Instantiate a new CryptoStream object to process the data and write it to the 
            // memory stream
            CryptoStream cryptoStream = new CryptoStream(memoryStream, aesDecryptor, CryptoStreamMode.Write);

            // Will contain decrypted plaintext
            string plainText = String.Empty;

            try
            {
                // Convert the ciphertext string into a byte array
                //byte[] cipherBytes = Convert.FromBase64String(cipherText);
				byte[] cipherBytes = WebEncoders.Base64UrlDecode(cipherText);
				// Decrypt the input ciphertext string
				cryptoStream.Write(cipherBytes, 0, cipherBytes.Length);

                // Complete the decryption process
                cryptoStream.FlushFinalBlock();

                // Convert the decrypted data from a MemoryStream to a byte array
                byte[] plainBytes = memoryStream.ToArray();

                // Convert the encrypted byte array to a base64 encoded string
                plainText = Encoding.ASCII.GetString(plainBytes, 0, plainBytes.Length);
            }
            finally
            {
                // Close both the MemoryStream and the CryptoStream
                memoryStream.Close();
                cryptoStream.Close();
            }

            // Return the encrypted data as a string
            return plainText;
        }

        public static string GetAuthToken(JwtSetting jwtData)
        {
            string sToken = Guid.NewGuid().ToString() + "*" + DateTime.Now.ToString();
            sToken = EncryptString(sToken);
            sToken = EncryptData(sToken, jwtData, true);
            return sToken;
        }
		public static string GetAuthToken()
		{
			string sToken = Guid.NewGuid().ToString() + "*" + DateTime.Now.ToString();
			sToken = EncryptString(sToken);
			return sToken;
		}

		public static bool IsValidToken(string token, bool checkExpiry)
        {
            bool IsValid = false;
            try
            {
                string DecryptedInput = DecryptString(token);
                string[] tokenData = DecryptedInput.Split('*');
                if (tokenData.Length == 2)
                {
                    DateTime RequestDate = Convert.ToDateTime(tokenData[1]);
                    TimeSpan TimeSpan = DateTime.Now.Subtract(RequestDate);

                    if (checkExpiry)
                    {
                        if (TimeSpan.TotalMinutes < 15)
                        {
                            IsValid = true;
                        }
                    }
                    else
                    {
                        IsValid = true;
                    }
                }
            }
            catch (Exception)
            {
            }

            return IsValid;
        }

        #region JWT based encryption methods
        public static string EncryptData(string dataValue, JwtSetting jwtData, bool isToken)
        {
            DateTime currentTime = DateTime.Now;
            JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();

            byte[] signingKey = Encoding.ASCII.GetBytes(jwtData.SecretKey);
            SecurityTokenDescriptor tokenDescriptor = new SecurityTokenDescriptor
            {
                Issuer = jwtData.Issuer,
                Audience = "",
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim("data",dataValue),
                    new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString()),
                    new Claim(JwtRegisteredClaimNames.Iat,currentTime.ToString(),ClaimValueTypes.Integer64)
                }),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(signingKey), SecurityAlgorithms.HmacSha256Signature)
            };

            if (isToken)
            {
                tokenDescriptor.NotBefore = DateTime.UtcNow;
                tokenDescriptor.Expires = currentTime.AddMinutes(Double.Parse(jwtData.AccessTokenExpireMinutes.ToString()));
            }

            SecurityToken token = tokenHandler.CreateToken(tokenDescriptor);
            string accessToken = tokenHandler.WriteToken(token);
            return accessToken;
        }

        public static string DecryptData(string dataValue, JwtSetting jwtData, bool isToken)
        {
            string authToken = "";
            JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();
            byte[] signingKey = Encoding.ASCII.GetBytes(jwtData.SecretKey);
            TokenValidationParameters validationParam = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtData.Issuer,
                ValidateAudience = false,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(signingKey)
            };

            validationParam.ValidateLifetime = isToken;

            SecurityToken securityToken;
            var principal = tokenHandler.ValidateToken(dataValue, validationParam, out securityToken);

            JwtSecurityToken tokenData = tokenHandler.ReadJwtToken(dataValue);
            bool isValid = false;
            if (tokenData != null && isToken && tokenData.ValidTo > DateTime.UtcNow && tokenData.Claims != null)
            {
                isValid = true;
            }
            else if (tokenData != null && !isToken && tokenData.Claims != null)
            {
                isValid = true;
            }

            if (isValid)
            {
                Claim claimData = tokenData.Claims.Where(t => t.Type == "data").FirstOrDefault();

                if (claimData != null)
                {
                    authToken = claimData.Value;
                }
            }

            return authToken;
        }
        #endregion 
    }

}