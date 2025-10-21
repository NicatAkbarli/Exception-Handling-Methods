using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace NewTask
{
    public class Programm
    {
        // İstifadəçidən neçə nəfərlik rezervasiya istədiyini soruş. 
        // Əgər 0 və ya mənfi ədəd daxil edilərsə -Exception: "Rezervasiya sayı düzgün deyil!"
        // Əgər 10 nəfərdən çox daxil edilərsə -Exception: "Bir rezervasiyada maksimum 10 nəfər iştirak edə bilər!"
        // Əks halda - “Rezervasiya qəbul edildi.”
        // finally: “Sistem bağlandı.
        // static void Main()
        // {
        //     Console.WriteLine("Nece neferlik rezervasiya etmek isteyirsiniz?");
        //     int rez = Convert.ToInt32(Console.ReadLine());

        //     try
        //     {
        //         RezCheck(rez);
        //     }
        //     catch (System.Exception ex)
        //     {
        //         Console.WriteLine(ex.Message);
        //     }
        //     finally
        //     {
        //         Console.WriteLine("Sistem bağlandı.");
        //     }

        // }

        // static void RezCheck(int rez)
        // {
        //     if (rez < 0 || rez == 0)
        //     {
        //         throw new Exception("Rezervasiya sayı düzgün deyil!");
        //     }
        //     else if (rez > 10)
        //     {
        //         throw new Exception("Bir rezervasiyada maksimum 10 nəfər iştirak edə bilər!");
        //     }
        //     else
        //     {
        //         Console.WriteLine("Rezervasiya qebul edildi");
        //     }
        // }



        // İstifadəçidən barkod nömrəsi daxil etməsini istəyin (12 rəqəmli).
        //Əgər daxil edilən barkodda hərf varsa - Exception: "Barkod yalnız rəqəmlərdən ibarət olmalıdır!"
        // Əgər uzunluğu 12 deyilsə - Exception: "Barkod 12 rəqəm olmalıdır!"
        // Əks halda - “Barkod qəbul edildi, məhsul sistemə əlavə olundu.”
        // finally: “Barkod yoxlaması başa çatdı.”

        // static void Main()
        // {
        //     Console.Write("12 rəqəmli barkodu daxil edin: ");
        //     string checkBarcode = Console.ReadLine();

        //     try
        //     {
        //         BarcodeCheck(checkBarcode);
        //         Console.WriteLine("Barkod düzgün formatdadır ✅");
        //     }
        //     catch (Exception ex)
        //     {
        //         Console.WriteLine(ex.Message);
        //     }
        // }

        // static void BarcodeCheck(string barcode)
        // {
        //     if (barcode.Length != 12)
        //     {
        //         throw new Exception("Barkod 12 rəqəm olmalıdır!");
        //     }
        //     else if (!long.TryParse(barcode, out _)) 
        //     {
        //         throw new FormatException("Format düzgün deyil!");
        //     }else
        //     {
        //         Console.WriteLine("Barkod qəbul edildi, məhsul sistemə əlavə olundu.");
        //     }
        // }




        //  Şəxsiyyət vəsiqəsinin seriyasını və nömrəsini istəyin (məsələn, AZE12345678).
        // Əgər seriya AZE ilə başlamırsa - Exception: "Seriya AZE ilə başlamalıdır!"
        // Əgər nömrə hissəsi 8 rəqəmdən azdırsa və ya hərf daxildirsə - Exception: "Nömrə düzgün daxil edilməyib!"
        // Əks halda - “Şəxsiyyət vəsiqəsi qəbul edildi.”
        // finally: “Sənəd yoxlaması tamamlandı.”


        // static void Main()
        // {
        //     try
        //     {
        //         Console.Write("Şəxsiyyət vəsiqəsini daxil edin: ");
        //         string id = Console.ReadLine();

        //         CheckIdCard(id);

        //         Console.WriteLine("Şəxsiyyət vəsiqəsi qəbul edildi ✅");
        //     }
        //     catch (Exception ex)
        //     {
        //         Console.WriteLine(ex.Message);
        //     }
        //     finally
        //     {
        //         Console.WriteLine("Sənəd yoxlaması tamamlandı.");
        //     }
        // }

        // static void CheckIdCard(string id)
        // {
        //     if (!id.StartsWith("AZE"))
        //     {
        //         throw new Exception("Seriya AZE ilə başlamalıdır!");
        //     }

        //     string numberPart = id.Substring(3); 

        //     if (numberPart.Length != 8 || !long.TryParse(numberPart, out _))
        //     {
        //         throw new Exception("Nömrə düzgün daxil edilməyib!");
        //     }
        // }



        // İstifadəçidən imtahan nəticəsini daxil etməsini istə (0-100 arası).
        // Əgər ədədi daxil etməzsə - FormatException
        // Əgər daxil edilən bal 0-dan az və ya 100-dən çoxdursa - Exception: "Bal düzgün aralıqda deyil!"
        // Əgər hər şey qaydasındadırsa:90-100: “Əla”
        // 70-89: “Yaxşı”
        // 50-69: “Kafi”
        // <50: “Kəsildiniz”
        // finally: “Qiymətləndirmə bitdi.”


        //     static void Main()
        // {
        //     Console.Write("İmtahan nəticəsini daxil et (0-100 arası): ");
        //     string input = Console.ReadLine();

        //     try
        //     {
        //         int score = Convert.ToInt32(input); // hərf yazılsa FormatException atacaq
        //         ScoreCheck(score);
        //     }
        //     catch (FormatException)
        //     {
        //         Console.WriteLine("Format düzgün deyil! Ədəd daxil edin.");
        //     }
        //     catch (Exception ex)
        //     {
        //         Console.WriteLine(ex.Message);
        //     }
        //     finally
        //     {
        //         Console.WriteLine("Qiymətləndirmə bitdi.");
        //     }
        // }

        // static void ScoreCheck(int score)
        // {
        //     if (score < 0 || score > 100)
        //     {
        //         throw new Exception("Bal düzgün araliqda deyil!");
        //     }
        //     else if (score >= 90)
        //     {
        //         Console.WriteLine("Ela ");
        //     }
        //     else if (score >= 70)
        //     {
        //         Console.WriteLine("Yaxsi ");
        //     }
        //     else if (score >= 50)
        //     {
        //         Console.WriteLine("Kafi ");
        //     }
        //     else
        //     {
        //         Console.WriteLine("Kəsildiniz ");
        //     }
        // }



        /////string[] validUsers = { "admin", "user1", "guest" }
        // string[] validPasswords = { "Admin123", "User123", "Guest123" }
        // İstifadəçidən istifadəçi adı və şifrə istəyin.
        // Əgər istifadəçi adı və ya şifrə uyğun deyilsə - Exception: "İstifadəçi adı və ya şifrə yalnışdır!"
        // Əks halda - “Giriş uğurludur, Xoş gəlmisiniz [istifadəçi adı]!”
        // finally: “Giriş sistemi bağlandı.”

        // static void Main()
        // {
        //     string[] validUsers = { "admin", "user1", "guest" };
        //     string[] validPasswords = { "Admin123", "User123", "Guest123" };

        //     Console.Write("İstifadəçi adını daxil edin: ");
        //     string username = Console.ReadLine();

        //     Console.Write("Şifrəni daxil edin: ");
        //     string password = Console.ReadLine();

        //     try
        //     {
        //         LoginCheck(username, password, validUsers, validPasswords);
        //     }
        //     catch (Exception ex)
        //     {
        //         Console.WriteLine(ex.Message);
        //     }
        //     finally
        //     {
        //         Console.WriteLine("Giriş sistemi bağlandı.");
        //     }
        // }

        // static void LoginCheck(string username, string password, string[] users, string[] passwords)
        // {
        //     bool isValid = false;

        //     for (int i = 0; i < users.Length; i++)
        //     {
        //         if (username == users[i] && password == passwords[i])
        //         {
        //             isValid = true;
        //             break;
        //         }
        //     }

        //     if (!isValid)
        //     {
        //         throw new Exception("İstifadəçi adı və ya şifrə yalnışdır!");
        //     }
        //     else
        //     {
        //         Console.WriteLine($"Giriş uğurludur, Xoş gəlmisiniz {username}! ");
        //     }
        // }
    }
}
