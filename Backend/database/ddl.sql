-- PostgreSQL DDL for SIH schema (Neon compatible)
-- Usage: psql "<neon_connection_string>" -f ddl.sql

CREATE EXTENSION IF NOT EXISTS "uuid-ossp";

DO $$ BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_type WHERE typname = 'payment_status_enum') THEN
        CREATE TYPE payment_status_enum AS ENUM ('PENDING','PAID','FAILED','REFUNDED');
    END IF;
END $$;

CREATE TABLE IF NOT EXISTS "user" (
    user_id            BIGSERIAL PRIMARY KEY,
    full_name          VARCHAR(200) NOT NULL,
    email              VARCHAR(200) NOT NULL UNIQUE,
    dob                DATE,
    password_hash      TEXT NOT NULL,
    is_active          BOOLEAN NOT NULL DEFAULT TRUE,
    created_at         TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at         TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE IF NOT EXISTS contact_details (
    contact_id     BIGSERIAL PRIMARY KEY,
    user_id        BIGINT NOT NULL REFERENCES "user"(user_id) ON DELETE CASCADE,
    contact_type   VARCHAR(50) NOT NULL,
    contact_value  VARCHAR(200) NOT NULL,
    is_primary     BOOLEAN NOT NULL DEFAULT FALSE
);

CREATE TABLE IF NOT EXISTS role (
    role_id     BIGSERIAL PRIMARY KEY,
    role_name   VARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS user_role (
    user_role_id BIGSERIAL PRIMARY KEY,
    user_id      BIGINT NOT NULL REFERENCES "user"(user_id) ON DELETE CASCADE,
    role_id      BIGINT NOT NULL REFERENCES role(role_id) ON DELETE CASCADE,
    UNIQUE (user_id, role_id)
);

CREATE TABLE IF NOT EXISTS department (
    dept_id     BIGSERIAL PRIMARY KEY,
    dept_name   VARCHAR(150) NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS course (
    course_id    BIGSERIAL PRIMARY KEY,
    dept_id      BIGINT NOT NULL REFERENCES department(dept_id) ON DELETE RESTRICT,
    course_name  VARCHAR(150) NOT NULL,
    course_code  VARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS subject (
    subject_code   VARCHAR(50) PRIMARY KEY,
    course_id      BIGINT NOT NULL REFERENCES course(course_id) ON DELETE CASCADE,
    subject_name   VARCHAR(150) NOT NULL,
    credits        INT NOT NULL
);

CREATE TABLE IF NOT EXISTS student (
    student_id     BIGSERIAL PRIMARY KEY,
    user_id        BIGINT NOT NULL REFERENCES "user"(user_id) ON DELETE CASCADE,
    dept_id        BIGINT NOT NULL REFERENCES department(dept_id) ON DELETE RESTRICT,
    course_id      BIGINT NOT NULL REFERENCES course(course_id) ON DELETE RESTRICT,
    admission_date DATE,
    verified       BOOLEAN NOT NULL DEFAULT FALSE
);

CREATE TABLE IF NOT EXISTS guardian (
    guardian_id  BIGSERIAL PRIMARY KEY,
    student_id   BIGINT NOT NULL REFERENCES student(student_id) ON DELETE CASCADE,
    name         VARCHAR(150) NOT NULL,
    relationship VARCHAR(50) NOT NULL,
    mobile       VARCHAR(30),
    address      TEXT
);

CREATE TABLE IF NOT EXISTS admission (
    admission_id BIGSERIAL PRIMARY KEY,
    full_name    VARCHAR(200) NOT NULL,
    email        VARCHAR(200) NOT NULL,
    dob          DATE,
    contact_no   VARCHAR(30),
    address      TEXT,
    dept_id      BIGINT NOT NULL REFERENCES department(dept_id) ON DELETE RESTRICT,
    course_id    BIGINT NOT NULL REFERENCES course(course_id) ON DELETE RESTRICT,
    applied_on   DATE NOT NULL DEFAULT CURRENT_DATE,
    verified     BOOLEAN NOT NULL DEFAULT FALSE,
    confirmed    BOOLEAN NOT NULL DEFAULT FALSE,
    created_at   TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at   TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE IF NOT EXISTS hostel (
    hostel_id   BIGSERIAL PRIMARY KEY,
    hostel_name VARCHAR(150) NOT NULL,
    type        VARCHAR(50) NOT NULL
);

CREATE TABLE IF NOT EXISTS room (
    room_id          BIGSERIAL PRIMARY KEY,
    hostel_id        BIGINT NOT NULL REFERENCES hostel(hostel_id) ON DELETE CASCADE,
    room_no          VARCHAR(50) NOT NULL,
    capacity         INT NOT NULL,
    occupancy_status VARCHAR(50) NOT NULL
);

CREATE TABLE IF NOT EXISTS hostel_allocation (
    allocation_id BIGSERIAL PRIMARY KEY,
    student_id    BIGINT NOT NULL REFERENCES student(student_id) ON DELETE CASCADE,
    hostel_id     BIGINT NOT NULL REFERENCES hostel(hostel_id) ON DELETE CASCADE,
    room_id       BIGINT NOT NULL REFERENCES room(room_id) ON DELETE CASCADE,
    start_date    DATE NOT NULL,
    end_date      DATE,
    status        VARCHAR(50) NOT NULL,
    created_at    TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at    TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    UNIQUE (room_id, start_date)
);

CREATE TABLE IF NOT EXISTS fees (
    fee_id         BIGSERIAL PRIMARY KEY,
    student_id     BIGINT NOT NULL REFERENCES student(student_id) ON DELETE CASCADE,
    fee_type       VARCHAR(100) NOT NULL,
    amount         NUMERIC(12,2) NOT NULL,
    paid_on        DATE,
    receipt_no     VARCHAR(100),
    payment_status payment_status_enum NOT NULL DEFAULT 'PENDING',
    payment_mode   VARCHAR(50),
    created_at     TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at     TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE IF NOT EXISTS library (
    book_id BIGSERIAL PRIMARY KEY,
    title   VARCHAR(200) NOT NULL,
    author  VARCHAR(150),
    isbn    VARCHAR(50) UNIQUE,
    copies  INT NOT NULL DEFAULT 0
);

CREATE TABLE IF NOT EXISTS book_issue (
    issue_id    BIGSERIAL PRIMARY KEY,
    book_id     BIGINT NOT NULL REFERENCES library(book_id) ON DELETE CASCADE,
    user_id     BIGINT NOT NULL REFERENCES "user"(user_id) ON DELETE CASCADE,
    issue_date  DATE NOT NULL DEFAULT CURRENT_DATE,
    return_date DATE,
    status      VARCHAR(50) NOT NULL
);

CREATE TABLE IF NOT EXISTS exam (
    exam_id         BIGSERIAL PRIMARY KEY,
    dept_id         BIGINT NOT NULL REFERENCES department(dept_id) ON DELETE RESTRICT,
    subject_code    VARCHAR(50) NOT NULL REFERENCES subject(subject_code) ON DELETE RESTRICT,
    exam_type       VARCHAR(50) NOT NULL,
    assessment_type VARCHAR(50) NOT NULL,
    max_marks       INT NOT NULL,
    exam_date       DATE NOT NULL,
    created_by      BIGINT NOT NULL REFERENCES "user"(user_id) ON DELETE RESTRICT,
    created_at      TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at      TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE IF NOT EXISTS result (
    result_id  BIGSERIAL PRIMARY KEY,
    exam_id    BIGINT NOT NULL REFERENCES exam(exam_id) ON DELETE CASCADE,
    student_id BIGINT NOT NULL REFERENCES student(student_id) ON DELETE CASCADE,
    marks      INT NOT NULL,
    grade      VARCHAR(10) NOT NULL
);

CREATE INDEX IF NOT EXISTS idx_user_email ON "user"(email);
CREATE INDEX IF NOT EXISTS idx_student_user ON student(user_id);
CREATE INDEX IF NOT EXISTS idx_subject_course ON subject(course_id);
CREATE INDEX IF NOT EXISTS idx_course_dept ON course(dept_id);
CREATE INDEX IF NOT EXISTS idx_exam_subject ON exam(subject_code);

CREATE OR REPLACE FUNCTION set_timestamp() RETURNS trigger AS $$
BEGIN
  NEW.updated_at = NOW();
  RETURN NEW;
END;
$$ LANGUAGE plpgsql;

DO $$
BEGIN
  IF NOT EXISTS (SELECT 1 FROM pg_trigger WHERE tgname = 'set_timestamp_user') THEN
    CREATE TRIGGER set_timestamp_user BEFORE UPDATE ON "user"
    FOR EACH ROW EXECUTE FUNCTION set_timestamp();
  END IF;
END $$;

DO $$
DECLARE r RECORD;
BEGIN
  FOR r IN SELECT tablename FROM pg_tables WHERE schemaname = 'public' AND tablename IN (
    'admission','hostel_allocation','fees','exam'
  ) LOOP
    EXECUTE format('CREATE TRIGGER set_timestamp_%I BEFORE UPDATE ON %I FOR EACH ROW EXECUTE FUNCTION set_timestamp();', r.tablename, r.tablename);
  END LOOP;
END $$;