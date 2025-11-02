using System;
using System.Text;

namespace TPPCLab6;

public class BinaryString : String
{
    public BinaryString(string input) : base()
    {
        List<char> temp = new List<char>();
        foreach (char c in input)
        {
            if (c == '0' || c == '1')
                temp.Add(c);
            else
                temp.Add('0');
        }
        str = temp.ToArray();
        CalculateBytesInString();
    }

    public void ConvertIntoTwoComplement()
    {
        if (str.Length == 0 || str[0] == '0') return;
        InvertSign();
        AddOne();
    }

    public void InvertSign()
    {
        for (int i = 0; i < str.Length; i++)
        {
            str[i] = (str[i] == '0') ? '1' : '0';
        }
    }

    private void AddOne()
    {
        int carry = 1;
        for (int i = str.Length - 1; i >= 0; i--)
        {
            if (str[i] == '1' && carry == 1)
            {
                str[i] = '0';
                carry = 1;
            }
            else if (carry == 1)
            {
                str[i] = '1';
                carry = 0;
            }
        }
    }

    public void Assign(BinaryString other)
    {
        str = new char[other.Length];
        Array.Copy(other.str, str, other.Length);
        CalculateBytesInString();
    }

    public static BinaryString Sum(BinaryString bs1, BinaryString bs2)
    {
        if (bs1.Length != bs2.Length)
            throw new ArgumentException("Binary strings must be the same length.");

        char[] result = new char[bs1.Length];
        int carry = 0;

        for (int i = bs1.Length - 1; i >= 0; i--)
        {
            int bit1 = bs1.str[i] - '0';
            int bit2 = bs2.str[i] - '0';
            int sum = bit1 + bit2 + carry;

            result[i] = (char)((sum % 2) + '0');
            carry = sum / 2;
        }

        return new BinaryString(new string(result));
    }

    public bool IsEqual(BinaryString other)
    {
        if (this.Length != other.Length)
            return false;

        for (int i = 0; i < this.Length; i++)
        {
            if (this.str[i] != other.str[i])
                return false;
        }
        return true;
    }
}