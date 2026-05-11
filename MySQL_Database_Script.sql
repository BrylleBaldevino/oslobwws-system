-- ============================================================
-- Smart Tourism System for Oslob Whale Shark Watching
-- MySQL Database Script
-- ============================================================

CREATE DATABASE IF NOT EXISTS SmartTourismDB;
USE SmartTourismDB;

-- ============================================================
-- TABLE: Users
-- ============================================================
CREATE TABLE IF NOT EXISTS Users (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    FullName VARCHAR(100) NOT NULL,
    Email VARCHAR(150) NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL,
    PhoneNumber VARCHAR(20),
    Nationality VARCHAR(80),
    Role ENUM('Tourist', 'Admin') NOT NULL DEFAULT 'Tourist',
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    IsActive TINYINT(1) NOT NULL DEFAULT 1
);

-- ============================================================
-- TABLE: TourPackages
-- ============================================================
CREATE TABLE IF NOT EXISTS TourPackages (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    PackageName VARCHAR(150) NOT NULL,
    Description TEXT,
    PricePerPerson DECIMAL(10,2) NOT NULL,
    MaxCapacity INT NOT NULL DEFAULT 20,
    DurationMinutes INT NOT NULL DEFAULT 30,
    AvailableSlots INT NOT NULL DEFAULT 20,
    IncludesSnorkel TINYINT(1) NOT NULL DEFAULT 0,
    IncludesLifeVest TINYINT(1) NOT NULL DEFAULT 1,
    IncludesBoatRide TINYINT(1) NOT NULL DEFAULT 1,
    ImageUrl VARCHAR(255),
    IsActive TINYINT(1) NOT NULL DEFAULT 1,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- ============================================================
-- TABLE: Bookings
-- ============================================================
CREATE TABLE IF NOT EXISTS Bookings (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    UserId INT NOT NULL,
    TourPackageId INT NOT NULL,
    BookingDate DATE NOT NULL,
    TimeSlot TIME NOT NULL,
    NumberOfPax INT NOT NULL DEFAULT 1,
    TotalAmount DECIMAL(10,2) NOT NULL,
    Status ENUM('Pending', 'Confirmed', 'Cancelled', 'Completed') NOT NULL DEFAULT 'Pending',
    SpecialRequests TEXT,
    ReferenceNumber VARCHAR(20) NOT NULL UNIQUE,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    CONSTRAINT fk_booking_user FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
    CONSTRAINT fk_booking_tour FOREIGN KEY (TourPackageId) REFERENCES TourPackages(Id) ON DELETE CASCADE
);

-- ============================================================
-- TABLE: Feedback
-- ============================================================
CREATE TABLE IF NOT EXISTS Feedback (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    UserId INT NOT NULL,
    BookingId INT NOT NULL,
    TourPackageId INT NOT NULL,
    OverallRating TINYINT NOT NULL CHECK (OverallRating BETWEEN 1 AND 5),
    GuideRating TINYINT NOT NULL CHECK (GuideRating BETWEEN 1 AND 5),
    SafetyRating TINYINT NOT NULL CHECK (SafetyRating BETWEEN 1 AND 5),
    ValueRating TINYINT NOT NULL CHECK (ValueRating BETWEEN 1 AND 5),
    Comments TEXT,
    IsAnonymous TINYINT(1) NOT NULL DEFAULT 0,
    SubmittedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_feedback_user FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
    CONSTRAINT fk_feedback_booking FOREIGN KEY (BookingId) REFERENCES Bookings(Id) ON DELETE CASCADE,
    CONSTRAINT fk_feedback_tour FOREIGN KEY (TourPackageId) REFERENCES TourPackages(Id) ON DELETE CASCADE
);

-- ============================================================
-- TABLE: Notifications
-- ============================================================
CREATE TABLE IF NOT EXISTS Notifications (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    UserId INT NOT NULL,
    Title VARCHAR(200) NOT NULL,
    Message TEXT NOT NULL,
    IsRead TINYINT(1) NOT NULL DEFAULT 0,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_notif_user FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
);

-- ============================================================
-- INDEXES
-- ============================================================
CREATE INDEX idx_bookings_user ON Bookings(UserId);
CREATE INDEX idx_bookings_tour ON Bookings(TourPackageId);
CREATE INDEX idx_bookings_date ON Bookings(BookingDate);
CREATE INDEX idx_feedback_tour ON Feedback(TourPackageId);
CREATE INDEX idx_notifications_user ON Notifications(UserId);

-- ============================================================
-- SEED DATA: Admin User (Password: Admin@123)
-- BCrypt hash for "Admin@123"
-- ============================================================
INSERT INTO Users (FullName, Email, PasswordHash, PhoneNumber, Nationality, Role) VALUES
('System Admin', 'admin@oslobwss.com', '$2a$12$LQv3c1yqBwlVE1wXnM5kMOMRkHmMLtMxIg5pEUyqcJ3X1J9sdBhXm', '+63 912 000 0001', 'Filipino', 'Admin'),
('Maria Santos', 'maria@email.com', '$2a$12$LQv3c1yqBwlVE1wXnM5kMOMRkHmMLtMxIg5pEUyqcJ3X1J9sdBhXm', '+63 917 123 4567', 'Filipino', 'Tourist'),
('John Smith', 'john@email.com', '$2a$12$LQv3c1yqBwlVE1wXnM5kMOMRkHmMLtMxIg5pEUyqcJ3X1J9sdBhXm', '+1 555 234 5678', 'American', 'Tourist'),
('Yuki Tanaka', 'yuki@email.com', '$2a$12$LQv3c1yqBwlVE1wXnM5kMOMRkHmMLtMxIg5pEUyqcJ3X1J9sdBhXm', '+81 90 1234 5678', 'Japanese', 'Tourist');

-- ============================================================
-- SEED DATA: Tour Packages
-- ============================================================
INSERT INTO TourPackages (PackageName, Description, PricePerPerson, MaxCapacity, DurationMinutes, AvailableSlots, IncludesSnorkel, IncludesLifeVest, IncludesBoatRide) VALUES
('Standard Whale Shark Interaction', 'Classic whale shark watching experience in Oslob Bay. Swim alongside the gentle giants in crystal-clear waters. Perfect for first-time visitors.', 500.00, 20, 30, 18, 0, 1, 1),
('Premium Snorkel Package', 'Enhanced experience including snorkeling gear and extended underwater time with whale sharks. Includes professional underwater guide.', 850.00, 15, 45, 12, 1, 1, 1),
('VIP Private Tour', 'Exclusive private whale shark interaction for small groups. Includes professional photographer, snorkel gear, and extended 60-minute session.', 2500.00, 6, 60, 5, 1, 1, 1),
('Sunrise Early Bird Special', 'Catch the whale sharks at dawn for the most magical experience. Limited slots available for the 5:30 AM departure.', 650.00, 10, 30, 8, 0, 1, 1),
('Family Fun Package', 'Family-friendly whale shark interaction designed for tourists with children (minimum age 7). Includes safety briefing and child-sized gear.', 400.00, 25, 30, 20, 0, 1, 1);

-- ============================================================
-- SEED DATA: Bookings
-- ============================================================
INSERT INTO Bookings (UserId, TourPackageId, BookingDate, TimeSlot, NumberOfPax, TotalAmount, Status, ReferenceNumber) VALUES
(2, 1, DATE_ADD(CURDATE(), INTERVAL 3 DAY), '07:00:00', 2, 1000.00, 'Confirmed', 'OSL-2024-0001'),
(3, 2, DATE_ADD(CURDATE(), INTERVAL 5 DAY), '08:30:00', 1, 850.00, 'Pending', 'OSL-2024-0002'),
(4, 3, DATE_ADD(CURDATE(), INTERVAL 7 DAY), '06:00:00', 3, 7500.00, 'Confirmed', 'OSL-2024-0003'),
(2, 4, DATE_SUB(CURDATE(), INTERVAL 10 DAY), '05:30:00', 2, 1300.00, 'Completed', 'OSL-2024-0004'),
(3, 1, DATE_SUB(CURDATE(), INTERVAL 20 DAY), '07:00:00', 3, 1500.00, 'Completed', 'OSL-2024-0005'),
(4, 5, DATE_SUB(CURDATE(), INTERVAL 5 DAY), '09:00:00', 4, 1600.00, 'Completed', 'OSL-2024-0006');

-- ============================================================
-- SEED DATA: Feedback
-- ============================================================
INSERT INTO Feedback (UserId, BookingId, TourPackageId, OverallRating, GuideRating, SafetyRating, ValueRating, Comments) VALUES
(2, 4, 4, 5, 5, 5, 4, 'Absolutely breathtaking! The sunrise made it magical. Our guide was incredibly knowledgeable and made us feel safe throughout. Highly recommend the early bird slot!'),
(3, 5, 1, 4, 5, 4, 4, 'Great experience overall. The whale sharks are massive and friendly. Guide was excellent. Slightly crowded but still worth every peso.'),
(4, 6, 5, 5, 4, 5, 5, 'Perfect family activity! My kids were amazed. Safety briefing was thorough. Staff were patient with the children. Will definitely come back!');

-- ============================================================
-- SEED DATA: Notifications
-- ============================================================
INSERT INTO Notifications (UserId, Title, Message) VALUES
(2, 'Booking Confirmed!', 'Your booking OSL-2024-0001 has been confirmed. See you on your adventure!'),
(3, 'Booking Pending Review', 'Your booking OSL-2024-0002 is under review. We will notify you shortly.'),
(4, 'Booking Confirmed!', 'Your VIP booking OSL-2024-0003 has been confirmed. Exciting adventure awaits!');
