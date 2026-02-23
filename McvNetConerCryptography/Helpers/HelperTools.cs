namespace McvNetConerCryptography.Helpers
{
    public class HelperTools
    {
        public static string GenerateSalt()
        {
            var r = new Random();
            string slt = "";
            for (int i = 0; i < 10; i++)
            {
                char c = (char)r.Next(33, 126);
                slt += c;
            }
            return slt;
        }

        public static bool CompareArrys(byte[] a, byte[] b)
        {
            bool iguales = true;
            if (a.Length != b.Length)
            {
                iguales = false;
            }
            else
            {
                for (int i = 0; i < a.Length; i++)
                {
                    if (a[i] != b[i])
                    {
                        iguales = false;
                        break;
                    }
                }
            }
            return iguales;
        }
    }
}
