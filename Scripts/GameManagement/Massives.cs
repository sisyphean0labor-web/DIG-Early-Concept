using UnityEngine;
using UnityEngine.UI;

public class Massives : MonoBehaviour
{
    // Названия разрядов: [0] = единицы, [1] = K, [2] = M, [3] = B, ...
    private static readonly string[] Suffixes =
    {
        "", "K", "M", "B", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No", "Dc"
    };

    // ---------- Отображение ----------
    public string Texting(int[] massive, string valute_simbol = "")
    {
        if (massive == null || massive.Length == 0)
            return $"0 {valute_simbol}";

        // Ищем старший ненулевой разряд
        int top = massive.Length - 1;
        while (top > 0 && massive[top] == 0) top--;

        // Всё число — ноль
        if (top == 0 && massive[0] == 0)
            return $"0 {valute_simbol}";

        string suffix = Suffixes[Mathf.Min(top, Suffixes.Length - 1)];

        // Формат: [2][3][4] -> "4,3 M valute_simbol"  (только top-разряд и следующий)
        if (top >= 1 && massive[top - 1] != 0)
        {
            int high = massive[top];
            int low  = massive[top - 1];

            // low в 3 цифры, обрезаем хвостовые нули
            string lowStr = low.ToString("D3").TrimEnd('0');
            if (lowStr.Length == 0) lowStr = "0";

            return $"{high},{lowStr} {suffix} {valute_simbol}";
        }

        return $"{massive[top]} {suffix} {valute_simbol}";
    }


    // ---------- Сложение ----------
    // Возвращает новый массив = massive + massive_value.
    public int[] Plus(int[] massive, int[] massive_value)
    {
        if (massive == null) return null;
        if (massive_value == null) return (int[])massive.Clone();

        // Берём длину большего массива, чтобы не потерять старшие разряды
        int len = Mathf.Max(massive.Length, massive_value.Length);
        int[] result = new int[len];

        int carry = 0;
        for (int i = 0; i < len; i++)
        {
            int a = (i < massive.Length) ? massive[i] : 0;
            int b = (i < massive_value.Length) ? massive_value[i] : 0;

            int sum = a + b + carry;
            result[i] = sum % 1000;
            carry = sum / 1000;
        }

        // Перенос за пределы массива теряется — как и раньше
        return result;
    }


    //------- Вычитание ------------------------
    // Возвращает новый массив = massive - massive_value.
    // Если massive_value больше — возвращает null (сигнал «недостаточно»).
    public int[] Minus(int[] massive, int[] massive_value)
    {
        if (massive == null) return null;
        if (massive_value == null) return (int[])massive.Clone();

        if (Compare(massive, massive_value) < 0)
            return null; // недостаточно — сигнал ошибки

        int[] result = (int[])massive.Clone();

        int len = Mathf.Min(result.Length, massive_value.Length);
        int borrow = 0;

        for (int i = 0; i < len; i++)
        {
            int diff = result[i] - massive_value[i] - borrow;
            if (diff < 0)
            {
                diff += 1000;
                borrow = 1;
            }
            else
            {
                borrow = 0;
            }
            result[i] = diff;
        }

        for (int i = len; i < result.Length && borrow > 0; i++)
        {
            int diff = result[i] - borrow;
            if (diff < 0)
            {
                diff += 1000;
                borrow = 1;
            }
            else
            {
                borrow = 0;
            }
            result[i] = diff;
        }

        return result;
    }

    // ---------- Сравнение ----------
    // Возвращает: -1 если a < b, 0 если a == b, 1 если a > b
    public int Compare(int[] a, int[] b)
    {
        if (a == null || b == null) return 0;

        int len = Mathf.Max(a.Length, b.Length);

        // Идём от старшего разряда к младшему
        for (int i = len - 1; i >= 0; i--)
        {
            int av = (i < a.Length) ? a[i] : 0;
            int bv = (i < b.Length) ? b[i] : 0;

            if (av > bv) return 1;
            if (av < bv) return -1;
        }
        return 0;
    }

