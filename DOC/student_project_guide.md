# 🎓 מדריך פרויקט הגמר — WPF Masterclass
### מדריך מלא ומפורט לתלמיד

---

> **ברוך הבא לפרויקט הגמר שלך!**
> המסמך הזה הוא המפה שלך — הוא מסביר בדיוק מה לעשות, איך לעשות, ולמה כל דרישה חשובה.
> קרא אותו מהתחלה, חזור אליו בכל פרק, והוא ילווה אותך עד לתוצר הסופי.

---

## 📌 חלק א' — מבוא ומטרת הפרויקט

### מה הפרויקט הזה?
פרויקט הגמר הוא אפליקציית Desktop אמיתית שתבנה ב-Windows — אפליקציה שאפשר להתקין על מחשב, לפתוח אותה ולהשתמש בה ממש כמו כל תוכנה שאתה מכיר.

הפרויקט **מתגלגל** — בכל פרק בקורס תוסיף לו שכבה חדשה. בסוף הקורס תהיה לך אפליקציה שלמה, מוכנה להפצה, שתוכל לשים בתיק העבודות (Portfolio) שלך.

### מה תלמד דרך הפרויקט?
| טכנולוגיה | מה זה אומר בפועל |
|-----------|----------------|
| **WPF** | הטכנולוגיה לבניית ממשקי Windows מודרניים |
| **.NET 9** | הפלטפורמה של Microsoft לפיתוח C# |
| **XAML** | השפה לתיאור המסכים — כמו HTML אבל ל-Windows |
| **MVVM** | דרך ארגון מקצועית להפרדת לוגיקה מעיצוב |
| **Data Binding** | חיבור אוטומטי בין הנתונים למסך |
| **SQLite** | מסד נתונים מקומי שנשמר בקובץ אחד |
| **ADO.NET** | הדרך של C# לדבר עם מסד הנתונים |

### מה תביא בסוף?
אפליקציה מלאה עם:
- מסך כניסה והרשמה עם ולידציה
- Dashboard אישי עם ברכה דינמית
- ניהול נתונים מלא (CRUD)
- מסך אדמין לניהול משתמשים
- עיצוב מודרני עם Dark Mode
- מסד נתונים SQLite פעיל
- דף דמו Data Binding אינטראקטיבי (TwoWay / OneWay / OneTime / OneWayToSource)
- ולידציה מתקדמת בהרשמה: גבול צבעוני, אינדיקטור חוזק סיסמה, hint text

---

## 🎯 חלק ב' — בחירת הפרויקט שלך

לפניך 20 אפשרויות פרויקט. **בחר אחת** — את הפרויקט שהכי מעניין אותך, כי תעבוד עליו לאורך כל הקורס.

---

### קטגוריה א' — פרויקטים עסקיים/מקצועיים

---

#### 1. 🏪 מערכת ניהול חנות — `StoreManager.Wpf`
**תיאור:** אפליקציה לניהול מלאי ומכירות בחנות קטנה. המנהל רואה כמה יש ממכל מוצר, מוסיף מוצרים חדשים ומעדכן כמויות. הקופאי רושם מכירות.

**מסכים:**
1. דף פתיחה — לוגו החנות + כפתורי כניסה/רישום
2. כניסה / הרשמה — עם ולידציה מלאה
3. Dashboard — סיכום יומי (כמה נמכר, כמה נשאר במלאי)
4. ניהול מוצרים — טבלה עם CRUD מלא + חיפוש לפי שם/קטגוריה
5. ניהול קטגוריות — הוספה/עריכה/מחיקה
6. AdminDashboard — ניהול משתמשים + הרשאות

**דגשים טכניים:**
- `IValueConverter` — כמות מלאי → צבע (אדום = אזל, כתום = נמוך, ירוק = תקין)
- `TwoWay Binding` — שדה מחיר שמתעדכן בשני הכיוונים
- `IValueConverter` — מחיר מספרי → פורמט "₪ 99.90"
- `ObservableCollection<Product>` לרשימת המוצרים
- ולידציה — מחיר ≥ 0, כמות שלמה וחיובית

---

#### 2. 📚 מערכת ניהול ספרייה — `LibraryApp.Wpf`
**תיאור:** אפליקציה לניהול השאלת ספרים. הספרן רואה אילו ספרים פנויים ואיזה מושאלים, ומנהל את חברי הספרייה.

**מסכים:**
1. דף פתיחה — לוגו + כניסה/רישום
2. כניסה / הרשמה
3. קטלוג ספרים — רשת ספרים עם סטטוס זמינות
4. ניהול השאלות — רשימת השאלות פעילות + תאריכי החזרה
5. פרופיל חבר — היסטוריית השאלות
6. AdminDashboard — ניהול ספרים + חברים + הרשאות

**דגשים טכניים:**
- `IValueConverter` — סטטוס ספר → אייקון (✅ זמין / 📖 מושאל / 🔒 אבד)
- `IValueConverter` — ימים לפני החזרה → צבע (ירוק/כתום/אדום לפיגור)
- `OneWay Binding` לתצוגת קטלוג
- `WrapPanel` לרשת הספרים
- חיפוש לפי שם/מחבר/ז'אנר

---

#### 3. 🏋️ מערכת ניהול מכון כושר — `GymManager.Wpf`
**תיאור:** אפליקציה לניהול חברי מכון כושר, מנויים ושיעורים. המאמן רואה מי הגיע, המנהל מנהל חיובים.

**מסכים:**
1. דף פתיחה — Dark Mode עם לוגו ספורטיבי
2. כניסה / הרשמה
3. פרופיל חבר — פרטים אישיים + יעדים + סטטוס מנוי
4. ניהול מנויים — טבלת חברים + סטטוס תשלום
5. לוח שיעורים שבועי — Grid שבועי עם שיעורים
6. AdminDashboard — ניהול משתמשים + תשלומים

**דגשים טכניים:**
- `IValueConverter` — תאריך פקיעת מנוי → צבע (ירוק/כתום/אדום)
- `IValueConverter` — ימים לסיום מנוי → "נותרו X ימים"
- Dark Mode כברירת מחדל
- `TwoWay Binding` לעריכת יעדי הכושר
- ולידציה — תאריך פקיעה בעתיד

---

#### 4. 🏨 מערכת הזמנות מלון — `HotelBooking.Wpf`
**תיאור:** אפליקציה לניהול חדרים ואורחים. הקבלן רואה את מפת החדרים, מוסיף הזמנות ומנהל צ'ק-אין/צ'ק-אאוט.

**מסכים:**
1. דף פתיחה — נושא יוקרתי
2. כניסה / הרשמה
3. מפת חדרים — Grid ויזואלי של כל חדרי המלון
4. הוספת הזמנה — טופס עם ולידציה על תאריכים
5. פרופיל אורח — היסטוריית שהות + חיובים
6. AdminDashboard — ניהול חדרים + תעריפים + משתמשים

**דגשים טכניים:**
- `IValueConverter` — סטטוס חדר → צבע (ירוק=פנוי / אדום=תפוס / כתום=בניקיון)
- `IValueConverter` — מחיר ללילה × מספר לילות → סה"כ בזמן אמת
- `Grid` מורכב עם גדלים קבועים לכל חדר
- ולידציה — צ'ק-אאוט > צ'ק-אין, לא להזמין חדר תפוס

---

#### 5. 🏥 ניהול קליניקה רפואית — `ClinicManager.Wpf`
**תיאור:** אפליקציה לניהול תורים, מטופלים ורופאים בקליניקה פרטית.

**מסכים:**
1. דף פתיחה — לוגו מקצועי ורגוע
2. כניסה / הרשמה (רופא / פקידה / Admin)
3. יומן תורים — לוח שבועי עם תורים
4. רישום מטופל — טופס מלא עם ולידציה
5. היסטוריית ביקורים — רשימה עם פרטי ביקור
6. AdminDashboard — ניהול רופאים + מטופלים

**דגשים טכניים:**
- `IValueConverter` — ת"ז → בדיקת תקינות (9 ספרות)
- `IValueConverter` — תאריך לידה → גיל מחושב
- `TwoWay Binding` לשדות הטופס
- ולידציה — תאריך ביקור עתידי, ת"ז תקינה

