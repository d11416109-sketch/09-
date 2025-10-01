// 1. 宣告整數變數
int a = 10;
Console.WriteLine(a);

// 2. 宣告浮點數變數
float b = 3.14f;
Console.WriteLine(b);

// 3. 宣告雙精度浮點數
double c = 2.71828;
Console.WriteLine(c);

// 4. 宣告字元變數
char d = 'A';
Console.WriteLine(d);

// 5. 宣告字串變數
string e = "Hello";
Console.WriteLine(e);

// 6. 宣告布林變數
bool f = true;
Console.WriteLine(f);

// 7. 變數可以重新賦值
a = 20;
Console.WriteLine(a);

// 8. 常數宣告
const int g = 100;
Console.WriteLine(g);

// 9. 使用 var 自動型別推斷
var h = 123;
Console.WriteLine(h);

// 10. 變數命名規則（不能以數字開頭）
int myNumber = 5;
Console.WriteLine(myNumber);

// 11. 大小寫敏感
int MyNumber = 6;
Console.WriteLine(MyNumber);

// 12. 多重宣告
int i = 1, j = 2, k = 3;
Console.WriteLine($"{i}, {j}, {k}");

// 13. 資料型別轉換（隱含）
double l = a;
Console.WriteLine(l);

// 14. 資料型別轉換（明確）
int m = (int)c;
Console.WriteLine(m);

// 15. 字串轉整數
int n = int.Parse("123");
Console.WriteLine(n);

// 16. 整數轉字串
string o = a.ToString();
Console.WriteLine(o);

// 17. 字串插值
string p = $"a 的值是 {a}";
Console.WriteLine(p);

// 18. 取得變數型別
Console.WriteLine(a.GetType());

// 19. 使用 decimal 型別
decimal q = 1.23m;
Console.WriteLine(q);

// 20. 使用 long 型別
long r = 1234567890123L;
Console.WriteLine(r);

// 21. 使用 short 型別
short s = 32767;
Console.WriteLine(s);

// 22. 使用 byte 型別
byte t = 255;
Console.WriteLine(t);

// 23. 使用 sbyte 型別
sbyte u = -128;
Console.WriteLine(u);

// 24. 使用 uint 型別
uint v = 4000000000;
Console.WriteLine(v);

// 25. 使用 ulong 型別
ulong w = 12345678901234567890UL;
Console.WriteLine(w);

// 26. 使用 ushort 型別
ushort x = 65535;
Console.WriteLine(x);

// 27. 使用 bool 型別
bool y = false;
Console.WriteLine(y);

// 28. 使用 char 型別
char z = 'Z';
Console.WriteLine(z);

// 29. 字串連接
string str1 = "Hello";
string str2 = "World";
string str3 = str1 + " " + str2;
Console.WriteLine(str3);

// 30. 字串長度
Console.WriteLine(str3.Length);

// 31. 字串轉大寫
Console.WriteLine(str3.ToUpper());

// 32. 字串轉小寫
Console.WriteLine(str3.ToLower());

// 33. 字串包含
Console.WriteLine(str3.Contains("World"));

// 34. 字串取代
Console.WriteLine(str3.Replace("World", "C#"));

// 35. 字串分割
string[] arr = str3.Split(' ');
Console.WriteLine(arr[0]);

// 36. 字串去除空白
string str4 = "  test  ";
Console.WriteLine(str4.Trim());

// 37. 字串格式化
string str5 = string.Format("數字：{0}", 123);
Console.WriteLine(str5);

// 38. 字元轉換為整數
int ascii = (int)d;
Console.WriteLine(ascii);

// 39. 整數轉換為字元
char ch = (char)66;
Console.WriteLine(ch);

// 40. 變數作用域
{
    int inner = 99;
    Console.WriteLine(inner);
}

// 41. 變數未初始化不能使用
// int uninit;
// Console.WriteLine(uninit); // 會編譯錯誤

// 42. 使用 null
string? nullableStr = null;
Console.WriteLine(nullableStr);

// 43. 檢查 null
if (nullableStr == null)
    Console.WriteLine("是 null");

// 44. Nullable 型別
int? nullableInt = null;
Console.WriteLine(nullableInt);

// 45. Nullable 型別有值
nullableInt = 5;
Console.WriteLine(nullableInt);

// 46. 使用 ?? 運算子
int result = nullableInt ?? 0;
Console.WriteLine(result);

// 47. 使用 is 檢查型別
//int (a is int)
    Console.WriteLine("a 是 int");

// 48. 使用 as 轉型
object obj = "abc";
string? str6 = obj as string;
Console.WriteLine(str6);

// 49. 使用 default 關鍵字
int defaultInt = default;
Console.WriteLine(defaultInt);

// 50. 使用 readonly 變數（需在 class 內）
// readonly int readOnlyValue = 10; // 需在 class 欄位宣告

// 51. 使用 enum
enum Color { Red, Green, Blue }
//Color myColor = Color.Green;
//Console.WriteLine(myColor);