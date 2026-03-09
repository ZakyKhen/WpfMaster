# מסמך דרישות פונקציונלי (PRD) - אקו-סיסטם WPF Master Tutor

מסמך זה מהווה את סמכות התכנון העליונה לבניית המערכת. הוא מפרט את היכולות הטכניות, המבנה הלוגי והערכים הדידקטיים של המערכת.

---

## 1. הגדרת המוצר (Product Definition)
מערכת למידה היברידית ל-WPF המשלבת אפליקציה מלווה (Tutor), שרת לוגיקה מרכזי (Backend) ומרחב עבודה מעשי לתלמיד.

---

## 2. אפליקציית המדריך (Tutor App) - דרישות פונקציונליות

### 2.1 מנוע הלימוד (Lesson Engine)
- **תצוגה:** שימוש ב-`WebView2` להצגת תוכן Markdown/HTML מעוצב.
- **ניווט:** עץ פרקים (Lessons Tree) בצד המסך המציג התקדמות.
- **הזרקת קוד (Code Injector):** כפתורי Copy ייעודיים ל-XAML ו-C# הכוללים הערות תיעוד (XML Comments).

### 2.2 סימולטורים אינטראקטיביים (The Sims)
- **סימולטור Layout:** שינוי פרמטרים של `DockPanel`, `Grid`, `Margin` וראיית השינוי בזמן אמת על רכיבי WPF חיים.
- **סימולטור Binding:** תצוגה ויזואלית של זרימת הנתונים (Flow) בין ה-ViewModel ל-View.
- **סימולטור Debugging:** הדמיה של צעדי דיבאגינג והדפסות לקונסול.

### 2.3 מערכת גלוסרי (Glossary System)
- **פתיחה מהירה:** Flyout נשלף מה-Header.
- **Context Search:** לחיצה ימנית על מושגים בשיעור פותחת "חלון הסבר מהיר" (Mini-Popup).
- **Deep Linking:** כל מושג בגלוסרי מכיל קישור "עבור להדגמה" שמוביל לשיעור ולסימולטור המתאים.

### 2.4 ממשק מורה/אדמין (Teacher Dashboard)
- **ניהול כיתות:** יצירה ושיוך תלמידים לקבוצות/כיתות שונות.
- **ניהול משתמשים:** אפשרות ל**איפוס סיסמה** ידני עבור תלמידים ששכחו, ושינוי תפקידים.
- **ערוצי תקשורת:** שליחת הודעות (WhatsApp/Email) ישירות מהאפליקציה לתלמידים/כיתות.
- **מעקב התקדמות:** זיהוי ויזואלי של קצב ההתקדמות (מי סיים איזה שיעור).
- **ניתוח קשיים:** דוח המציג באילו נושאים (למשל: Data Binding) תלמידים התעכבו הכי הרבה זמן או נכשלו בבדיקות (UT).
- **התראות מוקדמות:** התראה למורה על תלמידים "תקועים" על סמך נתוני זמן אמת.

---

## 3. שרת הלוגיקה (Backend API) - "המוח"

### 3.1 מודל נתונים מורחב (Data Model)
- **טבלת Classes:** `Id`, `ClassName`, `TeacherId`.
- **טבלת Users:** `Id`, `Username`, `PasswordHash`, `ClassId`, `Role` (Admin/Teacher/Student).
- **טבלת Lessons:** `Id`, `Title`, `Chapter`.
- **טבלת DetailedProgress:** `Id`, `UserId`, `LessonId`, `StartTime`, `EndTime`, `Status` (In Progress/Completed), `Attempts` (מספר ניסיונות UT).
- **טבלת Difficulties:** `Id`, `UserId`, `TopicId`, `Description`, `Timestamp`.

### 3.2 ממשק API (Endpoints)
- `POST /api/auth/login`: אימות משתמש (שם משתמש/סיסמה).
- `GET /api/auth/google`: תמיכה בכניסה באמצעות גוגל (OAuth).
- `POST /api/admin/reset-password`: איפוס סיסמה לתלמיד (למורים/אדמינים בלבד).
- `GET /api/teacher/dashboard`: קבלת דוח התקדמות כיתתי (למורים בלבד).
- `POST /api/progress/update`: עדכון סטטוס התקדמות וזמן ביצוע מהאפליקציה של התלמיד.
- `GET /api/analytics/struggling-students`: זיהוי תלמידים שמתקשים בנושאים מסוימים.

---

---

## 4. דרישות לא פונקציונליות (Non-Functional Requirements)

### 4.1 ביצועים ותגובתיות (Performance)
- **זמן תגובה:** הממשק חייב להישאר תגובתי (Responsive) גם בזמן ביצוע קריאות לשרת (שימוש ב-Async/Await).
- **זמן טעינה:** אפליקציית המדריך צריכה לעלות תוך פחות מ-3 שניות.