---

#### 6. 🏫 מערכת ניהול כיתה — `ClassManager.Wpf`
**תיאור:** אפליקציה לניהול ציונים, נוכחות ומשימות בית ספריות.

**מסכים:**
1. דף פתיחה
2. כניסה / הרשמה (תלמיד / מורה / מנהל)
3. ציוני כיתה — טבלת תלמידים + ציונים לפי מקצוע
4. הזנת ציונים — טופס הוספה/עריכה
5. פרופיל תלמיד — ממוצע + גרף התקדמות
6. AdminDashboard — ניהול כיתות + מורים

**דגשים טכניים:**
- `IValueConverter` — ציון מספרי → אות (90-100=A, 80-89=B...)
- `IValueConverter` — ממוצע → צבע (אדום מתחת ל-60, ירוק מעל 80)
- `ObservableCollection` לרשימת התלמידים
- חישוב ממוצע אוטומטי ב-`TwoWay Binding`

---

#### 7. 🚗 מערכת ניהול מוסך — `GarageManager.Wpf`
**תיאור:** אפליקציה לניהול תיקוני רכבים, לקוחות וחלפים.

**מסכים:**
1. דף פתיחה
2. כניסה / הרשמה
3. רשימת רכבים בטיפול — סטטוס כל תיקון
4. פרטי תיקון — חלקים + שעות עבודה + עלות
5. היסטוריית לקוח — רכבים + תיקונים קודמים
6. AdminDashboard — ניהול מחירי שירות + עובדים

**דגשים טכניים:**
- `IValueConverter` — סטטוס תיקון → אייקון + צבע
- חישוב עלות אוטומטי: חלקים + שעות × תעריף
- ולידציה — מספר לוחית רישוי (פורמט ישראלי)
- `ObservableCollection<RepairPart>` לרשימת החלקים

---

#### 8. 📦 מנהל משימות לצוות — `TaskFlow.Wpf`
**תיאור:** אפליקציה לניהול פרויקטים בסגנון Kanban — עמודות "לביצוע", "בתהליך", "הושלם".

**מסכים:**
1. דף פתיחה — מודרני ונקי
2. כניסה / הרשמה
3. לוח Kanban — 3 עמודות עם גרירת משימות
4. יצירת משימה — שם, תיאור, שיוך, עדיפות, תאריך יעד
5. פרופיל חבר צוות — משימות פתוחות + הושלמו
6. AdminDashboard — ניהול פרויקטים + חברי צוות

**דגשים טכניים:**
- `IValueConverter` — עדיפות → צבע (🔴 גבוה / 🟡 בינוני / 🟢 נמוך)
- `IValueConverter` — ימים ליעד → "פג תוקף!" / "X ימים נותרו"
- `WrapPanel` לכרטיסיות Kanban
- `TwoWay Binding` לסטטוס המשימה

---

#### 9. 🍽️ מערכת הזמנות מסעדה — `RestaurantOrder.Wpf`
**תיאור:** אפליקציה לניהול שולחנות, הזמנות ותפריט.

**מסכים:**
1. דף פתיחה — נושא כהה ויוקרתי
2. כניסה / הרשמה (מלצר / מנהל)
3. מפת שולחנות — Grid ויזואלי
4. הזמנה פעילה — פריטים מהתפריט + סכום
5. ניהול תפריט — CRUD לפריטי תפריט
6. AdminDashboard — דוחות הכנסות יומיים

**דגשים טכניים:**
- `IValueConverter` — סטטוס שולחן → צבע (ירוק=פנוי / אדום=תפוס / כתום=ממתין לחשבון)
- חישוב סכום הזמנה בזמן אמת
- Dark Mode מובנה כברירת מחדל
- `Grid` מורכב עם תאים בגדלים אחידים

---

#### 10. 🏠 מערכת ניהול נכסים — `RealEstate.Wpf`
**תיאור:** אפליקציה לניהול נכסים להשכרה, שוכרים ותשלומים חודשיים.

**מסכים:**
1. דף פתיחה — עיצוב נדל"ני מקצועי
2. כניסה / הרשמה (בעל נכס / מנהל)
3. רשימת נכסים — עם סטטוס תפוסה
4. פרופיל שוכר — פרטים + חוזה + תשלומים
5. מעקב תשלומים — חודש/חודשיים/שנה
6. AdminDashboard — ניהול בעלי נכסים + שוכרים

**דגשים טכניים:**
- `IValueConverter` — סטטוס תשלום → צבע (שולם ✅ / פיגור ⚠️ / חוב 🔴)
- `IValueConverter` — אחוז תפוסה → Progress Bar
- ולידציה — תאריך סיום חוזה > תאריך התחלה
- חיפוש לפי עיר / מחיר / מצב

---

### קטגוריה ב' — פרויקטים לפי תחומי עניין (כיתה י')

---

#### 11. 🎮 מעקב משחקי וידאו — `GameLibrary.Wpf`
**תיאור:** אפליקציה לניהול ספריית המשחקים האישית — מה שיחקת, מה בתור, כמה שעות.

**מסכים:**
1. דף פתיחה — Dark Mode + גרפיקת גיימינג
2. כניסה / הרשמה
3. ספריית המשחקים — רשת כרטיסיות לפי פלטפורמה
4. פרופיל משחק — ציון + סטטוס + שעות + הערות
5. סטטיסטיקות — שעות לפי ז'אנר / פלטפורמה
6. AdminDashboard — ניהול קטלוג ציבורי

**דגשים טכניים:**
- `IValueConverter` — ציון מספרי (1-10) → כוכבים ⭐⭐⭐
- `IValueConverter` — סטטוס → אייקון (🎮 שיחקתי / ⏳ בתור / 💤 הפסקה)
- `WrapPanel` לרשת הכרטיסיות
- Dark Mode חובה — אסתטיקת גיימינג
- חיפוש וסינון לפי ז'אנר / פלטפורמה

---

#### 12. 🎵 מנהל פלייליסטים — `MusicManager.Wpf`
**תיאור:** אפליקציה לניהול שירים ופלייליסטים בסגנון Spotify.

**מסכים:**
1. דף פתיחה — Dark Mode + גלי מוזיקה
2. כניסה / הרשמה
3. הספרייה שלי — שירים/אמנים/אלבומים
4. עריכת פלייליסט — גרירה ושחרור, שינוי סדר
5. חיפוש מתקדם — לפי שם/אמן/אלבום
6. AdminDashboard — ניהול קטלוג ציבורי

**דגשים טכניים:**
- `IValueConverter` — אורך בשניות → `mm:ss`
- `ObservableCollection<Song>` לניהול רשימת שיר בפלייליסט
- `TwoWay Binding` לשם הפלייליסט הנערך
- ולידציה — אין כפילויות באותו פלייליסט
- Dark Mode + אנימציית Hover על שירים

---

#### 13. ⚽ מעקב ליגת כדורגל — `FootballLeague.Wpf`
**תיאור:** אפליקציה לניהול ליגת כדורגל עם טבלת דירוג חיה.

**מסכים:**
1. דף פתיחה — לוגו ליגה + צבעי הקבוצות
2. כניסה / הרשמה
3. טבלת דירוג — מתעדכנת אחרי הזנת תוצאות
4. הזנת תוצאות — טופס עם ולידציה
5. פרופיל קבוצה — שחקנים + תוצאות + גרף
6. AdminDashboard — ניהול קבוצות + עונות

**דגשים טכניים:**
- `IValueConverter` — עמדה בטבלה → צבע (ירוק=עלייה / אדום=ירידה)
- חישוב נקודות + הפרש שערים בזמן אמת
- `ObservableCollection` לטבלה הממוינת
- ולידציה — תוצאה לא שלילית

---

#### 14. 📱 מנהל רשתות חברתיות — `SocialTracker.Wpf`
**תיאור:** לוח בקרה אישי למעקב אחרי חשבונות, פוסטים ויעדי צמיחה.

**מסכים:**
1. דף פתיחה — מודרני ומלא צבע
2. כניסה / הרשמה
3. Dashboard — סיכום שבועי לכל פלטפורמה
4. יומן פוסטים — מה פרסמתי ומתי
5. יעדי צמיחה — הגדרת יעדים + Progress Bar
6. AdminDashboard — ניהול מספר חשבונות

