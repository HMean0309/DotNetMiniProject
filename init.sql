-- Tạo bảng Users
CREATE TABLE IF NOT EXISTS "Users" (
                                       "UserId" SERIAL PRIMARY KEY,
                                       "FullName" VARCHAR(100) NOT NULL,
    "Email" VARCHAR(100) UNIQUE NOT NULL
    );

-- Tạo bảng Tasks
CREATE TABLE IF NOT EXISTS "Tasks" (
                                       "TaskId" SERIAL PRIMARY KEY,
                                       "Title" VARCHAR(200) NOT NULL,
    "IsCompleted" BOOLEAN DEFAULT FALSE,
    "UserId" INT REFERENCES "Users"("UserId") ON DELETE CASCADE
    );

-- Chèn dữ liệu mẫu
INSERT INTO "Users" ("FullName", "Email") VALUES
('Tran Huu Nghia', 'nghia@example.com'),
('Nguyen Van A', 'a@example.com');

INSERT INTO "Tasks" ("Title", "IsCompleted", "UserId") VALUES
('Nghiên cứu .NET 8 Web API', false, 1),
('Setup Docker Database', true, 1),
('Làm Mini Project', false, 2);