### 4.2 אבטחה ופרטיות (Security & Privacy)
- **Authentication:** תמיכה בכניסה רגילה (Username/Password) ובכניסה חברתית (SSO - Google, GitHub) להפחתת חיכוך.
- **Repository Privacy:** ה-Backend וקוד המדריך יישמרו ב-Private Repository בלבד.
- **Secrets:** שימוש ב-Environment Variables לניהול מפתחות וחיבורי DB.
- **הצפנת סיסמאות:** שמירת סיסמאות ב-DB תתבצע באמצעות Hashing (למשל BCrypt) ולא כטקסט פשוט.

### 4.3 לוקליזציה ונגישות
- **שפה:** תמיכה מלאה בעברית (RTL) בכל ממשקי המערכת.
- **פונטים:** שימוש בפונטים קריאים ומודרניים (כמו Segoe UI או Heebo).

### 4.4 אסתטיקה ו-UI/UX
- **עיצוב מודרני:** שימוש ב-Styles ו-Templates ליצירת מראה עקבי.
- **Dark Mode:** תמיכה בערכת נושא כהה (Dark Theme) כברירת מחדל או כאופציה.
- **ריווחים:** הקפדה על חוקי Margin/Padding למניעת עומס ויזואלי.

---

## 5. איכות, בדיקות ו-DevOps (QA & Testing)

### 5.1 בדיקות יחידה (Unit Testing - UT)
- **כיסוי לוגיקה:** כל פונקציית חישוב או ולידציה ב-Backend וב-ViewModel חייבת להיבדק ע"י UT.
- **כלים:** שימוש ב-xUnit ומערכת Mocking (כמו Moq) לבדיקת ה-Services בנפרד מה-DB.

### 5.2 בדיקות אינטגרציה (Integration Testing)
- בדיקת "קצה לקצה" (E2E) של זרימת הנתונים מה-WPF, דרך ה-API ועד ל-SQLite.

### 5.3 דיבאגינג וניטור
- **Logging:** הטמעת מערכת רישום לוגים (Serilog או NLog) בשרת לניהול תקלות.
- **Debug Views:** אפשרות להצגת ה-JSON הגולמי העובר בין הלקוח לשרת בתוך אפליקציית המדריך.

---

## 6. תחזוקה והפצה
- **Distribution:** הפצה דרך ClickOnce לעדכונים אוטומטיים (ראו פירוט ב-[תוכנית ההפצה](file:///e:/Tera/CMPTR/WPF/%D7%93%D7%A3%20%D7%93%D7%A8%D7%99%D7%A9%D7%95%D7%AA%20%D7%9C%D7%9E%D7%A9%D7%99%D7%9E%D7%AA%2030%20%D7%90%D7%97%D7%95%D7%96/DOC/distribution_plan.md)).
- **Database Migrations:** ניהול שינויים במבנה ה-DB בצורה מסודרת.
- **Hosting:** שימוש ב-Render או Oracle Cloud Always Free לאחסון ה-Backend.

---

## 7. מסמכי עזר משלימים (Coming Soon)
הפיתוח בפועל יתבסס על מסמכי אפיון עומק שיבוצעו בשלב 0:
- **Database ERD:** פירוט טכני של טבלאות ושדות.
- **API Spec:** הגדרת מבנה ה-JSON וקודי השגיאה.
- **UI/UX Guide:** הגדרת השפה העיצובית והפונטים.

---

## 8. מערכת הודעות (Messaging & Notifications)
- **WhatsApp Integration:** שימוש ב-API (כמו Twilio או GreenAPI) לשליחת התראות על הצלחה או קשיים.
- **Email System:** שליחת סיכומי שיעור ודוחות התקדמות שבועיים למורים.
- **הדק (Triggers):**
  - תלמיד סיים יחידת לימוד -> הודעת "כל הכבוד" (בהתאמה למין המשתמש).
  - תלמיד נתקע (3 ניסיונות כושלים) -> התראה למורה במייל/וואצאפ.
  - יום הולדת לתלמיד -> שליחת הודעת ברכה אוטומטית מותאמת אישית.
  - יום הולדת לתלמיד -> שליחת הודעת ברכה אוטומטית (WhatsApp/Email).

---

## 9. תשתית טכנולוגית (Technical Stack)
- **WPF Shell:** .NET 6/8.
- **Content:** HTML5/CSS3 בתוך WebView2.
- **Server:** ASP.NET Core Web API.
- **Database:** **Supabase (PostgreSQL)** - בחירה מומלצת לאחסון ענני חינמי וקבוע (Persistent).
