-- 1. СТВОРЕННЯ БАЗИ ДАНИХ
-- Якщо база з таким ім'ям уже існує, ми її видаляємо, щоб перестворити чистою
IF EXISTS (SELECT name FROM sys.databases WHERE name = N'DSS_Lab')
BEGIN
    ALTER DATABASE DSS_Lab SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE DSS_Lab;
END
GO

CREATE DATABASE DSS_Lab;
GO

USE DSS_Lab;
GO

-- 2. СТВОРЕННЯ ТАБЛИЦЬ

-- Таблиця Експертів (Особи, що приймають рішення)
CREATE TABLE LPR (
    LPR_id INT IDENTITY(1,1) PRIMARY KEY,
    LPR_name NVARCHAR(150) NOT NULL,
    LPR_range INT NOT NULL
);

-- Таблиця Альтернатив (Об'єкти вибору)
CREATE TABLE Alternative (
    Alternative_id INT IDENTITY(1,1) PRIMARY KEY,
    Alternative_name NVARCHAR(150) NOT NULL
);

-- Таблиця Критеріїв якості
CREATE TABLE Criterion (
    Criterion_id INT IDENTITY(1,1) PRIMARY KEY,
    Criterion_name NVARCHAR(150) NOT NULL
);

-- Таблиця Оцінок (Векторний опис альтернатив)
CREATE TABLE Vector (
    Vector_id INT IDENTITY(1,1) PRIMARY KEY,
    Alternative_id INT NOT NULL,
    Criterion_id INT NOT NULL,
    Mark NVARCHAR(50) NOT NULL,
    FOREIGN KEY (Alternative_id) REFERENCES Alternative(Alternative_id) ON DELETE CASCADE,
    FOREIGN KEY (Criterion_id) REFERENCES Criterion(Criterion_id) ON DELETE CASCADE
);

-- Таблиця Результатів прийняття рішень (Ранжування)
CREATE TABLE Result (
    Result_id INT IDENTITY(1,1) PRIMARY KEY,
    LPR_id INT NOT NULL,
    Alternative_id INT NOT NULL,
    Alternative_range INT NOT NULL,
    FOREIGN KEY (LPR_id) REFERENCES LPR(LPR_id) ON DELETE CASCADE,
    FOREIGN KEY (Alternative_id) REFERENCES Alternative(Alternative_id) ON DELETE CASCADE
);
GO

-- 3. НАПОВНЕННЯ БАЗОВИМИ ДАНИМИ (ЗВІТ ЛАБ 1)

-- Додавання альтернатив (Ноутбуки)
INSERT INTO Alternative (Alternative_name) VALUES 
(N'Apple MacBook Pro 14 (M3 Pro)'),
(N'Dell XPS 15'),
(N'Lenovo ThinkPad X1 Carbon'),
(N'Asus ROG Zephyrus G14'),
(N'Acer Swift 3'),
(N'HP Spectre x360');

-- Додавання критеріїв
INSERT INTO Criterion (Criterion_name) VALUES 
(N'Ціна (USD)'),
(N'Обсяг оперативної пам''яті (ГБ)'),
(N'Продуктивність процесора (Cinebench R23)'),
(N'Вага (кг)'),
(N'Час автономної роботи (години)'),
(N'Якість збірки та матеріалів (1-10)');

-- Додавання дефолтного експерта (ОПР)
INSERT INTO LPR (LPR_name, LPR_range) VALUES 
(N'Експерт 1 (Студент)', 10);

-- Повне заповнення матриці оцінок (Вектори) для всіх 6 ноутбуків
-- Посилання на ID альтернатив (1-6) та ID критеріїв (1-6)

-- A1: MacBook Pro 14
INSERT INTO Vector (Alternative_id, Criterion_id, Mark) VALUES 
(1, 1, N'1999'), (1, 2, N'18'), (1, 3, N'14500'), (1, 4, N'1.61'), (1, 5, N'14'), (1, 6, N'10');

-- A2: Dell XPS 15
INSERT INTO Vector (Alternative_id, Criterion_id, Mark) VALUES 
(2, 1, N'1899'), (2, 2, N'16'), (2, 3, N'13200'), (2, 4, N'1.92'), (2, 5, N'10'), (2, 6, N'9');

-- A3: Lenovo ThinkPad X1
INSERT INTO Vector (Alternative_id, Criterion_id, Mark) VALUES 
(3, 1, N'1699'), (3, 2, N'16'), (3, 3, N'11500'), (3, 4, N'1.12'), (3, 5, N'12'), (3, 6, N'9');

-- A4: Asus ROG Zephyrus G14
INSERT INTO Vector (Alternative_id, Criterion_id, Mark) VALUES 
(4, 1, N'1599'), (4, 2, N'32'), (4, 3, N'15800'), (4, 4, N'1.65'), (4, 5, N'8'), (4, 6, N'8');

-- A5: Acer Swift 3
INSERT INTO Vector (Alternative_id, Criterion_id, Mark) VALUES 
(5, 1, N'899'), (5, 2, N'16'), (5, 3, N'9500'), (5, 4, N'1.20'), (5, 5, N'11'), (5, 6, N'6');

-- A6: HP Spectre x360
INSERT INTO Vector (Alternative_id, Criterion_id, Mark) VALUES 
(6, 1, N'1499'), (6, 2, N'16'), (6, 3, N'10200'), (6, 4, N'1.36'), (6, 5, N'12'), (6, 6, N'8');
GO