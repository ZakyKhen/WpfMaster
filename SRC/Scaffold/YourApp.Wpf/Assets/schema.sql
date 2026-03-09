-- ╔══════════════════════════════════════════════════════╗
-- ║  schema.sql — הגדרת מסד הנתונים                     ║
-- ║  מתי רץ: פעם אחת בהפעלה הראשונה (DatabaseService)   ║
-- ╚══════════════════════════════════════════════════════╝

-- ═══ מה יש להגדיר כאן ═══
-- [1] טבלת Users  — חובה, אל תשנה!
-- [2] הטבלה הראשית של הפרויקט שלך — TODO Unit 4
-- [3] טבלות עזר נוספות (אופציונלי)
-- ראה שיעור 6.1 — SQLite: מה זה, למה, schema

-- ─── [1] Users — אל תשנה! ─────────────────────────────
CREATE TABLE IF NOT EXISTS Users (
    Id           INTEGER  PRIMARY KEY AUTOINCREMENT,
    Username     TEXT     NOT NULL UNIQUE,
    Email        TEXT     NOT NULL,
    PasswordHash TEXT     NOT NULL,
    Role         TEXT     NOT NULL DEFAULT 'User',  -- 'Admin' / 'User' / 'Guest'
    CreatedAt    DATETIME DEFAULT CURRENT_TIMESTAMP
);

-- ─── [2] הטבלה הראשית של הפרויקט שלך ─────────────────
-- TODO Unit 4: ענה על השאלות הבאות לפני שכותב:
--   מה שם הטבלה?       (לדוגמה: Books, Products, Patients)
--   אילו שדות יש לה?   (Id חובה!)
--   אילו שדות הם חובה? (NOT NULL)
--   האם יש ברירות מחדל? (DEFAULT 'active', DEFAULT 0)
--
-- דוגמה לפרויקט ספרייה:
-- CREATE TABLE IF NOT EXISTS Books (
--     Id          INTEGER  PRIMARY KEY AUTOINCREMENT,
--     Title       TEXT     NOT NULL,
--     Author      TEXT     NOT NULL,
--     Category    TEXT     NOT NULL DEFAULT 'כללי',
--     IsAvailable INTEGER  NOT NULL DEFAULT 1,   -- 1=פנוי, 0=מושאל
--     AddedAt     DATETIME DEFAULT CURRENT_TIMESTAMP
-- );
--
-- דוגמה לפרויקט חנות:
-- CREATE TABLE IF NOT EXISTS Products (
--     Id       INTEGER  PRIMARY KEY AUTOINCREMENT,
--     Name     TEXT     NOT NULL,
--     Category TEXT     NOT NULL DEFAULT '',
--     Price    REAL     NOT NULL DEFAULT 0,
--     Quantity INTEGER  NOT NULL DEFAULT 0,
--     Status   TEXT     NOT NULL DEFAULT 'active',
--     AddedAt  DATETIME DEFAULT CURRENT_TIMESTAMP
-- );

-- TODO Unit 4: כתוב כאן את הטבלה שלך:
CREATE TABLE IF NOT EXISTS YourTable (
    Id   INTEGER PRIMARY KEY AUTOINCREMENT
    -- TODO: הוסף עמודות כאן
);
