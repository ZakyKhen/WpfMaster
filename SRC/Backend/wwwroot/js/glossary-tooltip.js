/**
 * glossary-tooltip.js
 * ════════════════════════════════════════════════════════
 * מדגיש מושגי מפתח בשיעורי HTML ומוסיף Tooltip + קישור למילון WPF
 *
 * שימוש: הוסף <script src="/js/glossary-tooltip.js"></script>
 * לכל שיעור.
 *
 * ניתן גם לסמן מושגים ידנית: <term>Grid</term>
 * ════════════════════════════════════════════════════════
 */

// ════════════════════════════════════════════════════════
// מאגר המונחים — חייב להיות מסונכרן עם InitializeGlossary()
// ════════════════════════════════════════════════════════
const GLOSSARY = {
    // Unit 1 — יסודות WPF
    "WPF": {
        def: "Windows Presentation Foundation — מסגרת עבודה של Microsoft לבניית ממשקי משתמש עשירים.",
        unit: "Unit 1", lessonId: 101
    },
    "XAML": {
        def: "שפת סימון מבוססת XML לתיאור ממשקי WPF באופן דקלרטיבי.",
        unit: "Unit 1", lessonId: 103
    },
    "Code-Behind": {
        def: "קובץ C# המצורף לקובץ XAML ומכיל את לוגיקת ה-View.",
        unit: "Unit 1", lessonId: 102
    },
    "Dependency Property": {
        def: "מאפיין מיוחד ב-WPF התומך ב-Binding, Animation ו-Styles.",
        unit: "Unit 1", lessonId: 103
    },
    "Attached Property": {
        def: "מאפיין המוגדר בקלאס אחד אך מוחל על קלאס אחר — כמו Grid.Row.",
        unit: "Unit 1", lessonId: 103
    },
    "INotifyPropertyChanged": {
        def: "ממשק המאפשר ל-ViewModel להודיע ל-UI על שינויים במאפיינים.",
        unit: "Unit 1", lessonId: 101
    },
    "MVVM": {
        def: "Model-View-ViewModel — תבנית ארכיטקטורה המפרידה UI מלוגיקה.",
        unit: "Unit 1", lessonId: 101
    },
    "Data Binding": {
        def: "חיבור אוטומטי בין מאפיין ב-UI לנתון ב-ViewModel.",
        unit: "Unit 1", lessonId: 101
    },
    "RelayCommand": {
        def: "מימוש של ICommand המחבר לחיצה על כפתור לפעולה ב-ViewModel.",
        unit: "Unit 1", lessonId: 101
    },
    "ObservableCollection": {
        def: "רשימה שמודיעה ל-UI על הוספה/הסרת פריטים אוטומטית.",
        unit: "Unit 1", lessonId: 101
    },
    "DataContext": {
        def: "הנתון (לרוב ViewModel) אליו ה-View מחובר דרך Binding.",
        unit: "Unit 1", lessonId: 101
    },
    "Converter": {
        def: "קלאס המתרגם ערך ממקור Binding לפורמט אחר עבור ה-UI.",
        unit: "Unit 1", lessonId: 101
    },
    "SQLite": {
        def: "מסד נתונים קל-משקל המאוחסן בקובץ יחיד — אידיאלי לאפליקציות Desktop.",
        unit: "Unit 1", lessonId: 101
    },
    "DataGrid": {
        def: "רכיב WPF להצגת נתונים בטבלה עם מיון, עריכה וסינון.",
        unit: "Unit 1", lessonId: 101
    },
    "BCrypt": {
        def: "אלגוריתם hashing לסיסמאות — מאובטח נגד התקפות brute force.",
        unit: "Unit 1", lessonId: 101
    },
    "NavigationService": {
        def: "שירות ניווט בין מסכים ב-MVVM — מחליף את CurrentView.",
        unit: "Unit 1", lessonId: 101
    },
    // Unit 2 — Layout
    "Layout": {
        def: "הדרך שבה WPF מארגנת ומציבה רכיבים על המסך — Panels, Grid, DockPanel וכו'.",
        unit: "Unit 2", lessonId: 200
    },
    "Grid": {
        def: "קונטיינר WPF המחלק את המסך לשורות ועמודות — הגמיש ביותר.",
        unit: "Unit 2", lessonId: 201
    },
    "ColumnSpan": {
        def: "מאפיין המאפשר לרכיב לתפוס מספר עמודות ב-Grid.",
        unit: "Unit 2", lessonId: 201
    },
    "RowSpan": {
        def: "מאפיין המאפשר לרכיב לתפוס מספר שורות ב-Grid.",
        unit: "Unit 2", lessonId: 201
    },
    "DockPanel": {
        def: "קונטיינר המצמיד רכיבים לצדדים — Top, Bottom, Left, Right.",
        unit: "Unit 2", lessonId: 202
    },
    "StackPanel": {
        def: "קונטיינר המסדר רכיבים בשורה — אנכית או אופקית.",
        unit: "Unit 2", lessonId: 202
    },
    "WrapPanel": {
        def: "קונטיינר שעוטף רכיבים לשורה הבאה כשאין מקום.",
        unit: "Unit 2", lessonId: 202
    },
    "ResourceDictionary": {
        def: "מאגר משאבים משותפים — צבעים, ברשים, סגנונות הנגישים מכל מקום.",
        unit: "Unit 2", lessonId: 203
    },
    "StaticResource": {
        def: "הפניה למשאב שנקבע פעם אחת בזמן טעינה ולא משתנה.",
        unit: "Unit 2", lessonId: 203
    },
    "DynamicResource": {
        def: "הפניה למשאב שמתעדכנת אוטומטית כאשר המשאב משתנה בזמן ריצה.",
        unit: "Unit 2", lessonId: 203
    },
    "Style": {
        def: "אוסף Setter המגדיר מראה אחיד לסוג רכיב מסוים.",
        unit: "Unit 2", lessonId: 203
    },
    "Margin": {
        def: "רווח חיצוני בין הרכיב לרכיבים סביבו.",
        unit: "Unit 2", lessonId: 204
    },
    "Padding": {
        def: "ריפוד פנימי בין גבול הרכיב לתוכן שבתוכו.",
        unit: "Unit 2", lessonId: 204
    },
    "Trigger": {
        def: "מנגנון XAML שמשנה מאפיין או Style בהתאם לתנאי.",
        unit: "Unit 2", lessonId: 203
    },
    "LastChildFill": {
        def: "מאפיין של DockPanel — הילד האחרון ממלא את כל השטח הנותר.",
        unit: "Unit 2", lessonId: 202
    },
    // Common technical terms
    "Auto": {
        def: "ערך גודל ב-Grid — תופס בדיוק את גודל התוכן שבתוכו.",
        unit: "Unit 2", lessonId: 201
    },
    "Star (*)": {
        def: "ערך גודל ב-Grid — מחלק את השטח הנותר בצורה יחסית.",
        unit: "Unit 2", lessonId: 201
    },
    "ICommand": {
        def: "ממשק ב-WPF לחיבור פעולה (Execute) ותנאי הפעלה (CanExecute).",
        unit: "Unit 5", lessonId: 502
    },
    // Unit 3 — Styles & Resources
    "ControlTemplate": {
        def: "מבנה ויזואלי מלא של רכיב — מאפשר לשנות לחלוטין את מראה Button, CheckBox וכו'.",
        unit: "Unit 3", lessonId: 302
    },
    "Theme": {
        def: "ערכת צבעים ומשאבים — DarkTheme, LightTheme. מוחלפת ב-Runtime.",
        unit: "Unit 3", lessonId: 303
    },
    // Unit 4 — Data Binding
    "TwoWay": {
        def: "מצב Binding — UI↔ViewModel. שינוי בשני הכיוונים מתעדכן אוטומטית.",
        unit: "Unit 4", lessonId: 401
    },
    "OneWay": {
        def: "מצב Binding — ViewModel→UI בלבד. שינוי ב-ViewModel מעדכן את ה-UI.",
        unit: "Unit 4", lessonId: 401
    },
    "UpdateSourceTrigger": {
        def: "מתי ה-ViewModel מתעדכן — LostFocus, PropertyChanged, Explicit.",
        unit: "Unit 4", lessonId: 401
    },
    "IValueConverter": {
        def: "ממשק להמרת ערך מ-Binding — Convert ו-ConvertBack.",
        unit: "Unit 4", lessonId: 403
    },
    "Validation": {
        def: "אימות נתונים — שגיאות מוצגות ב-UI, כפתור כבוי עד שהכל תקין.",
        unit: "Unit 4", lessonId: 504
    },
    // Unit 5 — MVVM
    "Model": {
        def: "שכבת הנתונים — מחלקות כמו User, Product. אין לוגיקת UI.",
        unit: "Unit 5", lessonId: 501
    },
    "View": {
        def: "קבצי XAML — הממשק הגרפי. מחובר ל-ViewModel דרך DataContext.",
        unit: "Unit 5", lessonId: 501
    },
    "ViewModel": {
        def: "מחבר View ל-Model — Properties, Commands, לוגיקה עסקית.",
        unit: "Unit 5", lessonId: 501
    },
    "CanExecute": {
        def: "תנאי הפעלה של Command — כשמחזיר false הכפתור מושבת.",
        unit: "Unit 5", lessonId: 502
    },
    // Unit 6 — SQLite
    "schema.sql": {
        def: "קובץ SQL שמגדיר מבנה טבלאות — CREATE TABLE. רצים בהפעלה ראשונה.",
        unit: "Unit 6", lessonId: 601
    },
    "Connected Mode": {
        def: "חיבור פתוח ל-DB — Open, ExecuteNonQuery, סגירה. מתאים ל-Insert/Update/Delete.",
        unit: "Unit 6", lessonId: 602
    },
    "Disconnected Mode": {
        def: "טעינת נתונים לרשימה, סגירת החיבור. ExecuteReader + Map לאובייקטים.",
        unit: "Unit 6", lessonId: 603
    },
    "ExecuteReader": {
        def: "מריץ SELECT ומחזיר DataReader — קריאת שורות עם Read().",
        unit: "Unit 6", lessonId: 603
    },
    "ExecuteNonQuery": {
        def: "מריץ INSERT/UPDATE/DELETE. מחזיר מספר שורות שהושפעו.",
        unit: "Unit 6", lessonId: 602
    },
    "Parameters": {
        def: "משתנים מקוממים ב-SQL ($id, $name) — מונע SQL Injection.",
        unit: "Unit 6", lessonId: 602
    },
    "CRUD": {
        def: "Create, Read, Update, Delete — ארבע הפעולות הבסיסיות על נתונים.",
        unit: "Unit 6", lessonId: 604
    },
    // Unit 7 — אבטחה
    "Role": {
        def: "תפקיד המשתמש — Guest, User, Admin. תפריט דינמי לפי Role.",
        unit: "Unit 7", lessonId: 701
    },
    "Hash": {
        def: "ערך מקודד מהסיסמה — לא ניתן להפוך חזרה. BCrypt מייצר Hash.",
        unit: "Unit 7", lessonId: 702
    },
    "Salt": {
        def: "ערך אקראי שמוסיפים לפני Hashing — מונע Rainbow Tables.",
        unit: "Unit 7", lessonId: 702
    },
    "Clean Code": {
        def: "קוד קריא, מתועד — XML Comments, שמות ברורים, פונקציות קצרות.",
        unit: "Unit 7", lessonId: 703
    },
    "Exception Handling": {
        def: "try-catch — תפיסת שגיאות. לא להציג Stack Trace למשתמש.",
        unit: "Unit 7", lessonId: 703
    },
    // Unit 8 — פרויקט
    "Scaffold": {
        def: "שלד פרויקט מוכן — מבנה תיקיות, קבצי .csproj, XAML בסיסי.",
        unit: "Unit 8", lessonId: 801
    },
    "setup.ps1": {
        def: "סקריפט PowerShell שמשנה את שם הפרויקט.",
        unit: "Unit 8", lessonId: 801
    },
    "End-to-End": {
        def: "זרימה מלאה — כניסה → Dashboard → מסך נתונים → שמירה מה-DB.",
        unit: "Unit 8", lessonId: 804
    },
};

