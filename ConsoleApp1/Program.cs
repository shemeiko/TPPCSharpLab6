using System;
using TPPCLab6;
using MyString = TPPCLab6.String;

class Program
{
    static void Main()
    {
        TestStringClass();
        TestBinaryStringClass();
    }

    static void TestStringClass()
    {
        Console.WriteLine("Testing String class:");

        MyString emptyString = new MyString();
        Console.WriteLine($"Empty string length: {emptyString.Length} (expected 0)");
        MyString literalString = new MyString("Hello");
        Console.WriteLine($"Literal string: {literalString.ToArray()} (expected ['H', 'e', 'l', 'l', 'o'])");
        Console.WriteLine($"Length: {literalString.Length} (expected 5)");

        MyString charString = new MyString('A');
        Console.WriteLine($"Char string: {charString.ToArray()} (expected ['A'])");

        try
        {
            var ch = literalString[10]; // index(10) out of range[0..4]
        }
        catch (IndexOutOfRangeException)
        {
            Console.WriteLine("Indexer throws IndexOutOfRangeException as expected.");
        }

        literalString.Clear();
        Console.WriteLine($"After Clear length: {literalString.Length} (expected 0)");
        Console.WriteLine();
    }

    static void TestBinaryStringClass()
    {
        Console.WriteLine("Testing BinaryString class:");

        BinaryString bs1 = new BinaryString("10102A1");
        Console.WriteLine($"Binary string bs1: {bs1.ToArray()} (expected ['1','0','1','0','0','0','1'])");

        BinaryString bs2 = new BinaryString("00000001");
        bs2.InvertSign();
        Console.WriteLine($"bs2 after InvertSign: {bs2.ToArray()} (expected 11111110)");
        bs2.ConvertIntoTwoComplement();
        Console.WriteLine($"bs2 after converting into two's complement form: {bs2.ToArray()} (expected 000000010)");

        BinaryString bs3 = new BinaryString("00000000");
        bs3.Assign(bs2);
        Console.WriteLine($"bs3 after Assign from bs2: {bs3.ToArray()} (expected same as bs2)");

        BinaryString sum = BinaryString.Sum(new BinaryString("00000001"), new BinaryString("00000010"));
        Console.WriteLine($"Sum of 00000001 + 00000010 = {sum.ToArray()} (expected 00000011)");

        bool equalTest1 = sum.IsEqual(new BinaryString("00000011"));
        Console.WriteLine($"Sum equals 00000011? {equalTest1} (expected True)");

        bool equalTest2 = sum.IsEqual(new BinaryString("00000010"));
        Console.WriteLine($"Sum equals 00000010? {equalTest2} (expected False)");

        BinaryString maxVal = new BinaryString("11111111");
        BinaryString one = new BinaryString("00000001");
        BinaryString overflowSum = BinaryString.Sum(maxVal, one);
        Console.WriteLine($"Sum 11111111 + 00000001 = {overflowSum.ToArray()} (expected 00000000, ignoring overflow)");

        Console.WriteLine();
    }
}