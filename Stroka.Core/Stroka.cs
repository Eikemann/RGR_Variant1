namespace Stroka.Core;

public class Stroka
{
    private const string Vowels = "аеёиоуыэюяАЕЁИОУЫЭЮЯ";

    private readonly string _text;

    public Stroka(string text)
    {
        _text = text ?? throw new ArgumentNullException(nameof(text));
    }

    // 1) Сколько раз символ встречается в строке
    public int CountChar(char symbol)
    {
        int count = 0;
        foreach (char c in _text)
            if (c == symbol) count++;
        return count;
    }

    // 2) Делим строку по границе и реверсируем каждую часть
    //    border — индекс последнего символа первой части (с нуля, включительно)
    public string ReverseParts(int border)
    {
        if (border < 0 || border >= _text.Length)
            throw new ArgumentOutOfRangeException(nameof(border));

        string first = _text.Substring(0, border + 1);
        string second = _text.Substring(border + 1);
        return Reverse(first) + Reverse(second);
    }

    // 3) Количество гласных букв
    public int CountVowels()
    {
        int count = 0;
        foreach (char c in _text)
            if (Vowels.Contains(c)) count++;
        return count;
    }

    private static string Reverse(string s)
    {
        char[] arr = s.ToCharArray();
        Array.Reverse(arr);
        return new string(arr);
    }
}