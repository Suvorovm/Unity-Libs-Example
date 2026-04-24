using System.Security.Cryptography;
using System.Text;
using Auth.Encryption.Interface;
using UnityEngine.Device;

namespace Auth.Encryption
{
    public class DeviceKeyProvider : IKeyProvider
    {
        // Ключ уникален для устройства — усложняет перенос токена на другое устройство
        public byte[] GetKey()
        {
            string deviceId = SystemInfo.deviceUniqueIdentifier;
            using SHA256 sha = SHA256.Create();
            return sha.ComputeHash(Encoding.UTF8.GetBytes(deviceId));
        }
    }
}