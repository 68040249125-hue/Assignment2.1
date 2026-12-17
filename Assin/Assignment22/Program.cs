using System;
using System.Globalization;

namespace ShippingAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture =
                CultureInfo.GetCultureInfo("en-US");
            const decimal VatRate = 0.07m;
            const decimal MemberDiscount = 0.10m;
            const decimal DistanceRate = 0.50m;
            const decimal ExpressFee = 50m;

            // TODO 1: รับข้อมูลผู้ส่งและพัสดุ
            Console.Write("Sender name: ");
            string? senderName = Console.ReadLine();
            Console.Write("Weight (kg): ");
            string? weightText = Console.ReadLine();
            Console.Write("Distance (km): ");
            string? distanceText = Console.ReadLine();
            Console.Write("Service (1=Standard, 2=Express): ");
            string? serviceText = Console.ReadLine();
            Console.Write("Member (Y/N): ");
            string? member = Console.ReadLine()?.ToUpper();

            // TODO 2: ตรวจสอบข้อมูล
            if (string.IsNullOrWhiteSpace(senderName) ||
                !decimal.TryParse(weightText, out decimal weight) ||
                !decimal.TryParse(distanceText, out decimal distance) ||
                !int.TryParse(serviceText, out int service) ||
                weight <= 0 || distance <= 0 ||
                (service != 1 && service != 2) ||
                (member != "Y" && member != "N"))
            {
                Console.WriteLine("Invalid input.");
                return;
            }

            // TODO 3: คำนวณค่าจัดส่งพื้นฐาน
            decimal baseFee;
            if (weight <= 1m)
            {
                baseFee = 35m;
            }
            else if (weight <= 5m)
            {
                baseFee = 60m;
            }
            else if (weight <= 10m)
            {
                baseFee = 100m;
            }
            else
            {
                baseFee = 150m;
            }

            // TODO 4: คำนวณค่าระยะทาง
            decimal distanceFee = distance * DistanceRate;

            // TODO 5: คำนวณค่าบริการเพิ่มเติม
            string serviceName = "Standard";
            decimal extraFee = 0m;
            if (service == 2)
            {
                serviceName = "Express";
                extraFee = ExpressFee;
            }

            // TODO 6: คำนวณส่วนลดสมาชิก
            decimal total = baseFee + distanceFee + extraFee;
            decimal discount = 0m;
            if (member == "Y")
            {
                discount = total * MemberDiscount;
            }

            // TODO 7: คำนวณภาษีและยอดสุทธิ
            decimal afterDiscount = total - discount;
            decimal vat = afterDiscount * VatRate;
            decimal netAmount = afterDiscount + vat;

            // TODO 8: แสดงผลลัพธ์
            Console.WriteLine("=== Shipping Summary ===");
            Console.WriteLine($"Sender : {senderName}");
            Console.WriteLine($"Service : {serviceName}");
            Console.WriteLine($"Weight : {weight:N2} kg");
            Console.WriteLine($"Base fee : {baseFee:N2}");
            Console.WriteLine($"Distance fee : {distanceFee:N2}");
            Console.WriteLine($"Extra fee : {extraFee:N2}");
            Console.WriteLine($"Total : {total:N2}");
            Console.WriteLine($"Discount : {discount:N2}");
            Console.WriteLine($"VAT : {vat:N2}");
            Console.WriteLine($"Net amount : {netAmount:N2} Baht");
        }
    }
}
