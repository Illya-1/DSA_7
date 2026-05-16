namespace DSA_7;

public class Generator
{
    public static string GenKey()
    {
        return GenString(20);
    }

    public static string GenValue()
    {
        return GenString(200);
    }

    private static string GenString(int length)
    {
        int strLen = Random.Shared.Next(5, length + 1);
        
        char[] resultChars = new char[strLen];
        
        for (int i = 0; i < strLen; i++)
        {
            resultChars[i] = (char) Random.Shared.Next(48, 123);
        }
        
        return new string(resultChars);
    }
}