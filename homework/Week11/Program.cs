namespace Captain_Crunch
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(CaptainCrunch("Abc yz", 55));
        }
        //encodes string by moving the the specified number of letters with respect to capitals
        static string CaptainCrunch(string str, int scramble)
        {
            //convert string to array for easy processing
            char[] chars = str.ToCharArray();
            for (int i = 0; i < chars.Length; i++)
            {
                //Don't encode spaces
                if (chars[i] != ' ')
                {
                    //Check for capital or lowercase
                    if (chars[i] < 97)
                    {
                        chars[i] += Convert.ToChar(scramble);
                        //Check if the scramble puts the letter past z and correct
                        if (chars[i] > 90)
                            chars[i] = Convert.ToChar(((Convert.ToInt32(chars[i] - 65)) % 26) + 65);
                    }
                    else
                    {
                        chars[i] += Convert.ToChar(scramble);
                        if (chars[i] > 122)
                            chars[i] = Convert.ToChar(((Convert.ToInt32(chars[i] - 97)) % 26) + 97);
                    }
                }
            }
            //convert array back to string
            return new string(chars);
        }
    }
}
