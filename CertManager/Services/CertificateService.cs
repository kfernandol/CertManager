using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace CertManager.Services
{
    public static class CertificateService
    {
        // Creates a self-signed certificate with custom DN and expiry date
        public static byte[] Create(string password, string distinguishedName, DateTime expiry)
        {
            using var rsa = RSA.Create(4096);

            var request = new CertificateRequest(
                distinguishedName,
                rsa,
                HashAlgorithmName.SHA256,
                RSASignaturePadding.Pkcs1
            );

            request.CertificateExtensions.Add(new X509KeyUsageExtension(
                X509KeyUsageFlags.DataEncipherment | X509KeyUsageFlags.DigitalSignature,
                critical: true
            ));

            var cert = request.CreateSelfSigned(DateTimeOffset.Now, new DateTimeOffset(expiry));
            return cert.Export(X509ContentType.Pfx, password);
        }

        // Installs the .pfx into the LocalMachine store
        // nonExportable: prevents the private key from ever being exported back to a .pfx
        public static string Install(string pfxPath, string password, bool exportable, StoreLocation storeLocation)
        {
            var flags = X509KeyStorageFlags.PersistKeySet;

            flags |= storeLocation == StoreLocation.LocalMachine
                ? X509KeyStorageFlags.MachineKeySet
                : X509KeyStorageFlags.UserKeySet;

            // Exportable flag must be explicitly added — without it the key is non-exportable by default
            if (exportable)
                flags |= X509KeyStorageFlags.Exportable;

            var cert = new X509Certificate2(pfxPath, password, flags);

            using var store = new X509Store(StoreName.My, storeLocation);
            store.Open(OpenFlags.ReadWrite);
            store.Add(cert);

            return cert.Thumbprint;
        }

        public static X509Certificate2 LoadFromStore(string thumbprint, StoreLocation storeLocation = StoreLocation.LocalMachine)
        {
            using var store = new X509Store(StoreName.My, storeLocation);
            store.Open(OpenFlags.ReadOnly);

            var results = store.Certificates.Find(X509FindType.FindByThumbprint, thumbprint, false);
            if (results.Count == 0) throw new Exception($"Certificate not found in {storeLocation}: {thumbprint}");

            return results[0];
        }

        public static X509Certificate2 LoadFromPfx(string pfxPath, string password) =>
            new X509Certificate2(pfxPath, password, X509KeyStorageFlags.Exportable);

        // Hybrid RSA-4096 + AES-256 GCM
        // Layout: [2 bytes: RSA block size][RSA-encrypted AES key][12 bytes: nonce][16 bytes: GCM tag][ciphertext]
        public static string Encrypt(string plainText, X509Certificate2 cert)
        {
            var aesKey = new byte[32];
            var nonce = new byte[12];
            RandomNumberGenerator.Fill(aesKey);
            RandomNumberGenerator.Fill(nonce);

            var plainBytes = Encoding.UTF8.GetBytes(plainText);
            var cipherBytes = new byte[plainBytes.Length];
            var tag = new byte[16];

            using (var aesGcm = new AesGcm(aesKey, 16))
                aesGcm.Encrypt(nonce, plainBytes, cipherBytes, tag);

            using var rsa = cert.GetRSAPublicKey()!;
            var encryptedAesKey = rsa.Encrypt(aesKey, RSAEncryptionPadding.OaepSHA256);

            using var ms = new MemoryStream();
            using var bw = new BinaryWriter(ms);
            bw.Write((ushort)encryptedAesKey.Length);
            bw.Write(encryptedAesKey);
            bw.Write(nonce);
            bw.Write(tag);
            bw.Write(cipherBytes);

            return Convert.ToBase64String(ms.ToArray());
        }

        public static string Decrypt(string encryptedBase64, X509Certificate2 cert)
        {
            var raw = Convert.FromBase64String(encryptedBase64);

            using var ms = new MemoryStream(raw);
            using var br = new BinaryReader(ms);

            var rsaKeyLen = br.ReadUInt16();
            var encryptedAesKey = br.ReadBytes(rsaKeyLen);
            var nonce = br.ReadBytes(12);
            var tag = br.ReadBytes(16);
            var cipherBytes = br.ReadBytes((int)(ms.Length - ms.Position));

            using var rsa = cert.GetRSAPrivateKey()!;
            var aesKey = rsa.Decrypt(encryptedAesKey, RSAEncryptionPadding.OaepSHA256);

            var plainBytes = new byte[cipherBytes.Length];
            using (var aesGcm = new AesGcm(aesKey, 16))
                aesGcm.Decrypt(nonce, cipherBytes, tag, plainBytes);

            return Encoding.UTF8.GetString(plainBytes);
        }
    }
}
