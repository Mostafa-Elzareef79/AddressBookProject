using CoreApplication.Interface.shared;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.OpenSsl;
using Org.BouncyCastle.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace CoreApplication.shared.Encrept
{
    public class CryptoService : ICryptoService
    {
        private readonly string _publicKeyPath;
        private readonly string _privateKeyPath;
        private readonly RSACryptoServiceProvider _privateKey;
        private readonly RSACryptoServiceProvider _publicKey;
        public CryptoService(IHostEnvironment env)
        {
            _publicKeyPath = Path.Combine(env.ContentRootPath, "keys", "public.pem");
            _privateKeyPath = Path.Combine(env.ContentRootPath, "keys", "private.pem");
            _privateKey = GetPrivateKeyFromPemFile(_privateKeyPath);
            _publicKey = GetPublicKeyFromPemFile(_publicKeyPath);
        }
        private RSACryptoServiceProvider GetPrivateKeyFromPemFile(string filePath)
        {

            using (TextReader privateKeyTextReader = new StringReader(File.ReadAllText(filePath)))
            {
                var pemReader = new PemReader(privateKeyTextReader);
                AsymmetricCipherKeyPair readKeyPair = (AsymmetricCipherKeyPair)pemReader.ReadObject();

                RSAParameters rsaParams = DotNetUtilities.ToRSAParameters((RsaPrivateCrtKeyParameters)readKeyPair.Private);
                RSACryptoServiceProvider csp = new RSACryptoServiceProvider();
                csp.ImportParameters(rsaParams);
                return csp;
            }
        }

        private RSACryptoServiceProvider GetPublicKeyFromPemFile(String filePath)
        {
            using (TextReader publicKeyTextReader = new StringReader(File.ReadAllText(filePath)))
            {
                RsaKeyParameters publicKeyParam = (RsaKeyParameters)new PemReader(publicKeyTextReader).ReadObject();

                RSAParameters rsaParams = DotNetUtilities.ToRSAParameters(publicKeyParam);

                RSACryptoServiceProvider csp = new RSACryptoServiceProvider();
                csp.ImportParameters(rsaParams);
                return csp;
            }
        }

        public string GetPublicKey()
        {
            return File.ReadAllText(_publicKeyPath);
        }


         
        // Encrypts a string using a public key.
        public string Encrypt(string text)
        {
            var encryptedBytes = _publicKey.Encrypt(Encoding.UTF8.GetBytes(text), false);
            return Convert.ToBase64String(encryptedBytes);
        }

        public string Decrypt(string encrypted)
        {
            try
            {
                var decryptedBytes = _privateKey.Decrypt(Convert.FromBase64String(encrypted), false);
                return Encoding.UTF8.GetString(decryptedBytes, 0, decryptedBytes.Length);
            }
            catch(Exception ex) {


                return "";
            
            }
        }


    }
}
