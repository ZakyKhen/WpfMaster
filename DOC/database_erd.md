# אפיון בסיס הנתונים (Database ERD & Schema)

מסמך זה מגדיר את מבנה הנתונים המלא של המערכת, כולל טבלאות, שדות וקשרים (Relationships).

---

## 1. תרשים קשרי ישויות (ERD Diagram)

```mermaid
erDiagram
    Role ||--o{ User : "has"
    PhonePrefix ||--o{ User : "used by"
    Class ||--o{ User : "contains students"
    User ||--o{ Class : "managed by teacher"
    User ||--o{ StudentProgress : "tracks"
    User ||--o{ StudentDifficulty : "reports"
    
    User ||--o{ UserNotificationPreference : "defines"
    NotificationProvider ||--o{ UserNotificationPreference : "categorizes"
    User ||--o{ NotificationLog : "receives"
    NotificationProvider ||--o{ NotificationLog : "sent via"
    
    Chapter ||--o{ Lesson : "contains"
    Lesson ||--o{ StudentProgress : "recorded in"
    Lesson ||--o{ StudentDifficulty : "related to"
    
    ErrorType ||--o{ StudentDifficulty : "categorizes"
    Category ||--o{ InventoryItem : "belongs to"

    Role {
        int id PK
        string role_name "Admin, Teacher, Student"
    }

    PhonePrefix {
        int id PK
        string prefix "e.g., 054, 052"
    }

    NotificationProvider {
        int id PK
        string name "Email, WhatsApp, Push"
    }

    UserNotificationPreference {
        int id PK
        int user_id FK "Users.id"
        int provider_id FK "NotificationProviders.id"
        boolean is_enabled
    }

    NotificationLog {
        int id PK
        int recipient_id FK "Users.id"
        int provider_id FK "NotificationProviders.id"
        string message_subject
        string message_body
        datetime sent_at
        string status "Sent, Failed, Read"
    }
    Class {
        int id PK
        string class_name
        int teacher_id FK "Users.id"
    }

    User {
        int id PK
        string username
        string password_hash
        string email
        int phone_prefix_id FK "PhonePrefixes.id"
        string phone_number
        int gender_id FK "Genders.id"
        date birth_date "For birthday greetings"
        string provider "Local, Google, GitHub"
        string provider_id "External user ID"
        int role_id FK "Roles.id"
        int class_id FK "Classes.id (Nullable)"
        datetime created_at
    }

    Gender {
        int id PK
        string gender_name "Male, Female, Other"
    }

    Chapter {
        int id PK
        string chapter_name
        int sort_order
    }

    Lesson {
        int id PK
        string title
        int chapter_id FK "Chapters.id"
        int sort_order
        string description
    }

    StudentProgress {
        int id PK
        int user_id FK "Users.id"
        int lesson_id FK "Lessons.id"
        string status "InProgress, Completed"
        datetime start_time
        datetime last_updated
        int ut_attempts
    }

    ErrorType {
        int id PK
        string type_name "Exception, Logic, UI"
    }

    StudentDifficulty {
        int id PK
        int user_id FK "Users.id"
        int lesson_id FK "Lessons.id"
        int error_type_id FK "ErrorTypes.id"
        string error_message
        datetime timestamp
    }

    Category {
        int id PK
        string category_name
    }

    InventoryItem {
        int id PK
        string name
        int category_id FK "Categories.id"
        decimal price
        int stock
    }
```

---

## 2. פירוט טבלאות ושדות (Table Specs)

### 2.1 טבלת Users (משתמשים)
| שדה | סוג נתונים | תיאור |
| :--- | :--- | :--- |
| `id` | INT (PK) | מזהה ייחודי. |
| `username` | VARCHAR(50) | שם משתמש (Unique). |
| `phone_prefix_id` | INT (FK) | קישור לטבלת קידומות. |
| `phone_number` | VARCHAR(15) | מספר טלפון. |
| `role_id` | INT (FK) | קישור לתפקיד. |

