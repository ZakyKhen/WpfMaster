-- Add class_id column to users table (for student-class association)
-- Run this in Supabase Dashboard: SQL Editor > New query > Paste & Run
-- Prerequisite: Run 001_classes.sql first (classes table must exist)

DO $$
BEGIN
  IF NOT EXISTS (
    SELECT 1 FROM information_schema.columns 
    WHERE table_schema = 'public' 
      AND table_name = 'users' 
      AND column_name = 'class_id'
  ) THEN
    ALTER TABLE users ADD COLUMN class_id INTEGER REFERENCES classes(id);
    RAISE NOTICE 'Column class_id added to users';
  ELSE
    RAISE NOTICE 'Column class_id already exists';
  END IF;
END $$;
