-- Add created_at if missing. Run in Supabase SQL Editor.
DO $$
BEGIN
  IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='classes' AND column_name='created_at') THEN
    ALTER TABLE classes ADD COLUMN created_at TIMESTAMPTZ DEFAULT NOW();
  END IF;
END $$;
