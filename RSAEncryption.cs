using System.Numerics;
using System.Security.Cryptography;
using System.Text;

namespace RSA
{
    public class RSAEncryption
    {
        private BigInteger _p;
        private BigInteger _q;
        private BigInteger _n;
        private BigInteger _phi;
        private BigInteger _e;
        private BigInteger _d;

        public BigInteger PublicKey => _e;
        public BigInteger Modulus => _n;
        public BigInteger PrivateKey => _d;

        public RSAEncryption()
        {
            _e = BigInteger.Zero;
            _d = BigInteger.Zero;
            _n = BigInteger.Zero;
        }

        public void GenerateKeys(int bitLength = 512)
        {
            // 1. Выбираем два простых числа p и q
            _p = GeneratePrimeNumber(bitLength);
            _q = GeneratePrimeNumber(bitLength);

            // 2. Вычисляем произведение n = p * q
            _n = _p * _q;

            // 3. Вычисляем функцию Эйлера φ(n) = (p-1)*(q-1)
            _phi = (_p - 1) * (_q - 1);

            // 4. Выбираем e такое, что 1 < e < φ(n) и НОД(e, φ(n)) = 1
            _e = ChoosePublicExponent(_phi);

            // 5. Вычисляем d такое, что d * e ≡ 1 mod φ(n)
            _d = CalculatePrivateExponent(_e, _phi);
        }

        private BigInteger GeneratePrimeNumber(int bitLength)
        {
            using (var rng = new RNGCryptoServiceProvider())
            {
                while (true)
                {
                    byte[] bytes = new byte[bitLength / 8 + 1];
                    rng.GetBytes(bytes);

                    // Устанавливаем старший бит для обеспечения нужной длины
                    bytes[bytes.Length - 1] = 0;

                    if (bitLength % 8 != 0)
                        bytes[bytes.Length - 2] |= (byte)(0x80 >> (bitLength % 8));
                    else
                        bytes[bytes.Length - 2] |= 0x80;

                    // Устанавливаем младший бит для нечетности
                    bytes[0] |= 0x01;

                    BigInteger number = new BigInteger(bytes);

                    if (number > 1 && IsProbablePrime(number, 10))
                        return number;
                }
            }
        }

        private bool IsProbablePrime(BigInteger n, int k)
        {
            if (n == 2 || n == 3)
                return true;

            if (n < 2 || n % 2 == 0)
                return false;

            BigInteger d = n - 1;
            int s = 0;

            while (d % 2 == 0)
            {
                d /= 2;
                s += 1;
            }

            using (var rng = new RNGCryptoServiceProvider())
            {
                for (int i = 0; i < k; i++)
                {
                    byte[] bytes = new byte[n.ToByteArray().LongLength];
                    BigInteger a;

                    do
                    {
                        rng.GetBytes(bytes);
                        a = new BigInteger(bytes);
                    }
                    while (a < 2 || a >= n - 1);

                    BigInteger x = BigInteger.ModPow(a, d, n);

                    if (x == 1 || x == n - 1)
                        continue;

                    for (int j = 0; j < s - 1; j++)
                    {
                        x = BigInteger.ModPow(x, 2, n);

                        if (x == 1)
                            return false;

                        if (x == n - 1)
                            break;
                    }

                    if (x != n - 1)
                        return false;
                }
            }

            return true;
        }

        private BigInteger ChoosePublicExponent(BigInteger phi)
        {
            // Если стандартные значения не подходят, ищем случайное
            using (var rng = new RNGCryptoServiceProvider())
            {
                while (true)
                {
                    byte[] bytes = new byte[4];
                    rng.GetBytes(bytes);
                    BigInteger e = new BigInteger(bytes);

                    if (e > 1 && e < phi && BigInteger.GreatestCommonDivisor(e, phi) == 1)
                        return e;
                }
            }
        }

        private BigInteger CalculatePrivateExponent(BigInteger e, BigInteger phi)
        {
            BigInteger x, y;
            ExtendedEuclideanAlgorithm(e, phi, out x, out y);

            if (x < 0)
                x += phi;

            return x;
        }

        private BigInteger ExtendedEuclideanAlgorithm(BigInteger a, BigInteger b, out BigInteger x, out BigInteger y)
        {
            if (b == 0)
            {
                x = 1;
                y = 0;
                return a;
            }

            BigInteger x1, y1;
            BigInteger gcd = ExtendedEuclideanAlgorithm(b, a % b, out x1, out y1);

            x = y1;
            y = x1 - (a / b) * y1;

            return gcd;
        }

        public byte[] Encrypt(byte[] message, BigInteger publicKey, BigInteger modulus)
        {
            BigInteger m = new BigInteger(message);

            if (m >= modulus)
                throw new ArgumentException("Message too large for modulus");

            BigInteger c = BigInteger.ModPow(m, publicKey, modulus);
            return c.ToByteArray();
        }

        public byte[] Decrypt(byte[] encryptedMessage)
        {
            BigInteger c = new BigInteger(encryptedMessage);
            BigInteger m = BigInteger.ModPow(c, _d, _n);
            return m.ToByteArray();
        }

        public byte[] EncryptString(string message, BigInteger publicKey, BigInteger modulus)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(message);
            return Encrypt(bytes, publicKey, modulus);
        }

        public string DecryptString(byte[] encryptedMessage)
        {
            byte[] decryptedBytes = Decrypt(encryptedMessage);
            return Encoding.UTF8.GetString(decryptedBytes);
        }
    }
}