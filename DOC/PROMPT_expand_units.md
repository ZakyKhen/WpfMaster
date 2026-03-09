# פרומפט: הרחבת יחידות למידה WPF — מהנדס תוכנה, מורה WPF, מומחה דידקטי

## תפקידך
אתה מהנדס תוכנה בכיר, מורה מומחה ל-WPF, ומומחה דידקטי. המשימה: להרחיב ולשדרג את כל יחידות הלמידה (1–8) בפרויקט WpfMaster — מילוי חוסרים, אחידות, ובדיקות איכות.

---

## מבנה הפרויקט

- **שיעורים:** `SRC/Backend/wwwroot/lessons/UnitX/lessonX_Y.html`
- **מילון Tooltip (HTML):** `SRC/Backend/wwwroot/js/glossary-tooltip.js` — אובייקט `GLOSSARY` עם `{ term: { def, unit, lessonId } }`
- **מילון אפליקציה (C#):** `SRC/Frontend/WpfMaster.App/ViewModels/MainViewModel.cs` — מתודה `InitializeGlossary()` המגדירה `GlossaryItem` עם `UnitTag` ("Unit 1" עד "Unit 8")
- **מחלקות CSS:** `pedagogy-card`, `why-card`, `code-block`, `copy-btn`, `task-box`, `glossary-box`, `progress-btn`, `nav-bottom-bar`, `nav-prev`, `nav-next`
- **כפתור סיום:** `completeLesson()` — פונקציה מוגדרת בכל שיעור

---

## משימות עיקריות

### 1. סרגל תחתון (Bottom Navigation Bar)

**לכל שיעור** — הוסף סרגל ניווט קבוע בתחתית העמוד:

```html
<nav class="nav-bottom-bar">
    <button class="nav-prev" onclick="navPrev()">← שיעור קודם</button>
    <button class="progress-btn" onclick="completeLesson()">סיימתי — שיעור הבא</button>
    <button class="nav-next" onclick="navNext()">שיעור הבא →</button>
</nav>
```

- **ניווט:** `navPrev()` — מעבר לשיעור הקודם (לפי מבנה `ContentPath`); `navNext()` — לשיעור הבא.
- **לוגיקה:** שמור מיפוי `unit_lesson → next/prev` (למשל `lesson1_1` → prev: null, next: `lesson1_2`; `lesson8_4` → prev: `lesson8_3`, next: null).
- **עיצוב:** סרגל קבוע בתחתית, רקע `#0f172a`, גבול עליון, padding מותאם. כפתור "שיעור קודם" מנוטרל בשיעור הראשון; "שיעור הבא" מנוטרל בשיעור האחרון.

---

### 2. מילון מושגים — השלמה וסנכרון

**בעיה נוכחית:**  
במילון (כפתור "מושגים") מופיעים רק יחידות 1 ו-2. יחידות 3–8 חסרות או מסומנות שגוי.

**נדרש:**

1. **`MainViewModel.cs` — `InitializeGlossary()`**  
   - הוסף `GlossaryItem` ליחידות 3–8 עם `UnitTag` נכון:
     - Unit 3: StaticResource, DynamicResource, ControlTemplate, ResourceDictionary, Theme
     - Unit 4: TwoWay, OneWay, INotifyPropertyChanged, IValueConverter, UpdateSourceTrigger, Validation
     - Unit 5: MVVM, Model, View, ViewModel, ICommand, RelayCommand, CanExecute, NavigationService
     - Unit 6: SQLite, schema.sql, Connected Mode, Disconnected Mode, ExecuteReader, ExecuteNonQuery, Parameters, CRUD
     - Unit 7: Role, BCrypt, Hash, Salt, Clean Code, Exception Handling
     - Unit 8: Scaffold, setup.ps1, View, ViewModel, End-to-End
   - ודא שכל פריט מכיל: Term, Definition, Extended (אופציונלי), CodeExample (אופציונלי), LessonId, LessonTitle, LessonPath, **UnitTag** תקין.

2. **`glossary-tooltip.js` — אובייקט GLOSSARY**  
   - סנכרן עם `InitializeGlossary()`: הוסף את אותם מונחים עם `unit: "Unit 3"` ... `"Unit 8"` ו-`lessonId` תואם.
   - ודא שהטקסטים של `def` תואמים בין ה-JS ל-C#.
   - עדכן את `showTooltip` / `styleTermElement` כדי לתמוך בצבע ייחודי ליחידות 3–8 (לא רק Unit 1/Unit 2).

3. **סינון לפי יחידה**  
   - ודא שב-UI של כפתור "מושגים" יש אפשרות סינון "הכל" + "Unit 1" עד "Unit 8", וכי כל `UnitTag` מחזיר תוצאות.

---

### 3. מילון מושגים בתוך השיעורים

- **לכל שיעור:** ודא שיש `glossary-box` עם `term` + `dd` לכל מונח מרכזי באותו שיעור.
- אין צורך בהכפלה: מונח שמופיע כבר במילון הגלובלי יכול להיות מתועד פעם אחת בשיעור הרלוונטי.

---

### 4. סימולציות

- **אין לכפול** סימולציות קיימות.
- **בדיקה:** בכל יחידה וודא שיש סימולציה רלוונטית אחת לפחות (לפי `simulators/*.html` ו/או `sim-box` בתוך שיעורים).
- יחידות בלי סימולציה מתאימה: שקול הוספת `sim-box` פשוט (למשל בחירת Theme, הצגת דוגמת Binding) — רק אם יש ערך דידקטי ברור.

---

### 5. מילוי חוסרים והמלצות לעדכון

**כל שיעור חייב לכלול:**

- מטרות מורחבות בפורמט א/ב/ג (בסוף השיעור תוכל/י: א) … ב) … ג) …)
- `pedagogy-card` — מטרות השיעור
- `why-card` — למה זה חשוב
- `glossary-box` — מונחים מרכזיים
- דוגמאות קוד עם כפתור "העתק" (`copy-btn`, `copyCode(id)`)
- `task-box` — משימות מעשיות
- קישורים ל-MS Docs (או מקורות רלוונטיים) במקטע "קריאה מורחבת"
- פונקציה `completeLesson()` לווידוא סיום