// ════════════════════════════════════════════════════════
// יצירת Tooltip
// ════════════════════════════════════════════════════════
let tooltip = null;
let hideTimeout = null;

function createTooltip() {
    const t = document.createElement('div');
    t.id = 'glossary-tooltip';
    t.style.cssText = `
        position: fixed;
        z-index: 99999;
        max-width: 300px;
        background: #1E3A5F;
        border: 1px solid #3B82F6;
        border-radius: 10px;
        padding: 12px 14px;
        box-shadow: 0 8px 32px rgba(0,0,0,0.5);
        pointer-events: none;
        opacity: 0;
        transition: opacity 0.2s ease;
        font-family: 'Segoe UI', sans-serif;
        direction: rtl;
    `;
    document.body.appendChild(t);
    return t;
}

function showTooltip(term, entry, x, y) {
    if (!tooltip) tooltip = createTooltip();
    clearTimeout(hideTimeout);

    const unitColor = getUnitColor(entry.unit);
    tooltip.innerHTML = `
        <div style="display:flex; justify-content:space-between; align-items:center; margin-bottom:6px;">
            <span style="color:#60A5FA; font-weight:bold; font-size:14px;">${term}</span>
            <span style="background:${unitColor}22; color:${unitColor};
                         font-size:10px; padding:2px 8px; border-radius:8px;">${entry.unit}</span>
        </div>
        <div style="color:#CBD5E1; font-size:12px; line-height:1.5;">${entry.def}</div>
        <div style="margin-top:8px; color:#475569; font-size:11px;">לחץ לפתוח במילון →</div>
    `;

    // Position near cursor, avoid edges
    const vw = window.innerWidth, vh = window.innerHeight;
    let left = x + 14, top = y + 14;
    if (left + 310 > vw) left = x - 320;
    if (top + 130 > vh) top = y - 140;

    tooltip.style.left = left + 'px';
    tooltip.style.top  = top  + 'px';
    tooltip.style.opacity = '1';
}