    // ---------- Вычитание с защитой ----------
    // Если massive_value больше massive — massive обнуляется.
    // Возвращает новый массив = massive - massive_value.
    // Если massive_value больше — возвращает нулевой массив (той же длины).
    public int[] Do_Minus(int[] massive, int[] massive_value)
    {
        if (massive == null) return null;

        if (massive_value == null)
            return (int[])massive.Clone();

        if (Compare(massive, massive_value) < 0)
        {
            int[] zero = new int[massive.Length];
            return zero;
        }

        return Minus(massive, massive_value);
    }


    // Возвращает процент local_value от max_value с точностью до 0.001%
    // Пример: max=1000, local=333 -> 33.300
    public float Percent(int[] max_value, int[] local_value)
    {
        if (max_value == null || local_value == null) return 0f;

        // max_value == 0 — процент не определён
        if (IsZero(max_value)) return 0f;

        // Если local_value >= max_value — 100% (или больше, но обрезаем)
        if (Compare(local_value, max_value) >= 0) return 100f;

        // Считаем local_value * 100000 / max_value целочисленно, по основанию 1000
        // result = local * 100000
        int[] scaled = MultiplyByInt(local_value, 100000);

        // Делим scaled на max_value — получаем тысячные доли процента
        int[] thousandths = Divide(scaled, max_value);

        // Собираем в float: thousandths / 1000f
        // thousandths — массив по основанию 1000, но нам нужны только младшие разряды,
        // т.к. процент не превышает 100000 (100.000%)
        long value = 0;
        long multiplier = 1;
        for (int i = 0; i < thousandths.Length; i++)
        {
            value += (long)thousandths[i] * multiplier;
            multiplier *= 1000;
            if (multiplier > 1_000_000_000L) break; // защита от переполнения
        }

        return value / 1000f;
    }

    // ---------- Вспомогательные ----------

    private bool IsZero(int[] a)
    {
        for (int i = 0; i < a.Length; i++)
            if (a[i] != 0) return false;
        return true;
    }

    // Умножение массива-числа на небольшое целое (до 100000)
    public int[] MultiplyByInt(int[] a, int factor)
    {
        int[] result = new int[a.Length];
        long carry = 0;
        for (int i = 0; i < a.Length; i++)
        {
            long cur = (long)a[i] * factor + carry;
            result[i] = (int)(cur % 1000);
            carry = cur / 1000;
        }
        // Перенос за пределы массива теряется — для процента это ок,
        // т.к. local < max, и результат укладывается в те же разряды
        return result;
    }

    // Деление массива-числа на массив-число (нацело), результат — массив
    public int[] Divide(int[] dividend, int[] divisor)
    {
        int[] quotient = new int[dividend.Length];
        int[] remainder = new int[dividend.Length];

        // Идём от старшего разряда к младшему
        for (int i = dividend.Length - 1; i >= 0; i--)
        {
            // remainder = remainder * 1000 + dividend[i]
            ShiftLeftBase1000(remainder);
            remainder[0] = dividend[i];

            // Подбираем цифру частного 0..999
            int q = 0;
            while (Compare(remainder, divisor) >= 0)
            {
                SubtractInPlace(remainder, divisor);
                q++;
            }
            quotient[i] = q;
        }
        return quotient;
    }

    private void ShiftLeftBase1000(int[] a)
    {
        for (int i = a.Length - 1; i > 0; i--)
            a[i] = a[i - 1];
        a[0] = 0;
    }

    private void SubtractInPlace(int[] a, int[] b)
    {
        int borrow = 0;
        for (int i = 0; i < a.Length; i++)
        {
            int bv = (i < b.Length) ? b[i] : 0;
            int diff = a[i] - bv - borrow;
            if (diff < 0) { diff += 1000; borrow = 1; }
            else borrow = 0;
            a[i] = diff;
        }
    }


