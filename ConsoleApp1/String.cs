using System;
using System.Text;

namespace TPPCLab6;

public struct Word
{
    public int value;
}

public class String
{
    protected char[] str;
    protected Word bytesInString;

    public char this[int index]
    {
        get
        {
            if (index < 0 || index >= Length)
                throw new IndexOutOfRangeException();
            return str[index];
        }
        set
        {
            if (index < 0 || index >= Length)
                throw new IndexOutOfRangeException();
            str[index] = value;
        }
    }

    public int Length { get { return str.Length; } }
    public int LengthInBytes { get { return bytesInString.value; } }

    public String()
    {
        str = new char[0];
        bytesInString.value = 0;
    }

    public String(string str)
    {
        this.str = str.ToCharArray();
        CalculateBytesInString();
    }

    public String(char ch)
    {
        str = [ch];
        bytesInString.value = 1;
    }

    protected int CalculateBytesInString()
    {
        bytesInString.value = Encoding.UTF8.GetByteCount(str);
        return LengthInBytes;
    }

    public string ToArray()
    {
        StringBuilder sb = new();
        sb.Append("[ ");
        for (int i = 0; i < str.Length; i++)
        {
            sb.Append($"'{str[i]}'");
            if (i + 1 < str.Length) sb.Append(", ");
        }
        sb.Append(" ]");

        return sb.ToString();
    }

    public void Clear() => str = [];
}