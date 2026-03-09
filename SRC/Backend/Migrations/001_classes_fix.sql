-- אם הטבלה כבר קיימת עם class_name — הוסף עמודות חסרות או שנה שם
-- הרץ ב-Supabase SQL Editor

-- אם יש class_name אבל אין name — שנה
DO $$
BEGIN
  IF EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='classes' AND column_name='class_name')
     AND NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='classes' AND column_name='name') THEN
    ALTER TABLE classes RENAME COLUMN class_name TO name;
  END IF;
  IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='classes' AND column_name='class_code') THEN
    ALTER TABLE classes ADD COLUMN class_code TEXT UNIQUE;
  END IF;
END $$;
