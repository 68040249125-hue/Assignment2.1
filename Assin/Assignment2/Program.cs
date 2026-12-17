using System;
using System.Globalization;

namespace ElectricityAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture =
                CultureInfo.GetCultureInfo("en-US");
            const decimal VatRate = 0.07m;
            const decimal ServiceFee = 40m;
            const decimal LowRate = 3.50m;
            const decimal MediumRate = 4.20m;
            const decimal HighRate = 4.50m;

            // TODO 1: รับข้อมูลจากผู้ใช้
            Console.Write("Customer name: ");
            string? customerName = Console.ReadLine();
            Console.Write("Previous meter: ");
            string? previousText = Console.ReadLine();
            Console.Write("Current meter: ");
            string? currentText = Console.ReadLine();

            // TODO 2: ตรวจสอบข้อมูล
            if (string.IsNullOrWhiteSpace(customerName) ||
                !int.TryParse(previousText, out int previousMeter) ||
                !int.TryParse(currentText, out int currentMeter) ||
                previousMeter < 0 || currentMeter < 0 ||
                currentMeter < previousMeter)
            {
                Console.WriteLine("Invalid input.");
                return;
            }

            // TODO 3: คำนวณจำนวนหน่วย
            int unitsUsed = currentMeter - previousMeter;
            Console.WriteLine(unitsUsed);
            decimal rate;
            if (unitsUsed <= 150)
            {
                rate = LowRate;
            }
            else if (unitsUsed <= 400)
            {
               rate = MediumRate;
            }
            else
            {
                rate =  HighRate;
            }
            decimal electricityCharge = unitsUsed * rate;
            decimal subtotal = electricityCharge + ServiceFee;
            decimal vat = subtotal * VatRate;
            decimal totalPayment = subtotal + vat;
            Console.WriteLine("=== Electricity Bill ===");
            Console.WriteLine($"Customer : {customerName}");
            Console.WriteLine($"Units used : {unitsUsed}");
            Console.WriteLine($"Rate per unit : {rate:N2}");
            Console.WriteLine($"Electricity : {electricityCharge:N2}");
            Console.WriteLine($"Service fee : {ServiceFee:N2}");
            Console.WriteLine($"Subtotal : {subtotal:N2}");
            Console.WriteLine($"VAT : {vat:N2}");
            Console.WriteLine($"Total payment : {totalPayment:N2} Baht");
        }
    }
}