### 2.2 טבלאות עזר (Lookups)
- **PhonePrefixes:** `id`, `prefix` (054, 052...).
- **ErrorTypes:** `id`, `type_name` (Exception, UI Error...).
- **Categories:** `id`, `category_name`.
- **Chapters:** `id`, `chapter_name`, `sort_order`.
- **NotificationProviders:** `id`, `name` (Email, WhatsApp...).
- **Genders:** `id`, `gender_name` (Male, Female...).

### 2.3 מערכת הודעות ועדכונים (Notifications)
- **UserNotificationPreferences:** `user_id`, `provider_id`, `is_enabled`. (האם המשתמש רוצה לקבל הודעות בערוץ זה).
- **NotificationLogs:** `id`, `recipient_id`, `provider_id`, `subject`, `body`, `sent_at`, `status`.
| שדה | סוג נתונים | תיאור |
| :--- | :--- | :--- |
| `user_id` | INT (FK) | התלמיד המבצע. |
| `lesson_id` | INT (FK) | השיעור הנוכחי. |
| `status` | ENUM | `InProgress` או `Completed`. |
| `ut_attempts` | INT | מונה כמה פעמים התלמיד הריץ בדיקות עד שעבר. |

### 2.3 טבלת StudentDifficulties (ניתוח קשיים)
| שדה | סוג נתונים | תיאור |
| :--- | :--- | :--- |
| `error_type` | VARCHAR(100) | האם זו קריסת קוד (Exception) או טעות לוגית? |
| `error_message` | TEXT | תוכן השגיאה/הלוג שנאסף מהאפליקציה. |

---

## 3. הסבר על קשרי הגומלין (Relationships Explanation)

המערכת משתמשת במפתחות זרים (Foreign Keys - FK) כדי לקשר בין ישויות שונות בצורה לוגית ומנורמלת:

### 3.1 יחסי "יחיד לרבים" (One-to-Many / 1:N)
זהו סוג הקשר הנפוץ ביותר במערכת, שבו ישות אחת (טבלת האב) קשורה להרבה ישויות אחרות (טבלת הבן):
- **Role -> User:** תפקיד אחד (כמו "Student") יכול להיות משויך למשתמשים רבים.
- **Class -> User:** כיתה אחת מכילה תלמידים רבים.
- **Teacher (User) -> Class:** מורה אחד יכול לנהל כיתות רבות. קריטי: המורה בעצמו הוא משתמש בטבלת `Users`, והקשר מתבצע דרך ה-`id` שלו.
- **Chapter -> Lesson:** פרק לימודי אחד (כמו "מבוא") מכיל הרבה שיעורים בתוכו.
- **PhonePrefix -> User:** לקידומת אחת (054) יש הרבה משתמשים שמשתמשים בה.

### 3.2 יחסי "מעקב ופעולה" (Action Links)
אלו טבלאות שמקשרות בין משתמשים לבין תוכן הלמידה:
- **StudentProgress:** מקשרת בין `User` לבין `Lesson`. כל שורה בטבלה זו אומרת "התלמיד X נמצא בשלב Y בשיעור Z".
- **StudentDifficulty:** מקשרת בין `User`, `Lesson` ו-`ErrorType`. היא מתעדת ש"לתלמיד X הייתה שגיאה מסוג Y בזמן שלמד את שיעור Z".

---

## 4. אינדקסים ומפתחות
- **Unique Indexes:** על `username` למניעת כפילויות.
- **Foreign Keys:** מבטיחים שלמות נתונים (Data Integrity). לדוגמה: לא ניתן להגדיר תלמיד בכיתה שלא קיימת בטבלת `Classes`.

---

## 5. נתוני התחלה (Initial Seed Data)
עם הקמת מסד הנתונים, יוזנו הנתונים הבאים:
- **Roles:**
  1. `Admin`
  2. `Teacher`
  3. `Student`
- **Initial Admin:**
  - `username`: `zaky`
  - `password`: `adminbzk003` (יישמר כ-Hash ב-DB).
  - `role_id`: 1 (Admin).

---

## 6. שלב המימוש
ה-DB יוקם ב-**Supabase (PostgreSQL)**. הגישה מהשרת תתבצע באמצעות **Entity Framework Core** או **Dapper** (לבחירתנו בהמשך).
