-- SQL Script for WPF Learning System (Supabase/PostgreSQL)

-- 1. Create Lookup Tables
CREATE TABLE Roles (
    id SERIAL PRIMARY KEY,
    role_name VARCHAR(50) UNIQUE NOT NULL
);

CREATE TABLE PhonePrefixes (
    id SERIAL PRIMARY KEY,
    prefix VARCHAR(5) UNIQUE NOT NULL
);

CREATE TABLE NotificationProviders (
    id SERIAL PRIMARY KEY,
    name VARCHAR(50) UNIQUE NOT NULL
);

CREATE TABLE ErrorTypes (
    id SERIAL PRIMARY KEY,
    type_name VARCHAR(50) UNIQUE NOT NULL
);

CREATE TABLE Categories (
    id SERIAL PRIMARY KEY,
    category_name VARCHAR(100) UNIQUE NOT NULL
);

CREATE TABLE Genders (
    id SERIAL PRIMARY KEY,
    gender_name VARCHAR(20) UNIQUE NOT NULL
);

CREATE TABLE Chapters (
    id SERIAL PRIMARY KEY,
    chapter_name VARCHAR(200) NOT NULL,
    sort_order INT DEFAULT 0
);

-- 2. Create Main Tables
CREATE TABLE Users (
    id SERIAL PRIMARY KEY,
    username VARCHAR(50) UNIQUE NOT NULL,
    password_hash TEXT,
    email VARCHAR(100),
    phone_prefix_id INT REFERENCES PhonePrefixes(id),
    phone_number VARCHAR(15),
    gender_id INT REFERENCES Genders(id),
    birth_date DATE,
    provider VARCHAR(20) DEFAULT 'Local', -- Local, Google, GitHub
    provider_id TEXT,
    role_id INT REFERENCES Roles(id) NOT NULL,
    class_id INT, -- Will be defined later to avoid circular dependency
    created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE Classes (
    id SERIAL PRIMARY KEY,
    class_name VARCHAR(100) NOT NULL,
    teacher_id INT REFERENCES Users(id)
);

-- Update Users table to add Foreign Key to Classes
ALTER TABLE Users ADD CONSTRAINT fk_user_class FOREIGN KEY (class_id) REFERENCES Classes(id);

CREATE TABLE Lessons (
    id SERIAL PRIMARY KEY,
    title VARCHAR(200) NOT NULL,
    chapter_id INT REFERENCES Chapters(id),
    sort_order INT DEFAULT 0,
    description TEXT,
    content_path TEXT
);

CREATE TABLE StudentProgress (
    id SERIAL PRIMARY KEY,
    user_id INT REFERENCES Users(id) ON DELETE CASCADE,
    lesson_id INT REFERENCES Lessons(id) ON DELETE CASCADE,
    status VARCHAR(20) DEFAULT 'InProgress', -- InProgress, Completed
    start_time TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    last_updated TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    ut_attempts INT DEFAULT 0
);

CREATE TABLE StudentDifficulty (
    id SERIAL PRIMARY KEY,
    user_id INT REFERENCES Users(id) ON DELETE CASCADE,
    lesson_id INT REFERENCES Lessons(id) ON DELETE CASCADE,
    error_type_id INT REFERENCES ErrorTypes(id),
    error_message TEXT,
    timestamp TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE UserNotificationPreferences (
    id SERIAL PRIMARY KEY,
    user_id INT REFERENCES Users(id) ON DELETE CASCADE,
    provider_id INT REFERENCES NotificationProviders(id),
    is_enabled BOOLEAN DEFAULT TRUE
);

CREATE TABLE NotificationLogs (
    id SERIAL PRIMARY KEY,
    recipient_id INT REFERENCES Users(id),
    provider_id INT REFERENCES NotificationProviders(id),
    message_subject TEXT,
    message_body TEXT,
    sent_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    status VARCHAR(20) DEFAULT 'Sent' -- Sent, Failed, Read
);

CREATE TABLE InventoryItems (
    id SERIAL PRIMARY KEY,
    name VARCHAR(200) NOT NULL,
    category_id INT REFERENCES Categories(id),
    price DECIMAL(10, 2),
    stock INT DEFAULT 0
);

-- 3. Seed Initial Data
INSERT INTO Roles (role_name) VALUES ('Admin'), ('Teacher'), ('Student');
INSERT INTO Genders (gender_name) VALUES ('Male'), ('Female'), ('Other');
INSERT INTO PhonePrefixes (prefix) VALUES ('050'), ('052'), ('053'), ('054'), ('055'), ('058');
INSERT INTO NotificationProviders (name) VALUES ('Email'), ('WhatsApp'), ('Push');
INSERT INTO ErrorTypes (type_name) VALUES ('Exception'), ('Logic'), ('UI');

-- Add Initial Admin (zaky)
-- Note: password_hash should be properly hashed in production. 
-- For now, we seed it with the requested password.
INSERT INTO Users (username, password_hash, role_id) 
VALUES ('zaky', 'adminbzk003', (SELECT id FROM Roles WHERE role_name = 'Admin'));
