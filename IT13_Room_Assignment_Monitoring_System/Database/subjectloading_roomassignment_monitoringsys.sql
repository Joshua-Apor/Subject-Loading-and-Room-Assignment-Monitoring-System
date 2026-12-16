CREATE DATABASE IF NOT EXISTS db_subject_loading;
USE db_subject_loading;

-- 1. User 
CREATE TABLE `user` (
    `userID` INT AUTO_INCREMENT PRIMARY KEY,
    `email` VARCHAR(50) NOT NULL UNIQUE,
    `password` VARCHAR(255) NOT NULL,
    `first_name` VARCHAR(100) NOT NULL,
    `middle_name` VARCHAR(100) NULL,
    `last_name` VARCHAR(100) NOT NULL,
    `role` ENUM('Admin', 'Registrar', 'Faculty') NOT NULL,
    `is_active` TINYINT(1) NOT NULL DEFAULT 1,
    `create_at` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    `update_at` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
) ENGINE=InnoDB;

-- 2. Department 
CREATE TABLE `department` (
    `departmentID` INT AUTO_INCREMENT PRIMARY KEY,
    `department_name` VARCHAR(150) NOT NULL,
    `department_code` VARCHAR(20) NOT NULL UNIQUE
) ENGINE=InnoDB;

INSERT INTO `department` (`department_code`, `department_name`) VALUES
('CAE', 'College of Accounting Education'),
('CAFAE', 'College of Architecture and Fine Arts Education'),
('CASE', 'College of Arts and Sciences Education'),
('CBAE', 'College of Business Administration Education'),
('CCE', 'College of Computing Education'),
('CCJE', 'College of Criminal Justice Education'),
('CEE', 'College of Engineering Education'),
('CHE', 'College of Hospitality Education'),
('CHSE', 'College of Health Sciences Education'),
('CTE', 'College of Teacher Education'),
('CLE', 'College of Legal Education'),
('PS', 'Professional Schools'),
('BED', 'Basic Education Department'),
('PATHFIT', 'PATHFit Department'),
('NSTP', 'NSTP Department'),
('MIX', 'Common Courses');

-- 3. Program
CREATE TABLE `program` (
    `programID` INT AUTO_INCREMENT PRIMARY KEY,
    `departmentID` INT NOT NULL,
    `program_title` VARCHAR(50) NOT NULL,
    `program_name` VARCHAR(150) NOT NULL,
    CONSTRAINT `uq_program_department_title` UNIQUE (`departmentID`, `program_title`),
    CONSTRAINT `fk_program_department` FOREIGN KEY (`departmentID`)
        REFERENCES `department`(`departmentID`) ON DELETE RESTRICT
) ENGINE=InnoDB;

-- 4. User_Profile
CREATE TABLE `user_profile` (
    `userProfileID` INT AUTO_INCREMENT PRIMARY KEY,
    `userID` INT NOT NULL,
    `departmentID` INT NOT NULL,
    `employment_type` VARCHAR(50) NOT NULL,
    `max_unit` INT NOT NULL DEFAULT 24,
    CONSTRAINT `fk_userprofile_user` FOREIGN KEY (`userID`) REFERENCES `user`(`userID`) ON DELETE CASCADE,
    CONSTRAINT `fk_userprofile_dept` FOREIGN KEY (`departmentID`) REFERENCES `department`(`departmentID`) ON DELETE RESTRICT
) ENGINE=InnoDB;

-- 5. Acad_Semester
CREATE TABLE `acad_sem` (
    `semID` INT AUTO_INCREMENT PRIMARY KEY,
    `school_year` VARCHAR(20) NOT NULL,
    `semester` VARCHAR(30) NOT NULL,
    `is_available` TINYINT(1) NOT NULL DEFAULT 1
) ENGINE=InnoDB;

-- 6. Subject
CREATE TABLE `subject` (
    `subjectID` INT AUTO_INCREMENT PRIMARY KEY,
    `departmentID` INT NOT NULL,
    `title` VARCHAR(150) NOT NULL,
    `description` TEXT NULL,
    `lecture_unit` INT NOT NULL DEFAULT 0,
    `lab_unit` INT NOT NULL DEFAULT 0,
    `program` VARCHAR(100) NOT NULL,
    `is_mix` TINYINT(1) NOT NULL DEFAULT 0,
    `subject_category` VARCHAR(50) NOT NULL DEFAULT 'Program Subject',
    CONSTRAINT `fk_subject_dept` FOREIGN KEY (`departmentID`) REFERENCES `department`(`departmentID`) ON DELETE RESTRICT
) ENGINE=InnoDB;

-- 7. Subject_Program (supports subjects shared by multiple programs)
CREATE TABLE `subject_program` (
    `subjectID` INT NOT NULL,
    `programID` INT NOT NULL,
    PRIMARY KEY (`subjectID`, `programID`),
    CONSTRAINT `fk_subject_program_subject` FOREIGN KEY (`subjectID`)
        REFERENCES `subject`(`subjectID`) ON DELETE CASCADE,
    CONSTRAINT `fk_subject_program_program` FOREIGN KEY (`programID`)
        REFERENCES `program`(`programID`) ON DELETE RESTRICT
) ENGINE=InnoDB;