function hideTooltip(fast = false) {
    if (!tooltip) return;
    hideTimeout = setTimeout(() => {
        if (tooltip) tooltip.style.opacity = '0';
    }, fast ? 0 : 300);
}

// ════════════════════════════════════════════════════════
// שליחת הודעה ל-WPF (WebView2 bridge)
// ════════════════════════════════════════════════════════
function openInGlossary(term) {
    const msg = JSON.stringify({ type: 'OPEN_GLOSSARY_TERM', term });
    if (window.chrome?.webview) {
        window.chrome.webview.postMessage(msg);
    } else {
        // Fallback — dev mode in browser
        console.log('[Glossary] OPEN_GLOSSARY_TERM:', term);
        alert(`📚 מילון: ${term}\n\n${GLOSSARY[term]?.def ?? 'לא נמצא'}`);
    }
}

// ════════════════════════════════════════════════════════
// עיבוד <term> tags — ידני על ידי מחבר השיעור
// ════════════════════════════════════════════════════════
function processTags() {
    document.querySelectorAll('term').forEach(el => {
        const termText = el.textContent.trim();
        const entry = findEntry(termText);
        if (!entry) return;
        styleTermElement(el, termText, entry);
    });
}

// ════════════════════════════════════════════════════════
// עיבוד אוטומטי — מחפש מונחים בטקסט
// ════════════════════════════════════════════════════════
function autoHighlight() {
    const skipTags = new Set(['SCRIPT','STYLE','CODE','PRE','A','TERM','H1','H2','H3','BUTTON']);
    const terms = Object.keys(GLOSSARY).sort((a, b) => b.length - a.length); // ארוכים קודם

    function walkNode(node) {
        if (node.nodeType === Node.ELEMENT_NODE) {
            if (skipTags.has(node.tagName)) return;
            if (node.hasAttribute('data-glossary-processed')) return;
            Array.from(node.childNodes).forEach(walkNode);
        } else if (node.nodeType === Node.TEXT_NODE) {
            const parent = node.parentElement;
            if (!parent || skipTags.has(parent.tagName)) return;
            if (parent.classList?.contains('glossary-term')) return;

            let text = node.textContent;
            let matched = false;

            for (const term of terms) {
                // Case-sensitive exact match (לא בתוך מילה אחרת)
                const regex = new RegExp(`(?<![\\w\\u0590-\\u05FF])(${escapeReg(term)})(?![\\w\\u0590-\\u05FF])`, 'g');
                if (regex.test(text)) {
                    matched = true;
                    break;
                }
            }

            if (!matched) return;

            // מחלק את הטקסט ומכניס spans
            const frag = document.createDocumentFragment();
            let remaining = text;

            while (remaining.length > 0) {
                let bestIdx = -1, bestLen = 0, bestTerm = null;

                for (const term of terms) {
                    const regex = new RegExp(`(?<![\\w\\u0590-\\u05FF])(${escapeReg(term)})(?![\\w\\u0590-\\u05FF])`, 'g');
                    let m;
                    while ((m = regex.exec(remaining)) !== null) {
                        if (bestIdx === -1 || m.index < bestIdx ||
                            (m.index === bestIdx && term.length > bestLen)) {
                            bestIdx = m.index;
                            bestLen = term.length;
                            bestTerm = term;
                        }
                        break;
                    }
                }

                if (bestTerm === null) {
                    frag.appendChild(document.createTextNode(remaining));
                    break;
                }

                if (bestIdx > 0)
                    frag.appendChild(document.createTextNode(remaining.slice(0, bestIdx)));

                const span = document.createElement('span');
                span.textContent = remaining.slice(bestIdx, bestIdx + bestLen);
                styleTermElement(span, bestTerm, GLOSSARY[bestTerm]);
                frag.appendChild(span);

                remaining = remaining.slice(bestIdx + bestLen);
            }

            parent.replaceChild(frag, node);
        }
    }

    // סמן אזורים שכבר עובדו
    document.querySelectorAll('.sim-box, .sim-preview, #sandbox').forEach(el => {
        el.setAttribute('data-glossary-processed', '1');
    });

    walkNode(document.body);
}