**דגשים טכניים:**
- `IValueConverter` — אחוז השגת יעד → Progress Bar + צבע
- `IValueConverter` — פלטפורמה → אייקון (📸 Instagram / 🐦 X / ▶️ YouTube)
- ולידציה — תאריך פרסום לא בעתיד הרחוק
- `OneTime Binding` לסטטיסטיקות היסטוריות

---

#### 15. 🎬 מנהל סרטים וסדרות — `WatchList.Wpf`
**תיאור:** אפליקציה אישית לניהול "רוצה לראות", "ראיתי" ודירוגים.

**מסכים:**
1. דף פתיחה — נושא קינמטי כהה
2. כניסה / הרשמה
3. ספריית הצפייה — כרטיסיות לפי סטטוס
4. פרופיל פריט — ז'אנר + שנה + דירוג + סיכום
5. סטטיסטיקות — שעות צפייה, ז'אנרים מועדפים
6. AdminDashboard — ניהול קטלוג ציבורי

**דגשים טכניים:**
- `IValueConverter` — ציון 1-10 → כוכבים + צבע
- `IValueConverter` — סטטוס → אייקון (✅ / ⏳ / 🔖)
- `WrapPanel` לרשת הכרטיסיות
- חיפוש לפי ז'אנר / שנה / דירוג
- Dark Mode + עיצוב קינמטי

---

#### 16. 💪 מעקב אחר אימונים — `FitnessLog.Wpf`
**תיאור:** אפליקציה לתיעוד אימונים, תרגילים ומעקב התקדמות.

**מסכים:**
1. דף פתיחה — Dark Mode ספורטיבי
2. כניסה / הרשמה
3. יומן אימונים שבועי — לוח עם ימי שבוע
4. הוספת אימון — רשימת תרגילים + סטים + חזרות
5. גרף התקדמות — לפי תרגיל לאורך זמן
6. AdminDashboard — ניהול קטלוג תרגילים

**דגשים טכניים:**
- `IValueConverter` — עצימות → צבע (כחול=קל / כתום=בינוני / אדום=קשה)
- חישוב קלוריות בזמן הזנה
- `ObservableCollection<Exercise>` לתרגילי האימון
- ולידציה — ערכים חיוביים בלבד (משקל, חזרות)

---

#### 17. 📖 מנהל ספרים — `BookShelf.Wpf`
**תיאור:** אפליקציה לניהול ספרים שקראת, קוראת ורוצה לקרוא + ציטוטים מועדפים.

**מסכים:**
1. דף פתיחה — חמים ומזמין
2. כניסה / הרשמה
3. מדף הספרים — כרטיסיות לפי סטטוס
4. פרופיל ספר — ציטוטים + דירוג + הערות
5. סטטיסטיקות קריאה — ספרים לפי שנה/ז'אנר
6. AdminDashboard — ניהול קטלוג ציבורי

**דגשים טכניים:**
- `IValueConverter` — עמוד נוכחי / סה"כ עמודים → Progress Bar
- `TwoWay Binding` לציטוט הנכתב בזמן אמת
- ולידציה — עמוד נוכחי ≤ סה"כ עמודים
- `WrapPanel` למדף הספרים הויזואלי

---

#### 18. 🧑‍🎓 מנהל משימות בית ספריות — `SchoolPlanner.Wpf`
**תיאור:** אפליקציה לניהול שיעורי בית, מבחנים ומשימות לפי מקצוע.

**מסכים:**
1. דף פתיחה
2. כניסה / הרשמה
3. לוח השבוע — משימות לפי יום
4. הוספת משימה — מקצוע + תאריך הגשה + עדיפות
5. ארכיון — משימות שהושלמו לפי חודש
6. AdminDashboard — ניהול מקצועות ומורים

**דגשים טכניים:**
- `IValueConverter` — ימים לתאריך הגשה → צבע (ירוק/כתום/אדום)
- `IValueConverter` — עדיפות → אייקון (🔴 / 🟡 / 🟢)
- `TwoWay Binding` לסימון "הושלם"
- `ObservableCollection` ממוינת לפי דחיפות
- ולידציה — תאריך הגשה לא בעבר

---

#### 19. 🐾 מנהל חיות מחמד — `PetCare.Wpf`
**תיאור:** אפליקציה לניהול תרופות, חיסונים וביקורות וטרינר.

**מסכים:**
1. דף פתיחה — חמים עם תמונות חיות
2. כניסה / הרשמה
3. פרופיל החיה — תמונה + פרטים + גיל
4. יומן תרופות + חיסונים — לוח זמנים
5. תזכורות קרובות — מה צריך בשבוע הקרוב
6. AdminDashboard — ניהול סוגי חיות + רופאים

**דגשים טכניים:**
- `IValueConverter` — ימים לתרופה הבאה → צבע + הודעת אזהרה
- `IValueConverter` — תאריך לידה → גיל מחושב (שנים + חודשים)
- `TwoWay Binding` למשקל ותאריך בדיקה
- ולידציה — תאריך ביקור עתידי, משקל חיובי

---

#### 20. 🌍 מנהל נסיעות — `TravelPlanner.Wpf`
**תיאור:** אפליקציה לתכנון טיולים, ניהול יעדים ו-Bucket List.

**מסכים:**
1. דף פתיחה — תמונות מסביב לעולם
2. כניסה / הרשמה
3. רשימת יעדים — כרטיסיות לפי יבשת
4. פרטי יעד — תאריך, עלות, זיכרונות, תמונות
5. תכנון תקציב — הוצאות מול תקציב מתוכנן
6. AdminDashboard — ניהול קטלוג יעדים

**דגשים טכניים:**
- `IValueConverter` — סטטוס → אייקון (✈️ הייתי / 🌟 חולם / 📅 מתוכנן)
- `IValueConverter` — אחוז תקציב מנוצל → Progress Bar + צבע
- `WrapPanel` לרשת כרטיסיות היעדים
- ולידציה — תאריך חזרה > תאריך יציאה, עלות ≥ 0

---

### טבלת מיפוי טכני — כל 20 הפרויקטים

> **מקרא הסימנים:**
> | סימן | משמעות |
> |------|--------|
> | `✅✅` | יישום **עמוק ומאתגר** — תוסיף ניקוד גבוה ויראה מרשים |
> | `✅` | יישום **בסיסי** — מה שנדרש לציון מלא |
> | `➖` | **לא מרכזי** בפרויקט זה — אפשרי כבונוס |

