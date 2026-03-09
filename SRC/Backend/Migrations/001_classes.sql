-- Run this in Supabase SQL Editor to create classes table and add class_id to users
-- Migration: 001_classes

-- 1. Create classes table
CREATE TABLE IF NOT EXISTS classes (
  id BIGSERIAL PRIMARY KEY,
  name TEXT NOT NULL,
  class_code TEXT UNIQUE,
  teacher_id INTEGER REFERENCES users(id),
  created_at TIMESTAMPTZ DEFAULT NOW()
);

-- 2. Add class_id to users (for student-class association)
DO $$
BEGIN
  IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_schema='public' AND table_name='users' AND column_name='class_id') THEN
    ALTER TABLE users ADD COLUMN class_id INTEGER REFERENCES classes(id);
  END IF;
END $$;

-- Optional: Add Teacher role. Run separately if your roles table supports it:
-- INSERT INTO roles (role_name) VALUES ('Teacher');