function getUnitColor(unit) {
    const colors = { 'Unit 1':'#10b981','Unit 2':'#3b82f6','Unit 3':'#8b5cf6','Unit 4':'#ec4899','Unit 5':'#f59e0b','Unit 6':'#14b8a6','Unit 7':'#ef4444','Unit 8':'#6366f1' };
    return colors[unit] || '#64748b';
}
function styleTermElement(el, term, entry) {
    el.classList.add('glossary-term');
    const unitColor = getUnitColor(entry.unit);
    el.style.cssText = `
        color: ${unitColor};
        border-bottom: 1px dashed ${unitColor}88;
        cursor: pointer;
        font-weight: 600;
        transition: color 0.15s;
    `;
    el.title = ''; // ביטול native tooltip

    let showTimer = null;

    el.addEventListener('mouseenter', (e) => {
        showTimer = setTimeout(() => showTooltip(term, entry, e.clientX, e.clientY), 400);
    });
    el.addEventListener('mousemove', (e) => {
        if (tooltip && tooltip.style.opacity === '1') {
            const vw = window.innerWidth;
            let left = e.clientX + 14;
            if (left + 310 > vw) left = e.clientX - 320;
            tooltip.style.left = left + 'px';
            tooltip.style.top  = (e.clientY + 14) + 'px';
        }
    });
    el.addEventListener('mouseleave', () => {
        clearTimeout(showTimer);
        hideTooltip();
    });
    el.addEventListener('click', (e) => {
        e.preventDefault();
        e.stopPropagation();
        hideTooltip(true);
        openInGlossary(term);
    });
    el.addEventListener('mouseenter', () => {
        el.style.color = '#FFFFFF';
    });
    el.addEventListener('mouseleave', () => {
        el.style.color = getUnitColor(entry.unit);
    });
}

function findEntry(text) {
    return GLOSSARY[text] || GLOSSARY[text.trim()] || null;
}

function escapeReg(s) {
    return s.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
}

// ════════════════════════════════════════════════════════
// CSS גלובלי
// ════════════════════════════════════════════════════════
function injectStyles() {
    const style = document.createElement('style');
    style.textContent = `
        term {
            display: inline;
        }
        .glossary-term:hover {
            color: #FFFFFF !important;
        }
        #glossary-tooltip {
            line-height: 1.5;
        }
    `;
    document.head.appendChild(style);
}

// ════════════════════════════════════════════════════════
// אתחול
// ════════════════════════════════════════════════════════
function init() {
    injectStyles();
    processTags();      // עיבוד <term> tags
    autoHighlight();    // הדגשה אוטומטית
}

if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', init);
} else {
    init();
}