| # | פרויקט | Grid מורכב | IValueConverter | 3 רמות הרשאה | חיפוש וסינון | Dark Mode |
|---|---------|-----------|-----------------|-------------|-------------|----------|
| 1 | 🏪 StoreManager | ✅ | ✅✅ (מחיר + מלאי) | ✅ | ✅ | ✅ |
| 2 | 📚 LibraryApp | ✅ | ✅✅ (זמינות + פיגור) | ✅ | ✅✅ | ➖ |
| 3 | 🏋️ GymManager | ✅ | ✅✅ (מנוי + ימים) | ✅ | ✅ | ✅✅ |
| 4 | 🏨 HotelBooking | ✅✅ | ✅✅ (חדר + סכום) | ✅ | ✅ | ✅ |
| 5 | 🏥 ClinicManager | ✅ | ✅✅ (ת"ז + גיל) | ✅ | ✅ | ➖ |
| 6 | 🏫 ClassManager | ✅ | ✅✅ (ציון→אות + צבע) | ✅✅ | ✅ | ➖ |
| 7 | 🚗 GarageManager | ✅ | ✅✅ (סטטוס + עלות) | ✅ | ✅ | ✅ |
| 8 | 📦 TaskFlow | ✅ | ✅✅ (עדיפות + ימים) | ✅ | ✅ | ✅✅ |
| 9 | 🍽️ RestaurantOrder | ✅✅ | ✅✅ (שולחן + סכום) | ✅ | ✅ | ✅✅ |
| 10 | 🏠 RealEstate | ✅ | ✅✅ (תשלום + תפוסה) | ✅ | ✅✅ | ✅ |
| 11 | 🎮 GameLibrary | ✅ | ✅✅ (ציון→⭐ + סטטוס) | ✅ | ✅✅ | ✅✅ |
| 12 | 🎵 MusicManager | ✅ | ✅✅ (שניות→mm:ss) | ✅ | ✅✅ | ✅✅ |
| 13 | ⚽ FootballLeague | ✅✅ | ✅✅ (עמדה + שערים) | ✅ | ✅ | ✅ |
| 14 | 📱 SocialTracker | ✅ | ✅✅ (יעד + פלטפורמה) | ✅ | ✅ | ✅ |
| 15 | 🎬 WatchList | ✅ | ✅✅ (ציון→⭐ + סטטוס) | ✅ | ✅✅ | ✅✅ |
| 16 | 💪 FitnessLog | ✅ | ✅✅ (עצימות + קלוריות) | ✅ | ✅ | ✅✅ |
| 17 | 📖 BookShelf | ✅ | ✅✅ (עמודים→%) | ✅ | ✅✅ | ➖ |
| 18 | 🧑‍🎓 SchoolPlanner | ✅ | ✅✅ (ימים + עדיפות) | ✅ | ✅ | ➖ |
| 19 | 🐾 PetCare | ✅ | ✅✅ (גיל + תזכורת) | ✅ | ✅ | ➖ |
| 20 | 🌍 TravelPlanner | ✅ | ✅✅ (סטטוס + תקציב) | ✅ | ✅✅ | ✅ |

---

## 🔧 חלק ג' — דרישות חובה לכל פרויקט

### 3.1 המסכים — מה חייב להיות בכל מסך

#### דף פתיחה — `MainPage.xaml`
**למה חשוב:** זה הרושם הראשון. חייב להיות מזמין ומקצועי.

חובה לכלול:
- לוגו או כותרת מעוצבת של האפליקציה
- **שני כפתורים בלבד:** "כניסה" ו-"הרשמה" — מעוצבים ומרווחים
- רקע עם צבע / תמונה / גרדיאנט (לא לבן ריק)
- `HorizontalAlignment="Center"` ו-`VerticalAlignment="Center"` לכפתורים

> 💡 **טיפ:** אל תשים יותר מדי דברים בדף הפתיחה. פשטות = מקצועיות.

---

#### דף הרשמה — `RegisterView.xaml`
**למה חשוב:** זה המקום שתוכיח שאתה יודע ולידציה ו-Binding.

חובה לכלול:
- שדות: שם משתמש, אימייל, סיסמה, אישור סיסמה
- **ולידציה בזמן אמת** על כל שדה (לא רק בלחיצה על "שלח")
- **אייקון עין** להצגת/הסתרת הסיסמה
- **אישור סיסמה כפולה** — השדה השני נבדק מול הראשון
- כפתור "הרשמה" **כבוי (Disabled)** עד שכל הולידציה עוברת
- הצגת שגיאה ספציפית ליד כל שדה (לא הודעה כללית אחת)

**כללי ולידציה חובה:**
| שדה | כלל |
|-----|-----|
| שם משתמש | לפחות 3 תווים, ללא רווחים |
| אימייל | פורמט תקין (@ ונקודה) |
| סיסמה | לפחות 6 תווים, לפחות ספרה אחת |
| אישור סיסמה | זהה לשדה הסיסמה |

---

#### דף כניסה — `LoginView.xaml`
חובה לכלול:
- שדות: שם משתמש + סיסמה
- אייקון עין לסיסמה
- הודעת שגיאה "שם משתמש או סיסמה שגויים" — **מהלוגיקה למסך (OneWay)**
- כפתור "כניסה" כבוי כשהשדות ריקים

---

#### Dashboard — `Dashboard.xaml`
**למה חשוב:** זה מה שהמשתמש רואה כל יום — חייב להיות שימושי ונעים.

חובה לכלול:
- **ברכה דינמית לפי שעה:** "בוקר טוב [שם]" / "צהריים טובים [שם]" / "ערב טוב [שם]"
- **תפריט צד (Sidebar) דינמי לפי תפקיד** — Admin רואה אפשרויות נוספות
- סיכום מהיר של נתוני הפרויקט (למשל: כמה פריטים, כמה פעילים)
- כפתור החלפת Dark/Light Mode בHeader

---

#### AdminDashboard — `AdminDashboard.xaml`
**למה חשוב:** זה המסך שמוכיח שליטה ב-Grid, CRUD וחיפוש.

חובה לכלול:
- **טבלת משתמשים** עם: שם, אימייל, תפקיד, תאריך הצטרפות
- **CRUD מלא:** כפתורי הוסף / ערוך / מחק לכל שורה
- **שדה חיפוש** שמסנן את הטבלה בזמן אמת (TwoWay Binding)
- **Dropdown לסינון** לפי תפקיד
- אישור מחיקה — Dialog עם "האם אתה בטוח?"

---

#### דף הנתונים הייעודי
הדף הספציפי לפרויקט שבחרת (למשל: מוצרים לחנות, ספרים לספרייה).

חובה לכלול:
- תצוגת רשימה/טבלה של הנתונים הראשיים
- CRUD מלא
- חיפוש + סינון לפי לפחות 2 פרמטרים
- שימוש ב-`IValueConverter` לפחות פעם אחת (צבע/אייקון/פורמט)

---

### 3.2 Layout — כללי הפריסה

#### DockPanel — המבנה הכללי
**למה חשוב:** DockPanel נותן לאפליקציה מבנה קבוע ועקבי כמו כל תוכנה מקצועית.

```xml
<!-- MainWindow.xaml — שלד הבסיס של כל חלון -->
<DockPanel LastChildFill="True">

    <!-- Header — תמיד למעלה -->
    <Border DockPanel.Dock="Top"
            Background="{DynamicResource AccentBrush}"
            Padding="16,8">
        <Grid>
            <Grid.ColumnDefinitions>
                <ColumnDefinition Width="Auto"/>  <!-- לוגו -->
                <ColumnDefinition Width="*"/>      <!-- רווח -->
                <ColumnDefinition Width="Auto"/>  <!-- כפתורים -->
            </Grid.ColumnDefinitions>
            <TextBlock Grid.Column="0" Text="🏪 שם האפליקציה"
                       Foreground="White" FontSize="20" FontWeight="Bold"/>
            <StackPanel Grid.Column="2" Orientation="Horizontal">
                <Button Content="🌙" Command="{Binding ToggleThemeCommand}"/>
                <TextBlock Text="{Binding CurrentUser}" Foreground="White" Margin="8,0"/>
            </StackPanel>
        </Grid>
    </Border>

    <!-- Footer — תמיד למטה (לפני ה-Content!) -->
    <Border DockPanel.Dock="Bottom"
            Background="{DynamicResource CardBackground}"
            Padding="16,4">
        <TextBlock Text="גרסה 1.0 | 2025" Foreground="{DynamicResource SecondaryText}"
                   HorizontalAlignment="Center" FontSize="12"/>
    </Border>

    <!-- Sidebar — צד שמאל -->
    <Border DockPanel.Dock="Left" Width="200"
            Background="{DynamicResource CardBackground}">
        <StackPanel Margin="8">
            <!-- פריטי תפריט — מחוברים ל-NavItems ב-ViewModel -->
            <ItemsControl ItemsSource="{Binding NavItems}">
                <ItemsControl.ItemTemplate>
                    <DataTemplate>
                        <Button Content="{Binding Label}"
                                Command="{Binding NavigateCommand}"
                                Style="{StaticResource NavButton}"/>
                    </DataTemplate>
                </ItemsControl.ItemTemplate>
            </ItemsControl>
        </StackPanel>
    </Border>

    <!-- Content — ממלא את כל הנותר (LastChildFill) -->
    <ContentControl Content="{Binding CurrentView}" Margin="16"/>

</DockPanel>
```

#### Grid — חלוקה מדויקת
**כללים:**
- `*` (Star) — לאזורים שצריכים להתרחב ולמלא מקום פנוי
- `Auto` — לאזורים שגדלים לפי תוכנם (כפתורים, תוויות)
- מספר קבוע (למשל `200`) — לדברים עם גודל קבוע (Sidebar)

#### ריווחים — כלל ה-8
**כלל חובה:** כל `Margin` ו-`Padding` חייבים להיות כפולות של 8.
- `4` — ריווח זעיר (בין אייקון לטקסט)
- `8` — ריווח קטן (בין שדות)
- `16` — ריווח רגיל (בין קבוצות)
- `24` — ריווח גדול (בין אזורים)
- `32` — ריווח חיצוני של הדף

> ❌ **אסור:** `Margin="5"`, `Margin="13"`, `Margin="7"`
> ✅ **מותר:** `Margin="8"`, `Margin="16,8,16,8"`

---

### 3.3 Data Binding — כל 4 הסוגים

#### TwoWay — עדכון בשני הכיוונים
**מתי:** בכל שדות הטופס שבהם המשתמש מקליד משהו שצריך להישמר.

```xml
<!-- LoginView.xaml — המשתמש מקליד ← ViewModel מתעדכן ← ViewModel מעדכן ← TextBox -->
<TextBox Text="{Binding Username, Mode=TwoWay, UpdateSourceTrigger=PropertyChanged}" />
<PasswordBox x:Name="PasswordBox" />
```

> 💡 `UpdateSourceTrigger=PropertyChanged` — גורם לולידציה לעבוד **תוך כדי הקלדה** ולא רק בלחיצת Tab.

**דוגמאות בפרויקט:** שדות כניסה/הרשמה, שדות עריכת פריט, שדה חיפוש.

---

#### OneWay — מהלוגיקה למסך בלבד
**מתי:** כשמציגים נתונים שהמשתמש לא אמור לשנות ישירות.

```xml
<!-- Dashboard.xaml — ViewModel שולח, המסך מציג -->
<TextBlock Text="{Binding WelcomeMessage, Mode=OneWay}" FontSize="24" />
<TextBlock Text="{Binding ErrorMessage,   Mode=OneWay}" Foreground="#D63031" />
<TextBlock Text="{Binding ResultsCount,   Mode=OneWay}" />
```

**דוגמאות:** הודעות שגיאה, שם המשתמש ב-Header, ספירת תוצאות, ברכה דינמית לפי שעה.

---

#### OneTime — פעם אחת בלבד בטעינה
**מתי:** לנתונים שנטענים פעם אחת ולא משתנים לאורך חיי המסך.

```xml
<!-- ComboBox עם קטגוריות שנטענות פעם אחת -->
<ComboBox ItemsSource="{Binding Categories, Mode=OneTime}"
          SelectedItem="{Binding SelectedCategory, Mode=TwoWay}" />
```

**דוגמאות:** כותרות סטטיות מה-DB, רשימות Dropdown של קטגוריות קבועות.

---

#### OneWayToSource — מהמסך למקור בלבד
**מתי:** כשה-UI הוא זה שיוצר את הנתון ואין צורך לקבל עדכון חזרה.

```xml
<!-- שדה חיפוש — שולח ל-ViewModel אבל לא מצפה לערך חזרה -->
<TextBox Text="{Binding SearchText, Mode=OneWayToSource,
               UpdateSourceTrigger=PropertyChanged}"
         PlaceholderText="חפש..." />
```

---

### 3.4 ארכיטקטורת MVVM

**למה חשוב:** MVVM הוא הסטנדרט בתעשייה. קוד ב-Code Behind = ניקוד פחות.

#### הכלל הפשוט:
- **View (XAML)** — אחראי רק על המראה. אין לוגיקה.
- **ViewModel (C#)** — אחראי על הלוגיקה. אין `TextBox`, אין `Button`.
- **Model (C#)** — נתונים טהורים. אין שום קשר ל-UI.
- **Service (C#)** — מדבר עם DB או API. ה-ViewModel קורא לו.

#### INotifyPropertyChanged — תבנית BaseViewModel
כל ViewModel יירש ממחלקת בסיס שמממשת את הממשק פעם אחת:

```csharp
// BaseViewModel.cs — כתוב פעם אחת, ירש לכולם
public class BaseViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    protected bool SetProperty<T>(ref T field, T value,
        [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(name);
        return true;
    }
}
```

שימוש נכון ב-ViewModel:

```csharp
// LoginViewModel.cs
public class LoginViewModel : BaseViewModel
{
    private string _username = string.Empty;
    public string Username
    {
        get => _username;
        set
        {
            SetProperty(ref _username, value); // מפעיל PropertyChanged אוטומטית
            LoginCommand.RaiseCanExecuteChanged();
        }
    }
}
```

#### ICommand — RelayCommand
כל כפתור — `Command` ולא `Click`. צור `RelayCommand` אחד ותשתמש בו בכל מקום:

```csharp
// RelayCommand.cs — כתוב פעם אחת
public class RelayCommand : ICommand
{
    private readonly Action _execute;
    private readonly Func<bool>? _canExecute;

    public RelayCommand(Action execute, Func<bool>? canExecute = null)
    {
        _execute = execute;
        _canExecute = canExecute;
    }

    public bool CanExecute(object? parameter) => _canExecute?.Invoke() ?? true;
    public void Execute(object? parameter) => _execute();
    public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    public event EventHandler? CanExecuteChanged;
}
```

שימוש ב-ViewModel:

```csharp
// LoginViewModel.cs
public RelayCommand LoginCommand { get; }

public LoginViewModel()
{
    LoginCommand = new RelayCommand(
        execute: () => DoLogin(),
        canExecute: () => !string.IsNullOrWhiteSpace(Username)
                       && !string.IsNullOrWhiteSpace(Password)
    );
}
```

חיבור ב-XAML:

```xml
<!-- LoginView.xaml — Command במקום Click -->
<Button Content="כניסה"
        Command="{Binding LoginCommand}"
        IsEnabled="{Binding LoginCommand.CanExecute}" />
```

#### ObservableCollection
כל רשימה שמוצגת ב-UI ועלולה להשתנות — `ObservableCollection<T>` ולא `List<T>`:

```csharp
// ✅ נכון — המסך מתעדכן אוטומטית
public ObservableCollection<Product> Products { get; } = new();

// ❌ שגוי — המסך לא יודע שהרשימה השתנתה
public List<Product> Products { get; set; } = new();
```

---

### 3.5 ולידציה — כללים מפורטים

**כלל הזהב:** המשתמש לא יכול לשלוח נתונים שגויים. הכפתור כבוי עד שהכל תקין.

**8 כללי ולידציה חובה לכל פרויקט:**

| # | כלל | הודעת שגיאה |
|---|-----|-------------|
| 1 | שדה ריק | "שדה זה חובה" |
| 2 | שם משתמש — מינימום 3 תווים | "שם משתמש חייב להכיל לפחות 3 תווים" |
| 3 | אימייל — פורמט תקין | "כתובת אימייל לא תקינה" |
| 4 | סיסמה — לפחות 6 תווים + ספרה | "הסיסמה חלשה מדי" |
| 5 | אישור סיסמה — זהה לסיסמה | "הסיסמאות אינן תואמות" |
| 6 | שדות מספריים — ערך חיובי | "הערך חייב להיות גדול מ-0" |
| 7 | תאריכים — הגיוניים | "תאריך הסיום חייב להיות אחרי תאריך ההתחלה" |
| 8 | כפילויות — ללא רשומות זהות | "פריט עם שם זה כבר קיים" |

**הצגה ויזואלית:**
- גבול אדום סביב השדה הבעייתי
- הודעת שגיאה קטנה (12px) מתחת לשדה — בצבע אדום
- אייקון ⚠️ בתוך השדה

---

### 3.6 IValueConverter — חובה לפחות 3

**למה חשוב:** Converter הוא הדרך המקצועית להמיר נתונים לפני הצגתם — בלי לוגיקה ב-XAML ובלי תכונות מיותרות ב-Model.

**5 Converters שימושיים שכדאי לממש:**

| Converter | קלט | פלט | שימוש |
|-----------|-----|-----|-------|
| `BoolToVisibilityConverter` | `true/false` | `Visible/Collapsed` | להסתיר/להציג אלמנטים |
| `StatusToColorConverter` | מחרוזת סטטוס | `Brush` (צבע) | לצבוע שורות בטבלה |
| `NumberToStarsConverter` | `int` 1-10 | `string` "⭐⭐⭐" | דירוג ויזואלי |
| `SecondsToTimeConverter` | `int` שניות | `string` "mm:ss" | הצגת אורך שיר/וידאו |
| `DateToDaysRemainingConverter` | `DateTime` | `string` "נותרו X ימים" | תאריכי יעד/פקיעה |

#### דוגמה 1 — StatusToColorConverter (הכי שימושי)

```csharp
// Converters/StatusToColorConverter.cs
public class StatusToColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType,
                          object parameter, CultureInfo culture)
    {
        return value?.ToString() switch
        {
            "active"    => new SolidColorBrush(Color.FromRgb(0, 184, 148)),  // ירוק
            "warning"   => new SolidColorBrush(Color.FromRgb(253, 203, 110)), // כתום
            "expired"   => new SolidColorBrush(Color.FromRgb(214, 48, 49)),   // אדום
            _           => new SolidColorBrush(Colors.Gray)
        };
    }

    public object ConvertBack(object value, Type targetType,
                              object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
```

שימוש ב-XAML:

```xml
<!-- רישום ב-Resources -->
<local:StatusToColorConverter x:Key="StatusToColor"/>

<!-- שימוש — צביעת Background של שורה -->
<TextBlock Text="{Binding Status}"
           Background="{Binding Status, Converter={StaticResource StatusToColor}}" />
```

#### דוגמה 2 — DateToDaysRemainingConverter

```csharp
// Converters/DateToDaysRemainingConverter.cs
public class DateToDaysRemainingConverter : IValueConverter
{
    public object Convert(object value, Type targetType,
                          object parameter, CultureInfo culture)
    {
        if (value is not DateTime date) return "—";

        int days = (date - DateTime.Today).Days;
        return days switch
        {
            < 0  => "⛔ פג תוקף!",
            0    => "⚠️ היום!",
            1    => "⚠️ מחר",
            <= 7 => $"🟡 נותרו {days} ימים",
            _    => $"✅ נותרו {days} ימים"
        };
    }

    public object ConvertBack(object value, Type targetType,
                              object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
```

#### דוגמה 3 — BoolToVisibilityConverter (חובה בכל פרויקט)

```csharp
// Converters/BoolToVisibilityConverter.cs
public class BoolToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType,
                          object parameter, CultureInfo culture)
        => value is true ? Visibility.Visible : Visibility.Collapsed;

    public object ConvertBack(object value, Type targetType,
                              object parameter, CultureInfo culture)
        => value is Visibility.Visible;
}
```

שימוש — הסתרת הודעת שגיאה:

```xml
<!-- מוצג רק כש-HasError=true ב-ViewModel -->
<TextBlock Text="{Binding ErrorMessage}"
           Foreground="#D63031"
           Visibility="{Binding HasError, Converter={StaticResource BoolToVisibility}}" />
```

---

### 3.7 מסד נתונים SQLite + ADO.NET

**למה SQLite:** קובץ אחד, לא צריך שרת, עובד בכל מקום — מושלם לפרויקט Desktop.

#### טבלת Users — חובה לכל פרויקט:

```sql
-- schema.sql — הרץ פעם אחת ליצירת ה-DB
CREATE TABLE IF NOT EXISTS Users (
    Id           INTEGER PRIMARY KEY AUTOINCREMENT,
    Username     TEXT    NOT NULL UNIQUE,
    Email        TEXT    NOT NULL,
    PasswordHash TEXT    NOT NULL,
    Role         TEXT    NOT NULL DEFAULT 'User',  -- 'Admin' / 'User' / 'Guest'
    CreatedAt    DATETIME DEFAULT CURRENT_TIMESTAMP
);

-- + הוסף 2-3 טבלאות ספציפיות לפרויקט שלך
```

#### Connected Mode — לפעולות בודדות (הוסף / עדכן / מחק)

כשצריך לטפל ברשומה אחת — פתח, בצע, סגור:

```csharp
// Services/DatabaseService.cs
public void AddUser(User user)
{
    using var connection = new SqliteConnection(_connectionString);
    connection.Open(); // פתח

    var cmd = connection.CreateCommand();
    cmd.CommandText = @"
        INSERT INTO Users (Username, Email, PasswordHash, Role)
        VALUES ($username, $email, $hash, $role)";

    cmd.Parameters.AddWithValue("$username", user.Username);
    cmd.Parameters.AddWithValue("$email",    user.Email);
    cmd.Parameters.AddWithValue("$hash",     user.PasswordHash);
    cmd.Parameters.AddWithValue("$role",     user.Role);

    cmd.ExecuteNonQuery(); // בצע
} // using סוגר אוטומטית את החיבור
```

#### Disconnected Mode — לטעינת רשימות שלמות

כשצריך את כל הרשומות — טען הכל, סגור, עבד:

```csharp
// Services/DatabaseService.cs
public List<User> GetAllUsers()
{
    var users = new List<User>();

    using var connection = new SqliteConnection(_connectionString);
    connection.Open();

    var cmd = connection.CreateCommand();
    cmd.CommandText = "SELECT Id, Username, Email, Role FROM Users";

    using var reader = cmd.ExecuteReader();
    while (reader.Read()) // עבור על כל השורות
    {
        users.Add(new User
        {
            Id       = reader.GetInt32(0),
            Username = reader.GetString(1),
            Email    = reader.GetString(2),
            Role     = reader.GetString(3)
        });
    }

    return users; // החיבור נסגר, הנתונים אצלנו ב-List
}
```

#### CRUD — מה כולל:
| פעולה | מה בדיוק |
|-------|---------|
| **Create** | טופס הוספה + כפתור "הוסף" + ולידציה → `INSERT INTO` |
| **Read** | טבלה/רשימה עם כל הנתונים + חיפוש + סינון → `SELECT` |
| **Update** | לחיצה על שורה → טופס עריכה → "שמור שינויים" → `UPDATE` |
| **Delete** | כפתור מחיקה + Dialog אישור + מחיקה מה-DB → `DELETE` |

> ⚠️ **חשוב מאוד:** תמיד השתמש ב-Parameters (`$name`) ולא ב-String Concatenation — זה מונע SQL Injection ובאגים עם תווים מיוחדים.

---

### 3.8 הרשאות וניווט

**3 רמות גישה:**

| תפקיד | מה מותר |
|--------|---------|
| **Guest** (אורח) | דף פתיחה בלבד, לא מחובר |
| **User** (משתמש) | Dashboard + הדף הייעודי שלו |
| **Admin** (מנהל) | הכל + AdminDashboard + ניהול משתמשים |

**Navigation Service:**
שירות מרכזי שאחראי לכל המעברים בין מסכים.
- ה-ViewModel קורא ל-`NavigationService.NavigateTo<DashboardView>()`
- **אסור** לפתוח Window ישירות מה-ViewModel

**תפריט צד דינמי:**
הרשימה ב-Sidebar מחוברת ב-Binding לרשימת פריטי תפריט שמשתנה לפי תפקיד.

---

### 3.9 עיצוב UI/UX

#### פלטת צבעים חובה:
| שם | HEX | תצוגה | שימוש |
|----|-----|-------|-------|
| **Primary** | `#2D3436` | ████ | רקע ראשי, כותרות |
| **Accent** | `#0984E3` | ████ | כפתורי פעולה, דגשים |
| **Success** | `#00B894` | ████ | הצלחה, "הושלם", "פנוי" |
| **Warning** | `#FDCB6E` | ████ | אזהרות, "ממתין", "עומד לפוג" |
| **Error** | `#D63031` | ████ | שגיאות, "נכשל", "פג תוקף" |

הגדרה נכונה ב-`Colors.xaml`:

```xml
<!-- Assets/Styles/Colors.xaml -->
<ResourceDictionary>
    <Color x:Key="PrimaryColor">#2D3436</Color>
    <Color x:Key="AccentColor">#0984E3</Color>
    <Color x:Key="SuccessColor">#00B894</Color>
    <Color x:Key="WarningColor">#FDCB6E</Color>
    <Color x:Key="ErrorColor">#D63031</Color>

    <SolidColorBrush x:Key="PrimaryBrush" Color="{StaticResource PrimaryColor}"/>
    <SolidColorBrush x:Key="AccentBrush"  Color="{StaticResource AccentColor}"/>
    <SolidColorBrush x:Key="SuccessBrush" Color="{StaticResource SuccessColor}"/>
    <SolidColorBrush x:Key="WarningBrush" Color="{StaticResource WarningColor}"/>
    <SolidColorBrush x:Key="ErrorBrush"   Color="{StaticResource ErrorColor}"/>
</ResourceDictionary>
```

#### Dark Mode — מימוש נכון:

```xml
<!-- Assets/Styles/DarkTheme.xaml -->
<ResourceDictionary>
    <SolidColorBrush x:Key="AppBackground"   Color="#1E1E1E"/>
    <SolidColorBrush x:Key="CardBackground"  Color="#2D2D2D"/>
    <SolidColorBrush x:Key="PrimaryText"     Color="#DFE6E9"/>
    <SolidColorBrush x:Key="SecondaryText"   Color="#B2BEC3"/>
</ResourceDictionary>

<!-- Assets/Styles/LightTheme.xaml -->
<ResourceDictionary>
    <SolidColorBrush x:Key="AppBackground"   Color="#F5F6F7"/>
    <SolidColorBrush x:Key="CardBackground"  Color="#FFFFFF"/>
    <SolidColorBrush x:Key="PrimaryText"     Color="#2D3436"/>
    <SolidColorBrush x:Key="SecondaryText"   Color="#636E72"/>
</ResourceDictionary>
```

החלפת theme בזמן ריצה (ב-ViewModel):

```csharp
// שימוש ב-DynamicResource מאפשר את זה!
private void ToggleTheme()
{
    var dict = App.Current.Resources.MergedDictionaries;
    dict.Clear();
    dict.Add(new ResourceDictionary
    {
        Source = IsDarkMode
            ? new Uri("Assets/Styles/DarkTheme.xaml", UriKind.Relative)
            : new Uri("Assets/Styles/LightTheme.xaml", UriKind.Relative)
    });
}
```

> ⚠️ **למה `DynamicResource` ולא `StaticResource`?**
> `StaticResource` נטען פעם אחת בהפעלה — שינוי theme לא ישפיע.
> `DynamicResource` מאזין לשינויים — יעדכן את המסך מיידית!

#### פונטים:
| סגנון | גודל | משקל | שימוש |
|-------|------|------|-------|
| Heading 1 | 32px | Bold | כותרת ראשית |
| Heading 2 | 24px | SemiBold | כותרת פרק/קטע |
| Body | 14-16px | Regular | טקסט רגיל |
| Label | 12px | Light | תוויות קטנות |

- **עברית:** `Segoe UI` (מובנה ב-Windows) או `Heebo` (Google Fonts)

#### כפתורים — Style גלובלי:

```xml
<!-- Assets/Styles/AppStyles.xaml -->
<Style x:Key="PrimaryButton" TargetType="Button">
    <Setter Property="Background"   Value="{DynamicResource AccentBrush}"/>
    <Setter Property="Foreground"   Value="White"/>
    <Setter Property="Padding"      Value="16,8"/>
    <Setter Property="FontSize"     Value="14"/>
    <Setter Property="Cursor"       Value="Hand"/>
    <Setter Property="Template">
        <Setter.Value>
            <ControlTemplate TargetType="Button">
                <Border Background="{TemplateBinding Background}"
                        CornerRadius="8"
                        Padding="{TemplateBinding Padding}">
                    <ContentPresenter HorizontalAlignment="Center"/>
                </Border>
            </ControlTemplate>
        </Setter.Value>
    </Setter>
    <Style.Triggers>
        <Trigger Property="IsMouseOver" Value="True">
            <Setter Property="Opacity" Value="0.85"/>
        </Trigger>
        <Trigger Property="IsEnabled" Value="False">
            <Setter Property="Opacity" Value="0.4"/>
        </Trigger>
    </Style.Triggers>
</Style>
```

---

## 📁 חלק ד' — מבנה תיקיות מוכן

העתק את מבנה התיקיות הזה בדיוק לפרויקט שלך:

```
YourProjectName.Wpf/
│
├── Models/
│   ├── User.cs                  ← מחלקת משתמש (Id, Username, Email, Role...)
│   └── [מודלים ספציפיים לפרויקט]
│
├── ViewModels/
│   ├── BaseViewModel.cs         ← INotifyPropertyChanged + RelayCommand
│   ├── MainViewModel.cs         ← לוגיקת MainWindow
│   ├── LoginViewModel.cs
│   ├── RegisterViewModel.cs
│   ├── DashboardViewModel.cs
│   └── AdminViewModel.cs
│   └── BindingDemoViewModel.cs  ← ViewModel לדף דמו Data Binding (אופציונלי — נקודת בונוס)
│
├── Views/
│   ├── MainPage.xaml            ← דף פתיחה
│   ├── LoginView.xaml
│   ├── RegisterView.xaml
│   ├── Dashboard.xaml
│   ├── AdminDashboard.xaml
│   └── [דף ייעודי לפרויקט].xaml
│   └── BindingDemoView.xaml     ← דף דמו Data Binding (אופציונלי — נקודת בונוס)
│
├── Services/
│   ├── DatabaseService.cs       ← כל פעולות ה-SQLite
│   ├── NavigationService.cs     ← ניהול מעברים בין מסכים
│   └── AuthService.cs           ← כניסה, הרשמה, Hashing
│
├── Converters/
│   ├── BoolToVisibilityConverter.cs
│   ├── StatusToColorConverter.cs
│   └── [Converters ספציפיים לפרויקט]
│
├── Assets/
│   ├── Styles/
│   │   ├── AppStyles.xaml       ← סגנונות גלובליים (כפתורים, שדות...)
│   │   ├── LightTheme.xaml      ← צבעי Light Mode
│   │   └── DarkTheme.xaml       ← צבעי Dark Mode
│   ├── Fonts/                   ← קבצי פונטים (TTF/OTF)
│   └── Icons/                   ← אייקונים (SVG/PNG)
│
├── App.xaml                     ← הגדרת ResourceDictionaries הגלובליים
├── App.xaml.cs
├── MainWindow.xaml              ← חלון ראשי (מכיל את ה-Frame/ContentControl)
└── MainWindow.xaml.cs
```

---

## 📅 חלק ה' — לוח זמנים פרק-לפרק

| פרק | מה לומדים | מה מממשים בפרויקט | תוצר ביניים לבדיקה |
|-----|-----------|-------------------|-------------------|
| **פרק 1** — יסודות XAML | WPF, XAML, Properties & Events, Logical Tree | מסך פתיחה בסיסי + DockPanel ראשוני | הצגת MainPage עם 2 כפתורים |
| **פרק 2** — Layout | DockPanel, Grid, StackPanel, Margin/Padding | Layout מלא: Header + Sidebar + Content + Footer | כל המסכים עם מבנה נכון |
| **פרק 3** — Styles | ResourceDictionary, Styles, Dark Mode, פונטים | AppStyles + Dark/Light Mode + עיצוב כפתורים | לחיצה על 🌙 מחליפה theme |
| **פרק 4** — Data Binding | TwoWay/OneWay/OneTime, INotifyPropertyChanged, IValueConverter | טפסי כניסה/הרשמה עם ולידציה + Converters | כניסה עובדת, שגיאות מוצגות |
| **פרק 5** — MVVM | ICommand, ObservableCollection, NavigationService | ViewModel לכל מסך, ניווט מלא | ניווט בין מסכים ללא Code Behind |
| **פרק 6** — SQLite | ADO.NET Connected/Disconnected, CRUD | AdminDashboard עם CRUD + חיפוש | הוספת/עריכת/מחיקת רשומות מ-DB |

---

## ✅ חלק ו' — קריטריוני הגשה וציון

| קריטריון | משקל | רמת קושי | מה נבדק |
|----------|------|----------|---------|
| 🎨 **UI/UX ועיצוב** | 20% | ⭐⭐ | מראה מקצועי, Dark Mode, פונטים, ריווחים נכונים |
| 🔗 **Data Binding** | 20% | ⭐⭐⭐ | שימוש נכון בכל 4 הסוגים במקומות המתאימים |
| 🏛️ **MVVM** | 15% | ⭐⭐⭐ | אין לוגיקה ב-Code Behind, ICommand, Services נפרדים |
| 💾 **SQLite + CRUD** | 15% | ⭐⭐ | טבלאות, CRUD מלא, חיפוש, Connected+Disconnected |
| ✔️ **ולידציה** | 10% | ⭐⭐ | ולידציה RT, כפתור Disabled, גבול אדום על שדות שגויים, hint text, הצגה ויזואלית ברורה |
| 🔄 **IValueConverter** | 10% | ⭐⭐⭐ | לפחות 3 Converters שימושיים ונכונים |
| 📁 **קריאות קוד + מבנה תיקיות** | 5% | ⭐ | שמות משמעותיים, תיקיות נכונות, ללא Code Duplication |
| 🌙 **Dark Mode** | 5% | ⭐⭐ | ResourceDictionary + DynamicResource + כפתור מתפקד |

**סה"כ: 100%**

**פס ציון — מה נדרש לכל ציון:**

| ציון | מה נדרש |
|------|---------|
| 🟢 **90-100** | כל הדרישות + קוד נקי + Dark Mode + IValueConverter מעמיק |
| 🟡 **75-89** | כל המסכים + Binding + MVVM + SQLite CRUD + ולידציה בסיסית |
| 🟠 **60-74** | רוב המסכים + Binding חלקי + SQLite פשוט |
| 🔴 **מתחת ל-60** | חסרים מסכים מרכזיים / אין MVVM / אין SQLite |

> 🏆 **בונוס (+5%):** מימוש `BCrypt` להצפנת סיסמאות — `BCrypt.Net-Next` NuGet Package.
> 🏆 **בונוס נוסף (+5%):** יצירת דף ייעודי לדמו Data Binding עם הדגמה אינטראקטיבית של 4 כיווני Binding (TwoWay / OneWay / OneTime / OneWayToSource).
> 🏆 **בונוס נוסף (+5%):** יצירת דף ייעודי לדמו Data Binding עם הדגמה אינטראקטיבית של 4 כיווני Binding (TwoWay, OneWay, OneTime, OneWayToSource).

---

## 💡 חלק ז' — טיפים וטעויות נפוצות

### 5 הטעויות הנפוצות ביותר

| טעות | מה קורה | הפתרון |
|------|---------|--------|
| **לוגיקה ב-Code Behind** | הקוד לא ניתן לבדיקה ולתחזוקה | העבר לוגיקה ל-ViewModel |
| **`List<T>` במקום `ObservableCollection<T>`** | הרשימה לא מתעדכנת על המסך | שנה ל-`ObservableCollection` |
| **`StaticResource` ל-Dark Mode** | ה-theme לא מתחלף בזמן ריצה | השתמש ב-`DynamicResource` |
| **`Margin="5"` (לא כפולה של 8)** | הממשק נראה לא מסודר | השתמש ב-4/8/16/24/32 בלבד |
| **Click Handler בכל כפתור** | מבנה שאינו MVVM | צור `RelayCommand` ב-ViewModel |
| **החלפת instance של ObservableCollection** | DataGrid לא מתרענן אחרי Save | במקום `Clear()+Add()`, צור instance חדש: `Items = new ObservableCollection<T>(data)` |

### 5 טיפים של מקצוענים

1. **בנה את ה-ViewModel לפני ה-XAML** — תחילה הגדר מה הנתונים, אחר כך תעצב.
2. **בדוק את ה-Output window ב-Visual Studio** — שגיאות Binding מופיעות שם, לא זורקות Exception.
3. **שמות ב-ViewModel תמיד ב-PascalCase** — `UserName`, לא `user_name` ולא `userName`.
4. **כל `Command` צריך `CanExecute`** — זה מה שהופך כפתור ל-Disabled אוטומטית.
5. **SQLite — פתח חיבור ✓ עשה פעולה ✓ סגור חיבור** — תמיד ב-`using` statement.
6. **ObservableCollection — רענון DataGrid:** אם ה-DataGrid לא מתרענן אחרי שמירה, אל תשתמש ב-`Clear()+Add()`. הגדר את ה-Property עם backing field והקצה instance חדש: `Items = new ObservableCollection<T>(data)` — זה מפעיל `PropertyChanged` ומאלץ rebind מלא של ה-DataGrid.

### עשה vs. אל תעשה

| ✅ עשה | ❌ אל תעשה |
|--------|-----------|
| כל לוגיקה ב-ViewModel | `Button.Click += ...` ב-Code Behind |
| `ObservableCollection<T>` | `List<T>` לרשימות שמוצגות ב-UI |
| `DynamicResource` לצבעים | `StaticResource` לצבעי Theme |
| `Margin="16"` | `Margin="15"` |
| `ICommand` לכפתורים | Event Handlers |
| `DatabaseService` נפרד | SQL ישירות ב-ViewModel |
| `PasswordHash` ב-DB | סיסמה בטקסט גלוי ב-DB |

---

## 📚 חלק ח' — משאבים ועזרה

### תיעוד Microsoft הרשמי
| נושא | קישור |
|------|-------|
| XAML Overview | [learn.microsoft.com — XAML WPF](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/xaml/?view=netdesktop-8.0) |
| Panels Overview | [learn.microsoft.com — Panels](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/controls/panels-overview?view=netdesktop-8.0) |
| Data Binding | [learn.microsoft.com — Data Binding](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/data/?view=netdesktop-8.0) |
| INotifyPropertyChanged | [learn.microsoft.com — INPC](https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.inotifypropertychanged?view=net-8.0) |
| IValueConverter | [learn.microsoft.com — IValueConverter](https://learn.microsoft.com/en-us/dotnet/api/system.windows.data.ivalueconverter?view=windowsdesktop-8.0) |
| ObservableCollection | [learn.microsoft.com — ObservableCollection](https://learn.microsoft.com/en-us/dotnet/api/system.collections.objectmodel.observablecollection-1?view=net-8.0) |
| Commanding | [learn.microsoft.com — ICommand](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/commanding-overview?view=netdesktop-8.0) |
| SQLite .NET | [learn.microsoft.com — SQLite](https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/?tabs=netcore-cli) |
| MVVM Pattern | [learn.microsoft.com — MVVM](https://learn.microsoft.com/en-us/archive/msdn-magazine/2009/february/patterns-wpf-apps-with-the-model-view-viewmodel-design-pattern) |
| Navigation | [learn.microsoft.com — Navigation](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/app-development/navigation-overview?view=netdesktop-8.0) |

### כלים מומלצים
| כלי | שימוש | הורדה |
|-----|-------|-------|
| **Visual Studio 2022** | פיתוח ראשי | [visualstudio.microsoft.com](https://visualstudio.microsoft.com) |
| **DB Browser for SQLite** | לצפות ולערוך את ה-DB שלך | [sqlitebrowser.org](https://sqlitebrowser.org) |
| **LiveXAML** | לראות שינויי XAML בזמן אמת | Extension ב-Visual Studio Marketplace |
| **FontAwesome** | אייקונים חינמיים | [fontawesome.com](https://fontawesome.com) |
| **Coolors** | לבנות פלטת צבעים | [coolors.co](https://coolors.co) |

### כיצד לבקש עזרה נכון
כשאתה שואל שאלה (מורה / פורום / AI), כלול תמיד:
1. **מה רצית לעשות** — "ניסיתי לגרום לכפתור להיות Disabled"
2. **מה קרה בפועל** — "הכפתור תמיד Disabled, גם כשהשדות מלאים"
3. **הקוד הרלוונטי** — ה-ViewModel + ה-XAML של הכפתור
4. **הודעת השגיאה** — העתק מה-Output Window

---

> **זכור:** כל מפתח בתעשייה התחיל בדיוק מאיפה שאתה נמצא עכשיו. הפרויקט הזה הוא הצעד הראשון שלך לעולם האמיתי. תהנה מהדרך! 🚀