-- 9. Room
CREATE TABLE `room` (
    `roomID` INT AUTO_INCREMENT PRIMARY KEY,
    `room_number` VARCHAR(50) NOT NULL UNIQUE,
    `room_type` VARCHAR(50) NOT NULL,
    `capacity` INT NOT NULL,
    `is_available` TINYINT(1) NOT NULL DEFAULT 1
) ENGINE=InnoDB;

-- 10. subject_offer
CREATE TABLE `subject_offer` (
    `offerID` INT AUTO_INCREMENT PRIMARY KEY,
    `subjectID` INT NOT NULL,
    `semID` INT NOT NULL,
    `subject_code` SMALLINT UNSIGNED NOT NULL,
    UNIQUE KEY `uq_offer_sem_subject_code` (`semID`, `subject_code`),
    CONSTRAINT `chk_offer_subject_code` CHECK (`subject_code` BETWEEN 1 AND 9999),
    CONSTRAINT `fk_offer_subject` FOREIGN KEY (`subjectID`) REFERENCES `subject`(`subjectID`) ON DELETE CASCADE,
    CONSTRAINT `fk_offer_sem` FOREIGN KEY (`semID`) REFERENCES `acad_sem`(`semID`) ON DELETE CASCADE
) ENGINE=InnoDB;

-- 11. offering_meeting
CREATE TABLE `offering_meeting` (
    `meetingID` INT AUTO_INCREMENT PRIMARY KEY,
    `offerID` INT NOT NULL,
    `component_type` ENUM('Lecture', 'Laboratory') NOT NULL,
    `day_of_week` ENUM('Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday') NOT NULL,
    `start_time` TIME NOT NULL,
    `end_time` TIME NOT NULL,
    `roomID` INT NOT NULL,
    KEY `idx_meeting_pattern` (`offerID`, `day_of_week`, `start_time`, `end_time`, `roomID`),
    KEY `idx_meeting_room_day_time` (`roomID`, `day_of_week`, `start_time`, `end_time`),
    KEY `idx_meeting_offer` (`offerID`),
    CONSTRAINT `chk_meeting_time_range` CHECK (`end_time` > `start_time`),
    CONSTRAINT `fk_meeting_offer` FOREIGN KEY (`offerID`) REFERENCES `subject_offer`(`offerID`) ON DELETE CASCADE,
    CONSTRAINT `fk_meeting_room` FOREIGN KEY (`roomID`) REFERENCES `room`(`roomID`) ON DELETE RESTRICT
) ENGINE=InnoDB;

-- 12. faculty_load
CREATE TABLE `faculty_load` (
    `loadID` INT AUTO_INCREMENT PRIMARY KEY,
    `userProfileID` INT NOT NULL,
    `offerID` INT NOT NULL,
    `assigned_unit` INT NOT NULL,
    `is_overload` TINYINT(1) NOT NULL DEFAULT 0,
    `approval_status` VARCHAR(30) NOT NULL DEFAULT 'Pending',
    CONSTRAINT `fk_load_profile` FOREIGN KEY (`userProfileID`) REFERENCES `user_profile`(`userProfileID`) ON DELETE CASCADE,
    CONSTRAINT `fk_load_offer` FOREIGN KEY (`offerID`) REFERENCES `subject_offer`(`offerID`) ON DELETE CASCADE
) ENGINE=InnoDB;

-- 13. schedule links faculty loads to the offering's meeting rows.
CREATE TABLE `schedule` (
    `scheduleID` INT AUTO_INCREMENT PRIMARY KEY,
    `loadID` INT NOT NULL,
    `meetingID` INT NOT NULL,
    UNIQUE KEY `uq_schedule_load_meeting` (`loadID`, `meetingID`),
    CONSTRAINT `fk_sched_load` FOREIGN KEY (`loadID`) REFERENCES `faculty_load`(`loadID`) ON DELETE CASCADE,
    CONSTRAINT `fk_sched_meeting` FOREIGN KEY (`meetingID`) REFERENCES `offering_meeting`(`meetingID`) ON DELETE CASCADE
) ENGINE=InnoDB;

-- 14. schedule_rejection records faculty members who rejected an assigned (pending) schedule,
--     so the admin can be told and reassign the offering. The application also creates this
--     table on demand (CREATE TABLE IF NOT EXISTS) the first time a schedule is rejected.
CREATE TABLE IF NOT EXISTS `schedule_rejection` (
    `rejectionID` INT AUTO_INCREMENT PRIMARY KEY,
    `userProfileID` INT NOT NULL,
    `offerID` INT NOT NULL,
    `reason` text NOT NULL,
    `rejected_at` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT `fk_rejection_profile` FOREIGN KEY (`userProfileID`) REFERENCES `user_profile`(`userProfileID`) ON DELETE CASCADE,
    CONSTRAINT `fk_rejection_offer` FOREIGN KEY (`offerID`) REFERENCES `subject_offer`(`offerID`) ON DELETE CASCADE
) ENGINE=InnoDB;