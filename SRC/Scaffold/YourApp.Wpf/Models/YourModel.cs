// ╔══════════════════════════════════════════════════════════╗
// ║  YourModel.cs — המודל הראשי של הפרויקט                  ║
// ║  תפקיד: מייצג את הישות המרכזית בפרויקט שלך             ║
// ╚══════════════════════════════════════════════════════════╝

// TODO Unit 1: שנה את שם הקובץ ואת שם המחלקה לפי הפרויקט
// דוגמאות:
//   Book.cs      → מערכת ספרייה
//   Product.cs   → חנות / מלאי
//   Patient.cs   → קליניקה
//   Task.cs      → מנהל משימות
//   Room.cs      → מלון

// TODO Unit 1: הגדר את השדות של המודל שלך
// שאלות מנחות:
//   מה מזהה כל ישות? (Id — חובה)
//   מה השם/כותרת שלה?
//   האם יש סטטוס? (פעיל/לא פעיל)
//   האם יש תאריך?
//   האם יש שדות מספריים? (כמות, מחיר...)

namespace YourApp.Wpf.Models
{
    public class YourModel
    {
        public int    Id     { get; set; }

        // TODO: הוסף שדות לפי הפרויקט שלך
        // דוגמה לפרויקט ספרייה:
        // public string Title     { get; set; } = string.Empty;
        // public string Author    { get; set; } = string.Empty;
        // public bool   IsAvailable { get; set; } = true;
        // public DateTime AddedAt { get; set; } = DateTime.Now;

        public string Name   { get; set; } = string.Empty; // ← שנה שם לפי הפרויקט
        public string Status { get; set; } = "active";     // active / warning / inactive
    }
}
