-- Seed data for SIH
INSERT INTO role (role_name) VALUES
  ('ADMIN') ON CONFLICT DO NOTHING;

INSERT INTO department (dept_name) VALUES
  ('Computer Science'),
  ('Mechanical Engineering'),
  ('Electrical Engineering') ON CONFLICT DO NOTHING;

INSERT INTO course (dept_id, course_name, course_code)
SELECT d.dept_id, 'B.Tech ' || d.dept_name, 'BT-' || LEFT(d.dept_name,3)
FROM department d
ON CONFLICT DO NOTHING;

INSERT INTO library (title, author, isbn, copies) VALUES
  ('Introduction to Algorithms','Cormen','9780262033848',5)
ON CONFLICT DO NOTHING;