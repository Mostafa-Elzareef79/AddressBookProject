using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreApplication.Interface.shared
{
    public interface ICryptoService
    {
        string GetPublicKey();              
        string Encrypt(string plainText);      
        string Decrypt(string encrypted);      
    }
}
