-- Add Teacher role (id=4). Run in Supabase SQL Editor.
INSERT INTO roles (id, role_name)
SELECT 4, 'Teacher'
WHERE NOT EXISTS (SELECT 1 FROM roles WHERE id = 4);