    // Умножение массива-числа на float. Дробная часть отбрасывается.
    // Пример: [5] * 2.5f = [12] (12.5 -> 12)
    public int[] MultiplyByFloat(int[] a, float factor)
    {
        if (a == null) return null;

        // Переводим factor в целое с фиксированной точностью 1/1000,
        // чтобы не терять точность на float-погрешностях.
        long factorMilli = (long)System.Math.Round(factor * 1000.0);

        // result = a * factorMilli / 1000
        int[] scaled = MultiplyByLong(a, factorMilli);

        // Делим на 1000 без накопителя (обычное целочисленное деление)
        return DivideByLong(scaled, 1000L);
    }

    // Деление массива-числа на long (нацело, без накопителя)
    private int[] DivideByLong(int[] a, long divisor)
    {
        int[] result = new int[a.Length];
        long remainder = 0;

        for (int i = a.Length - 1; i >= 0; i--)
        {
            long cur = remainder * 1000 + a[i];
            result[i] = (int)(cur / divisor);
            remainder = cur % divisor;
        }

        return result;
    }


    // Обнуление 
    public int[] Nulling(int[] massive)
    {
        int[] zero = new int[massive.Length];
        return zero;
    }


    // Умножение с такоплением
    // Накопитель дробной части (в тысячных долях младшего разряда).
    // Один на всю валюту — сбрасывать не нужно, он «перетекает» между вызовами.
    private long _fractionAccumulator = 0;

    // Возвращает a + factor% от a, с накоплением дробной части между вызовами.
    // factor — целое число процентов (например, 10 = +10%).
    public int[] MultiplyScaling(int[] a, int factor)
    {
        if (a == null) return null;

        // Множитель = (100 + factor)%, в тысячных долях: 100000 + factor*1000
        long multiplier = 100000L + (long)factor * 1000L;

        // a * multiplier (в целых, с запасом по разрядам)
        int[] scaled = MultiplyByLong(a, multiplier);

        // Делим на 100000 с учётом накопленной дроби
        return DivideWithAccumulator(scaled, 100000L);
    }

    // Умножение массива-числа (по основанию 1000) на long
    private int[] MultiplyByLong(int[] a, long factor)
    {
        // Результат той же длины, что a — лишние старшие разряды отбрасываем.
        // Для валюты с фиксированной длиной (Qa) это корректно:
        // переполнение за старший разряд и так не должно происходить.
        int[] result = new int[a.Length];
        long carry = 0;

        for (int i = 0; i < a.Length; i++)
        {
            long cur = (long)a[i] * factor + carry;
            result[i] = (int)(cur % 1000);
            carry = cur / 1000;
        }

        // carry за пределами массива теряется — как и в Plus/Minus.
        return result;
    }

    // Деление массива-числа на long с накоплением остатка между вызовами
    private int[] DivideWithAccumulator(int[] a, long divisor)
    {
        int[] result = new int[a.Length];
        long remainder = 0;

        // Чистое деление, без накопителя
        for (int i = a.Length - 1; i >= 0; i--)
        {
            long cur = remainder * 1000 + a[i];
            result[i] = (int)(cur / divisor);
            remainder = cur % divisor;
        }

        // Добавляем накопленную дробь к младшему разряду
        remainder += _fractionAccumulator;

        // Если дробь накопилась до целой единицы — переносим в младший разряд
        if (remainder >= divisor)
        {
            long carry = remainder / divisor;
            remainder %= divisor;

            // Переносим carry в result[0] с распространением по разрядам
            long c = carry;
            for (int i = 0; i < result.Length && c > 0; i++)
            {
                long sum = result[i] + c;
                result[i] = (int)(sum % 1000);
                c = sum / 1000;
            }
        }

        _fractionAccumulator = remainder;
        return result;
    }



    public bool IsNotZero(int[] a)
    {
        if (a == null) return false;
        for (int i = 0; i < a.Length; i++)
            if (a[i] != 0) return true;
        return false;
    }
}