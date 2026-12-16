
using System;
using System.Globalization;

namespace ElectricityAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            // กำหนดรูปแบบตัวเลข
            CultureInfo.CurrentCulture =
                CultureInfo.GetCultureInfo("en-US");

            // กำหนดค่าคงที่
            const decimal VatRate = 0.07m;
            const decimal ServiceFee = 40m;
            const decimal LowRate = 3.50m;
            const decimal MediumRate = 4.20m;
            const decimal HighRate = 4.50m;

            // TODO 1: รับข้อมูลจากผู้ใช้
            Console.Write("Customer name: ");
            string customerName = Console.ReadLine() ?? "";

            Console.Write("Previous meter: ");
            string previousText = Console.ReadLine() ?? "";

            Console.Write("Current meter: ");
            string currentText = Console.ReadLine() ?? "";

            // TODO 2: ตรวจสอบความถูกต้องของข้อมูล
            bool validPrevious = int.TryParse(previousText, out int previousMeter);
            bool validCurrent = int.TryParse(currentText, out int currentMeter);

            if (string.IsNullOrWhiteSpace(customerName) ||
                !validPrevious || !validCurrent ||
                previousMeter < 0 || currentMeter < 0 ||
                currentMeter < previousMeter)
            {
                Console.WriteLine("Invalid input.");
                return;
            }

            // TODO 3: คำนวณจำนวนหน่วยไฟฟ้า
            int unitsUsed = currentMeter - previousMeter;

            // TODO 4: เลือกอัตราค่าไฟ
            decimal ratePerUnit;

            if (unitsUsed <= 150)
            {
                ratePerUnit = LowRate;
            }
            else if (unitsUsed <= 400)
            {
                ratePerUnit = MediumRate;
            }
            else
            {
                ratePerUnit = HighRate;
            }

            // TODO 5: คำนวณค่าไฟและภาษี
            decimal electricity = unitsUsed * ratePerUnit;

            decimal subtotal = electricity + ServiceFee;

            decimal vat = subtotal * VatRate;

            decimal totalPayment = subtotal + vat;

            // TODO 6: แสดงผลลัพธ์
            Console.WriteLine();
            Console.WriteLine("===== Electricity Bill =====");
            Console.WriteLine($"Customer name: {customerName}");
            Console.WriteLine($"Units used: {unitsUsed}");
            Console.WriteLine($"Rate per unit: {ratePerUnit:N2}");
            Console.WriteLine($"Electricity charge: {electricity:N2} Baht");
            Console.WriteLine($"Service fee: {ServiceFee:N2} Baht");
            Console.WriteLine($"Subtotal: {subtotal:N2} Baht");
            Console.WriteLine($"VAT (7%): {vat:N2} Baht");
            Console.WriteLine($"Total payment: {totalPayment:N2} Baht");
        }
    }
}