**בדיקה דידקטית:**
- האם מטרות ברורות וברות השגה?
- האם הדוגמאות תואמות את WpfMaster.Demo ו/או את ה-scaffold?
- האם ה-task-box ממוקד וברור?
- האם המילון מסודר לפי יחידה ונכון במונחים טכניים?

---

### 6. טבלת מיפוי ניווט

| שיעור | Prev | Next |
|-------|------|------|
| lesson1_1 | — | lesson1_2 |
| lesson1_2 | lesson1_1 | lesson1_3 |
| lesson1_3 | lesson1_2 | lesson2_1 |
| … | … | … |
| lesson8_4 | lesson8_3 | — |

(הרחב לכל 8 היחידות לפי המבנה בפועל.)

---

### 7. סדר ביצוע מומלץ

1. עדכון `MainViewModel.InitializeGlossary()` — הוספת Unit 3–8.
2. עדכון `glossary-tooltip.js` — סנכרון GLOSSARY + תמיכה ביחידות 3–8.
3. הוספת `nav-bottom-bar` + `navPrev`/`navNext` לכל שיעור.
4. השלמת מילון מושגים בתוך שיעורים חסרים.
5. סקירת סימולציות — וידוא שיש מספיק ומתאים ליחידה.
6. בדיקה אחרונה — מילוי חוסרים, קישורים, עיצוב.

---

## פורמט כפתור סרגל תחתון (CSS לדוגמה)

```css
.nav-bottom-bar {
    display: flex;
    justify-content: space-between;
    align-items: center;
    position: sticky;
    bottom: 0;
    left: 0; right: 0;
    background: #0f172a;
    border-top: 1px solid #334155;
    padding: 16px 24px;
    margin-top: 32px;
}
.nav-prev, .nav-next {
    background: #1e293b;
    color: #94a3b8;
    border: 1px solid #334155;
    border-radius: 8px;
    padding: 10px 20px;
    cursor: pointer;
}
.nav-prev:hover:not(:disabled), .nav-next:hover:not(:disabled) {
    background: #334155;
    color: #f1f5f9;
}
.nav-prev:disabled, .nav-next:disabled {
    opacity: 0.5;
    cursor: not-allowed;
}
```

---

## קריטריוני הצלחה

- [ ] לכל שיעור יש סרגל תחתון עם כפתורי קדימה/אחורה.
- [ ] מילון (כפתור "מושגים") מציג ופותח חיפוש לפי כל היחידות 1–8.
- [ ] `glossary-tooltip.js` מסונכרן עם `InitializeGlossary()` עבור כל היחידות.
- [ ] לכל שיעור יש מילון מושגים מקומי, מטרות, why-card, task-box, העתקת קוד, קישורי MS Docs.
- [ ] אין חזרה מיותרת על סימולציות; לכל יחידה יש סימולציה מתאימה במקום נכון.
