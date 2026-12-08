using System.Security.Cryptography;

namespace LabWork15
{
    public class CodeGenerator
    {
        private const string Alphabet = "0123456789ABCDEFGHJKLMNPQRSTUVWXYZ";
        private const sbyte Segments = 3;
        private const sbyte SegmentLength = 4;

        public static string GenerateKey()
        {
            sbyte totalChars = Segments * SegmentLength;

            char[] keyStruct = new char[totalChars + (Segments - 1)];

            int randomIndex = 0;
            int charIndex = 0;

            for (int i = 0; i < Segments; i++)
            {
                for (int j = 0; j < SegmentLength; j++)
                {
                    randomIndex = RandomNumberGenerator.GetInt32(Alphabet.Length);
                    keyStruct[charIndex] = Alphabet[randomIndex];
                    charIndex++;
                }
                if (i < Segments - 1)
                {
                    keyStruct[charIndex] = '-';
                    charIndex++;
                }
            }

            return new string(keyStruct);
        }
    }
}
