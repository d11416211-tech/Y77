// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

Console.WriteLine("請輸入身高（公尺）：");
double height = double.Parse(Console.ReadLine());
Console.WriteLine("請輸入體重（公斤）：");
double weight = double.Parse(Console.ReadLine());
double bmi = weight / (height * height);
Console.WriteLine($"您的BMI值為：{bmi:F2}");

// 變數、資料類型、運算子範例與詳細說明

// 1. 變數宣告與資料類型
int age = 25; // int: 整數型態，範例值 25
float temperature = 36.6f; // float: 單精度浮點數，需加 f
string name = "王小明"; // string: 字串型態
bool isAdult = true; // bool: 布林型態，true/false
char grade = 'A'; // char: 字元型態，單一字元

double pi = 3.14159; // double: 雙精度浮點數
long population = 23000000L; // long: 長整數，需加 L

Console.WriteLine($"年齡: {age}, 體溫: {temperature}, 姓名: {name}, 是否成年: {isAdult}, 成績: {grade}");
Console.WriteLine($"圓周率: {pi}, 人口: {population}");

// 2. 運算子範例
int a = 10, b = 3;
int sum = a + b; // 加法運算子
int diff = a - b; // 減法運算子
int prod = a * b; // 乘法運算子
int quot = a / b; // 除法運算子（整數除法）
int mod = a % b; // 取餘數運算子

Console.WriteLine($"a + b = {sum}");
Console.WriteLine($"a - b = {diff}");
Console.WriteLine($"a * b = {prod}");
Console.WriteLine($"a / b = {quot}");
Console.WriteLine($"a % b = {mod}");

// 比較運算子
bool isEqual = (a == b); // 判斷 a 是否等於 b
bool isNotEqual = (a != b); // 判斷 a 是否不等於 b
bool isGreater = (a > b); // 判斷 a 是否大於 b
bool isLess = (a < b); // 判斷 a 是否小於 b

Console.WriteLine($"a == b: {isEqual}");
Console.WriteLine($"a != b: {isNotEqual}");
Console.WriteLine($"a > b: {isGreater}");
Console.WriteLine($"a < b: {isLess}");

// 邏輯運算子
bool logicAnd = (isAdult && (age > 18)); // 且運算子
bool logicOr = (isAdult || (age < 18)); // 或運算子
bool logicNot = !isAdult; // 非運算子

Console.WriteLine($"isAdult && (age > 18): {logicAnd}");
Console.WriteLine($"isAdult || (age < 18): {logicOr}");
Console.WriteLine($"!isAdult: {logicNot}");

// 指派運算子
int number = 5;
number += 2; // 等同 number = number + 2
Console.WriteLine($"number += 2: {number}");

// 運算子優先順序範例
int result = (a + b) * 2; // 括號優先
Console.WriteLine($"(a + b) * 2 = {result}");

// 以上為 C# 變數、資料類型、運算子的範例與詳細說明


const double PI = 3.14159269; // 常數宣告，值不可變更