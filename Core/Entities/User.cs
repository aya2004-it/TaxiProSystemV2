using System;
using TaxiProSystemV2.Core.Enums; // ضروري عشان يشوف الـ Enums اللي فوق

namespace TaxiProSystemV2.Core.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string Password { get; set; }

        // التعديلات المهمة هنا:
        public UserRole Role { get; set; } // كان اسمها UserRole وغيرناها لـ Role لتطابق الـ Repository
        public Gender Gender { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}