# מפרט ממשק ה-API (REST API Specification)

מסמך זה מגדיר את ה"חוזה" הטכני בין אפליקציות ה-WPF (המדריך והתלמיד) לבין השרת המרכזי.

---

## 1. עקרונות עבודה (General Guidelines)
- **Base URL:** `https://wpf-tutor-api.onrender.com/api`
- **Format:** JSON דחוס ומאובטח.
- **Authentication:** שימוש ב-JWT (JSON Web Tokens) או Session מבוסס Supabase.

---

## 2. שירותי אימות (Authentication Services)

### 2.1 התחברות (Login)
- **Endpoint:** `POST /auth/login`
- **Request Body:**
```json
{
  "username": "student_name",
  "password": "secret_password"
}
```
- **Success Response (200 OK):**
```json
{
  "token": "jwt_string...",
  "user": { "id": 1, "username": "student_name", "role": "Student" }
}
```

### 2.2 כניסה חברתית (SSO Login)
- **Endpoint:** `GET /auth/external/{provider}` (גוגל, גיטהאב וכו')
- **Description:** מעביר את המשתמש לדף האימות של הספק ומחזיר טוקן לאחר הצלחה.

---

## 3. שירותי למידה ואנליטיקה (Learning & Analytics)

### 3.1 עדכון התקדמות (Update Progress)
- **Endpoint:** `POST /progress/update`
- **Request Body:**
```json
{
  "lessonId": 101,
  "status": "Completed",
  "attempts": 3,
  "durationSeconds": 450
}
```

### 3.2 דיווח קשיים (Report Difficulty)
- **Endpoint:** `POST /analytics/report-error`
- **Request Body:**
```json
{
  "lessonId": 101,
  "errorType": "Exception",
  "message": "Index was out of range...",
  "stackTrace": "..."
}
```

---

## 4. שירותי מורה (Teacher Services)

### 4.1 דשבורד כיתתי (Classroom Overview)
- **Endpoint:** `GET /teacher/dashboard/{classId}`
- **Response Body:** רשימת תלמידים, סטטוס התקדמות אחרון, וממוצע ניסיונות לשיעור.

### 4.2 איפוס סיסמה (Admin Password Reset)
- **Endpoint:** `POST /admin/users/{id}/reset-password`
- **Request Body:** `{ "newPassword": "temporary_password" }`

---

## 5. שירותי נתונים לתלמיד (Data/CRUD Lab)

### 5.1 ניהול מלאי (Inventory Management)
- **Endpoints:**
  - `GET /inventory` - קבלת כל הפריטים.
  - `POST /inventory` - הוספת פריט חדש.
  - `PUT /inventory/{id}` - עדכון פריט.
  - `DELETE /inventory/{id}` - מחיקה.

---

## 6. טיפול בשגיאות (Error Handling)
כל שגיאה תחזור בפורמט עקבי:
```json
{
  "error": "Error description",
  "code": "ERROR_CODE_X",
  "timestamp": "2026-02-23T..."
}
```
| קוד | תיאור |
| :--- | :--- |
| 401 | Unauthorized (טוקן לא תקין או פג תוקף). |
| 403 | Forbidden (מנסה לגשת למידע של תלמיד אחר או דף מורה). |
| 400 | Bad Request (ולידציה נכשלה בשרת). |
