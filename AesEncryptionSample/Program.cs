using AesEncryptionSample;

string secretKey = "MySuperSecretKey@123";
string plainText = "Hello AES 256 Encryption!";

string encrypted = AesEncryptionHelper.Encrypt(plainText, secretKey);
Console.WriteLine($"🔒 Encrypted: {encrypted}");

string decrypted = AesEncryptionHelper.Decrypt(encrypted, secretKey);
Console.WriteLine($"🔓 Decrypted: {decrypted}");


Console.ReadLine();