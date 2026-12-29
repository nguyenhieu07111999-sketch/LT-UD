using System.Text;

namespace MiniSupermarket.Shared;

public static class Ean13
{
    private static readonly string[] LeftOdd = ["0001101", "0011001", "0010011", "0111101", "0100011", "0110001", "0101111", "0111011", "0110111", "0001011"];
    private static readonly string[] LeftEven = ["0100111", "0110011", "0011011", "0100001", "0011101", "0111001", "0000101", "0010001", "0001001", "0010111"];
    private static readonly string[] Right = ["1110010", "1100110", "1101100", "1000010", "1011100", "1001110", "1010000", "1000100", "1001000", "1110100"];
    private static readonly string[] Parities = ["LLLLLL", "LLGLGG", "LLGGLG", "LLGGGL", "LGLLGG", "LGGLLG", "LGGGLL", "LGLGLG", "LGLGGL", "LGGLGL"];

    public static string WithCheckDigit(string firstTwelve)
    {
        if (firstTwelve.Length != 12 || firstTwelve.Any(c => c is < '0' or > '9'))
            throw new ArgumentException("Cần đúng 12 chữ số.", nameof(firstTwelve));
        var sum = 0;
        for (var i = 0; i < firstTwelve.Length; i++) sum += (firstTwelve[i] - '0') * (i % 2 == 0 ? 1 : 3);
        return firstTwelve + (10 - sum % 10) % 10;
    }

    public static bool IsValid(string? code) => code is { Length: 13 } && code.All(c => c is >= '0' and <= '9') && WithCheckDigit(code[..12]) == code;

    public static string Encode(string code)
    {
        if (!IsValid(code)) throw new ArgumentException("Mã EAN-13 không hợp lệ.", nameof(code));
        var bits = new StringBuilder(95).Append("101");
        var parity = Parities[code[0] - '0'];
        for (var i = 1; i <= 6; i++) bits.Append(parity[i - 1] == 'L' ? LeftOdd[code[i] - '0'] : LeftEven[code[i] - '0']);
        bits.Append("01010");
        for (var i = 7; i <= 12; i++) bits.Append(Right[code[i] - '0']);
        return bits.Append("101").ToString();
    }
}
