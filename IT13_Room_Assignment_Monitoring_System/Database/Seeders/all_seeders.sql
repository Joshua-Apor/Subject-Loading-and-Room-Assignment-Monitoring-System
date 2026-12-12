-- Combined development seed script. Execute after loading the schema and required migrations.
-- Order: academic semesters, programs, rooms, subjects, then users.
-- Existing databases must apply 20261213_add_subject_categories.sql and 20261214_split_pathfit_nstp_departments.sql first.

-- ============================================================================
-- acad_sem_seeder.sql
USE db_subject_loading;

START TRANSACTION;

-- Reset the current flag so the seed leaves exactly one active semester.
UPDATE `acad_sem` SET `is_available` = 0;

INSERT INTO `acad_sem` (`school_year`, `semester`, `is_available`)
SELECT '2024', 'Summer', 0
FROM DUAL
WHERE NOT EXISTS (
    SELECT 1 FROM `acad_sem`
    WHERE LOWER(TRIM(`school_year`)) = '2024'
      AND LOWER(TRIM(`semester`)) = 'summer'
);

INSERT INTO `acad_sem` (`school_year`, `semester`, `is_available`)
SELECT '2024-2025', '1st Semester', 0
FROM DUAL
WHERE NOT EXISTS (
    SELECT 1 FROM `acad_sem`
    WHERE LOWER(TRIM(`school_year`)) = '2024-2025'
      AND LOWER(TRIM(`semester`)) = '1st semester'
);

INSERT INTO `acad_sem` (`school_year`, `semester`, `is_available`)
SELECT '2024-2025', '2nd Semester', 0
FROM DUAL
WHERE NOT EXISTS (
    SELECT 1 FROM `acad_sem`
    WHERE LOWER(TRIM(`school_year`)) = '2024-2025'
      AND LOWER(TRIM(`semester`)) = '2nd semester'
);

INSERT INTO `acad_sem` (`school_year`, `semester`, `is_available`)
SELECT '2025-2026', '1st Semester', 0
FROM DUAL
WHERE NOT EXISTS (
    SELECT 1 FROM `acad_sem`
    WHERE LOWER(TRIM(`school_year`)) = '2025-2026'
      AND LOWER(TRIM(`semester`)) = '1st semester'
);

INSERT INTO `acad_sem` (`school_year`, `semester`, `is_available`)
SELECT '2025-2026', '2nd Semester', 0
FROM DUAL
WHERE NOT EXISTS (
    SELECT 1 FROM `acad_sem`
    WHERE LOWER(TRIM(`school_year`)) = '2025-2026'
      AND LOWER(TRIM(`semester`)) = '2nd semester'
);

INSERT INTO `acad_sem` (`school_year`, `semester`, `is_available`)
SELECT '2026', 'Summer', 0
FROM DUAL
WHERE NOT EXISTS (
    SELECT 1 FROM `acad_sem`
    WHERE LOWER(TRIM(`school_year`)) = '2026'
      AND LOWER(TRIM(`semester`)) = 'summer'
);

INSERT INTO `acad_sem` (`school_year`, `semester`, `is_available`)
SELECT '2026-2027', '1st Semester', 1
FROM DUAL
WHERE NOT EXISTS (
    SELECT 1 FROM `acad_sem`
    WHERE LOWER(TRIM(`school_year`)) = '2026-2027'
      AND LOWER(TRIM(`semester`)) = '1st semester'
);

UPDATE `acad_sem`
SET `is_available` = CASE
    WHEN LOWER(TRIM(`school_year`)) = '2026-2027'
     AND LOWER(TRIM(`semester`)) = '1st semester' THEN 1
    ELSE 0
END;

COMMIT;

-- ============================================================================
-- program_seeder.sql
USE db_subject_loading;

-- Seed programs by department code so department auto-increment IDs can vary.
-- Re-running this seeder updates a matching program's full name without duplicates.
INSERT INTO `program` (`departmentID`, `program_title`, `program_name`)
SELECT d.departmentID, p.program_title, p.program_name
FROM `department` d
INNER JOIN (
    SELECT 'CAE' AS department_code, 'BSA' AS program_title, 'Bachelor of Science in Accountancy' AS program_name
    UNION ALL SELECT 'CAE', 'BSAIS', 'Bachelor of Science in Accounting Information System'
    UNION ALL SELECT 'CAE', 'BSMA', 'Bachelor of Science in Management Accounting'
    UNION ALL SELECT 'CAE', 'BSIA', 'Bachelor of Science in Internal Auditing'

    UNION ALL SELECT 'CAFAE', 'BSArch', 'Bachelor of Science in Architecture'
    UNION ALL SELECT 'CAFAE', 'BFA', 'Bachelor of Fine Arts (Major in Painting / Industrial Design)'
    UNION ALL SELECT 'CAFAE', 'BSID', 'Bachelor of Science in Interior Design'

    UNION ALL SELECT 'CASE', 'BS Psych', 'Bachelor of Science in Psychology'
    UNION ALL SELECT 'CASE', 'AB PolSci', 'Bachelor of Arts in Political Science'
    UNION ALL SELECT 'CASE', 'BS Bio', 'Bachelor of Science in Biology'
    UNION ALL SELECT 'CASE', 'BSES', 'Bachelor of Science in Environmental Science'
    UNION ALL SELECT 'CASE', 'BSSW', 'Bachelor of Science in Social Work'

    UNION ALL SELECT 'CBAE', 'BSBA-FM', 'BS in Business Administration major in Financial Management'
    UNION ALL SELECT 'CBAE', 'BSBA-MM', 'BS in Business Administration major in Marketing Management'
    UNION ALL SELECT 'CBAE', 'BSBA-HRM', 'BS in Business Administration major in Human Resource Management'
    UNION ALL SELECT 'CBAE', 'BSBA-BE', 'BS in Business Administration major in Business Economics'
    UNION ALL SELECT 'CBAE', 'BS Entrep', 'Bachelor of Science in Entrepreneurship'
    UNION ALL SELECT 'CBAE', 'BSREM', 'Bachelor of Science in Real Estate Management'

    UNION ALL SELECT 'CCE', 'BSCS', 'Bachelor of Science in Computer Science'
    UNION ALL SELECT 'CCE', 'BSIT', 'Bachelor of Science in Information Technology'
    UNION ALL SELECT 'CCE', 'BSIS', 'Bachelor of Science in Information Systems'

    UNION ALL SELECT 'CCJE', 'BS Crim', 'Bachelor of Science in Criminology'

    UNION ALL SELECT 'CEE', 'BSCE', 'Bachelor of Science in Civil Engineering'
    UNION ALL SELECT 'CEE', 'BSEE', 'Bachelor of Science in Electrical Engineering'
    UNION ALL SELECT 'CEE', 'BSECE', 'Bachelor of Science in Electronics Engineering'
    UNION ALL SELECT 'CEE', 'BSME', 'Bachelor of Science in Mechanical Engineering'
    UNION ALL SELECT 'CEE', 'BSCpE', 'Bachelor of Science in Computer Engineering'
    UNION ALL SELECT 'CEE', 'BSChE', 'Bachelor of Science in Chemical Engineering'

    UNION ALL SELECT 'CHE', 'BSHM', 'Bachelor of Science in Hospitality Management'
    UNION ALL SELECT 'CHE', 'BSTM', 'Bachelor of Science in Tourism Management'

    UNION ALL SELECT 'CHSE', 'BSN', 'Bachelor of Science in Nursing'
    UNION ALL SELECT 'CHSE', 'BS Pharma', 'Bachelor of Science in Pharmacy'
    UNION ALL SELECT 'CHSE', 'BSND', 'Bachelor of Science in Nutrition and Dietetics'

    UNION ALL SELECT 'CTE', 'BEEd', 'Bachelor of Elementary Education'
    UNION ALL SELECT 'CTE', 'BSEd', 'Bachelor of Secondary Education (Majors in English, Math, Science, Social Studies, Filipino)'
    UNION ALL SELECT 'CTE', 'BPEd', 'Bachelor of Physical Education'
    UNION ALL SELECT 'CTE', 'BSNEd', 'Bachelor of Special Needs Education'

    UNION ALL SELECT 'CLE', 'JD', 'Juris Doctor'

    UNION ALL SELECT 'PS', 'MBA', 'Master in Business Administration'
    UNION ALL SELECT 'PS', 'MPA', 'Master in Public Administration'
    UNION ALL SELECT 'PS', 'MAEd', 'Master of Arts in Education'
    UNION ALL SELECT 'PS', 'MSIT', 'Master of Science in Information Technology'

    UNION ALL SELECT 'BED', 'Preschool / Kindergarten', 'Preschool / Kindergarten'
    UNION ALL SELECT 'BED', 'Elementary', 'Elementary (Grades 1-6)'
    UNION ALL SELECT 'BED', 'Junior High School', 'Junior High School (Grades 7-10)'
    UNION ALL SELECT 'BED', 'Senior High School', 'Senior High School'
) p ON p.department_code = d.department_code
ON DUPLICATE KEY UPDATE `program_name` = VALUES(`program_name`);

-- ============================================================================
-- room_seeder.sql
USE db_subject_loading;

-- Seed rooms that support the lecture and practical subjects in subject_seeder.sql.
-- Specialized rooms cover computing, engineering, science, design, hospitality,
-- nursing, tourism, and physical education courses.
-- INSERT IGNORE keeps this seeder safe to rerun and preserves existing room records.

INSERT IGNORE INTO `room` (`room_number`, `room_type`, `capacity`, `is_available`)
VALUES
    ('LR-101', 'Lecture Room', 40, 1),
    ('LR-102', 'Lecture Room', 40, 1),
    ('LR-201', 'Lecture Room', 40, 1),
    ('LR-202', 'Lecture Room', 40, 1),
    ('LR-301', 'Lecture Room', 40, 1),

    ('CL-201', 'Computer Laboratory', 35, 1),
    ('CL-202', 'Computer Laboratory', 35, 1),
    ('CL-203', 'Computer Laboratory', 35, 1),
    ('CL-204', 'Computer Laboratory', 35, 1),

    ('EL-301', 'Engineering Laboratory', 30, 1),
    ('EL-302', 'Engineering Laboratory', 30, 1),
    ('EL-303', 'Engineering Laboratory', 30, 1),
    ('SL-401', 'Science Laboratory', 30, 1),
    ('SL-402', 'Science Laboratory', 30, 1),
    ('SL-403', 'Science Laboratory', 30, 1),

    ('DS-501', 'Architecture / Design Studio', 25, 1),
    ('DS-502', 'Architecture / Design Studio', 25, 1),
    ('HK-601', 'Hospitality Kitchen Laboratory', 24, 1),
    ('NS-701', 'Nursing Skills Laboratory', 25, 1),
    ('NS-702', 'Nursing Skills Laboratory', 25, 1),
    ('TL-801', 'Tourism Laboratory', 30, 1),
    ('GYM-01', 'Physical Education / Sports Facility', 100, 1);

-- ============================================================================
-- subject_seeder.sql
USE db_subject_loading;

-- Requires the program seeder, subject_program migration, and subject categories migration on existing databases.
-- Units in the source list are preserved. Unspecified courses default to 3 Lec / 0 Lab;
-- practical and lab-oriented course names use 2 Lec / 1 Lab.
-- This curated seed set contains 100 distinct subjects across shared, college, and basic education courses.
-- Common Courses use the dedicated MIX department row; subject_program stores selected programs.
-- Re-running this seeder does not duplicate subjects or subject-program links.

DROP TEMPORARY TABLE IF EXISTS tmp_subject_seed;
CREATE TEMPORARY TABLE tmp_subject_seed (
    subject_title VARCHAR(150) NOT NULL,
    description VARCHAR(255) NOT NULL,
    lecture_unit INT NOT NULL,
    lab_unit INT NOT NULL,
    department_code VARCHAR(20) NOT NULL,
    program_title VARCHAR(50) NULL,
    is_mix TINYINT(1) NOT NULL
) ENGINE=InnoDB;

INSERT INTO tmp_subject_seed
    (subject_title, description, lecture_unit, lab_unit, department_code, program_title, is_mix)
VALUES
('GE 1', 'Understanding the Self', 3, 0, 'MIX', NULL, 1),
('GE 2', 'Readings in Philippine History', 3, 0, 'MIX', NULL, 1),
('GE 3', 'The Contemporary World', 3, 0, 'MIX', NULL, 1),
('GE 4', 'Mathematics in the Modern World', 3, 0, 'MIX', NULL, 1),
('GE 5', 'Purposive Communication', 3, 0, 'MIX', NULL, 1),
('GE 6', 'Art Appreciation', 3, 0, 'MIX', NULL, 1),
('GE 7', 'Science, Technology, and Society', 3, 0, 'MIX', NULL, 1),
('GE 8', 'Ethics', 3, 0, 'MIX', NULL, 1),
('GE 9', 'The Life and Works of Rizal', 3, 0, 'MIX', NULL, 1),
('PATHFit 1', 'Movement Competency Training', 2, 0, 'PATHFIT', NULL, 1),
('PATHFit 2', 'Exercise-Based Fitness Activities', 2, 0, 'PATHFIT', NULL, 1),
('PATHFit 3', 'Dance, Sports, Martial Arts, Group Exercise', 2, 0, 'PATHFIT', NULL, 1),
('PATHFit 4', 'Outdoor and Adventure Activities', 2, 0, 'PATHFIT', NULL, 1),
('NSTP 1', 'National Service Training Program 1', 3, 0, 'NSTP', NULL, 1),
('NSTP 2', 'National Service Training Program 2', 3, 0, 'NSTP', NULL, 1),
('ACC 101', 'Financial Accounting and Reporting', 3, 0, 'CAE', 'BSA', 0),
('ACC 101', 'Financial Accounting and Reporting', 3, 0, 'CAE', 'BSAIS', 0),
('ACC 101', 'Financial Accounting and Reporting', 3, 0, 'CAE', 'BSMA', 0),
('ACC 101', 'Financial Accounting and Reporting', 3, 0, 'CAE', 'BSIA', 0),
('ACC 102', 'Conceptual Framework and Accounting Standards', 3, 0, 'CAE', 'BSA', 0),
('ACC 102', 'Conceptual Framework and Accounting Standards', 3, 0, 'CAE', 'BSAIS', 0),
('ACC 102', 'Conceptual Framework and Accounting Standards', 3, 0, 'CAE', 'BSMA', 0),
('ACC 102', 'Conceptual Framework and Accounting Standards', 3, 0, 'CAE', 'BSIA', 0),
('LAW 101', 'Obligations and Contracts', 3, 0, 'CAE', 'BSA', 0),
('LAW 101', 'Obligations and Contracts', 3, 0, 'CAE', 'BSAIS', 0),
('LAW 101', 'Obligations and Contracts', 3, 0, 'CAE', 'BSMA', 0),
('LAW 101', 'Obligations and Contracts', 3, 0, 'CAE', 'BSIA', 0),
('BA 101', 'Basic Microeconomics', 3, 0, 'CBAE', 'BSBA-FM', 0),
('BA 101', 'Basic Microeconomics', 3, 0, 'CBAE', 'BSBA-MM', 0),
('BA 101', 'Basic Microeconomics', 3, 0, 'CBAE', 'BSBA-HRM', 0),
('BA 101', 'Basic Microeconomics', 3, 0, 'CBAE', 'BSBA-BE', 0),
('BA 101', 'Basic Microeconomics', 3, 0, 'CBAE', 'BS Entrep', 0),
('BA 102', 'Business Law (Obligations and Contracts)', 3, 0, 'CBAE', 'BSBA-FM', 0),
('BA 102', 'Business Law (Obligations and Contracts)', 3, 0, 'CBAE', 'BSBA-MM', 0),
('BA 102', 'Business Law (Obligations and Contracts)', 3, 0, 'CBAE', 'BSBA-HRM', 0),
('BA 102', 'Business Law (Obligations and Contracts)', 3, 0, 'CBAE', 'BSBA-BE', 0),
('BA 102', 'Business Law (Obligations and Contracts)', 3, 0, 'CBAE', 'BS Entrep', 0),
('BA 103', 'Good Governance and Social Responsibility', 3, 0, 'CBAE', 'BSBA-FM', 0),
('BA 103', 'Good Governance and Social Responsibility', 3, 0, 'CBAE', 'BSBA-MM', 0),
('BA 103', 'Good Governance and Social Responsibility', 3, 0, 'CBAE', 'BSBA-HRM', 0),
('BA 103', 'Good Governance and Social Responsibility', 3, 0, 'CBAE', 'BSBA-BE', 0),
('BA 103', 'Good Governance and Social Responsibility', 3, 0, 'CBAE', 'BS Entrep', 0),
('CC 101', 'Introduction to Computing', 2, 1, 'CCE', 'BSCS', 0),
('CC 101', 'Introduction to Computing', 2, 1, 'CCE', 'BSIT', 0),
('CC 101', 'Introduction to Computing', 2, 1, 'CCE', 'BSIS', 0),
('CC 102', 'Computer Programming 1', 2, 1, 'CCE', 'BSCS', 0),
('CC 102', 'Computer Programming 1', 2, 1, 'CCE', 'BSIT', 0),
('CC 102', 'Computer Programming 1', 2, 1, 'CCE', 'BSIS', 0),
('CC 103', 'Computer Programming 2', 2, 1, 'CCE', 'BSCS', 0),
('CC 103', 'Computer Programming 2', 2, 1, 'CCE', 'BSIT', 0),
('CC 103', 'Computer Programming 2', 2, 1, 'CCE', 'BSIS', 0),
('CC 104', 'Data Structures and Algorithms', 2, 1, 'CCE', 'BSCS', 0),
('CC 104', 'Data Structures and Algorithms', 2, 1, 'CCE', 'BSIT', 0),
('CC 104', 'Data Structures and Algorithms', 2, 1, 'CCE', 'BSIS', 0),
('ENG 101', 'Calculus 1', 3, 0, 'CEE', 'BSCE', 0),
('ENG 101', 'Calculus 1', 3, 0, 'CEE', 'BSEE', 0),
('ENG 101', 'Calculus 1', 3, 0, 'CEE', 'BSECE', 0),
('ENG 101', 'Calculus 1', 3, 0, 'CEE', 'BSME', 0),
('ENG 101', 'Calculus 1', 3, 0, 'CEE', 'BSCpE', 0),
('ENG 101', 'Calculus 1', 3, 0, 'CEE', 'BSChE', 0),
('ENG 102', 'Calculus 2', 3, 0, 'CEE', 'BSCE', 0),
('ENG 102', 'Calculus 2', 3, 0, 'CEE', 'BSEE', 0),
('ENG 102', 'Calculus 2', 3, 0, 'CEE', 'BSECE', 0),
('ENG 102', 'Calculus 2', 3, 0, 'CEE', 'BSME', 0),
('ENG 102', 'Calculus 2', 3, 0, 'CEE', 'BSCpE', 0),
('ENG 102', 'Calculus 2', 3, 0, 'CEE', 'BSChE', 0),
('ENG 103', 'Physics for Engineers', 3, 1, 'CEE', 'BSCE', 0),
('ENG 103', 'Physics for Engineers', 3, 1, 'CEE', 'BSEE', 0),
('ENG 103', 'Physics for Engineers', 3, 1, 'CEE', 'BSECE', 0),
('ENG 103', 'Physics for Engineers', 3, 1, 'CEE', 'BSME', 0),
('ENG 103', 'Physics for Engineers', 3, 1, 'CEE', 'BSCpE', 0),
('ENG 103', 'Physics for Engineers', 3, 1, 'CEE', 'BSChE', 0),
('ENG 104', 'Engineering Economy', 3, 0, 'CEE', 'BSCE', 0),
('ENG 104', 'Engineering Economy', 3, 0, 'CEE', 'BSEE', 0),
('ENG 104', 'Engineering Economy', 3, 0, 'CEE', 'BSECE', 0),
('ENG 104', 'Engineering Economy', 3, 0, 'CEE', 'BSME', 0),
('ENG 104', 'Engineering Economy', 3, 0, 'CEE', 'BSCpE', 0),
('ENG 104', 'Engineering Economy', 3, 0, 'CEE', 'BSChE', 0),
('THC 101', 'Macro Perspective of Tourism and Hospitality', 3, 0, 'CHE', 'BSHM', 0),
('THC 101', 'Macro Perspective of Tourism and Hospitality', 3, 0, 'CHE', 'BSTM', 0),
('THC 102', 'Risk Management as Applied to Safety, Security and Sanitation', 3, 0, 'CHE', 'BSHM', 0),
('THC 102', 'Risk Management as Applied to Safety, Security and Sanitation', 3, 0, 'CHE', 'BSTM', 0),
('THC 103', 'Quality Service Management in Tourism and Hospitality', 3, 0, 'CHE', 'BSHM', 0),
('THC 103', 'Quality Service Management in Tourism and Hospitality', 3, 0, 'CHE', 'BSTM', 0),
('EDUC 101', 'The Child and Adolescent Learners and Learning Principles', 3, 0, 'CTE', 'BEEd', 0),
('EDUC 101', 'The Child and Adolescent Learners and Learning Principles', 3, 0, 'CTE', 'BSEd', 0),
('EDUC 101', 'The Child and Adolescent Learners and Learning Principles', 3, 0, 'CTE', 'BPEd', 0),
('EDUC 101', 'The Child and Adolescent Learners and Learning Principles', 3, 0, 'CTE', 'BSNEd', 0),
('EDUC 102', 'The Teaching Profession', 3, 0, 'CTE', 'BEEd', 0),
('EDUC 102', 'The Teaching Profession', 3, 0, 'CTE', 'BSEd', 0),
('EDUC 102', 'The Teaching Profession', 3, 0, 'CTE', 'BPEd', 0),
('EDUC 102', 'The Teaching Profession', 3, 0, 'CTE', 'BSNEd', 0),
('EDUC 103', 'Facilitating Learner-Centered Teaching', 3, 0, 'CTE', 'BEEd', 0),
('EDUC 103', 'Facilitating Learner-Centered Teaching', 3, 0, 'CTE', 'BSEd', 0),
('EDUC 103', 'Facilitating Learner-Centered Teaching', 3, 0, 'CTE', 'BPEd', 0),
('EDUC 103', 'Facilitating Learner-Centered Teaching', 3, 0, 'CTE', 'BSNEd', 0),
('ACC 201', 'Intermediate Accounting 1', 3, 0, 'CAE', 'BSA', 0),
('ACC 202', 'Cost Accounting and Control', 3, 0, 'CAE', 'BSA', 0),
('AIS 201', 'Accounting Information Systems', 3, 0, 'CAE', 'BSAIS', 0),
('MA 201', 'Strategic Cost Management', 3, 0, 'CAE', 'BSMA', 0),
('IA 201', 'Internal Auditing Principles', 3, 0, 'CAE', 'BSIA', 0),
('AR 101', 'Architectural Design 1', 2, 1, 'CAFAE', 'BSArch', 0),
('AR 102', 'History of Architecture', 3, 0, 'CAFAE', 'BSArch', 0),
('FA 101', 'Freehand Drawing', 2, 1, 'CAFAE', 'BFA', 0),
('ID 101', 'Interior Design Studio 1', 2, 1, 'CAFAE', 'BSID', 0),
('PSY 101', 'Introduction to Psychology', 3, 0, 'CASE', 'BS Psych', 0),
('PSY 201', 'Theories of Personality', 3, 0, 'CASE', 'BS Psych', 0),
('POL 101', 'Introduction to Political Science', 3, 0, 'CASE', 'AB PolSci', 0),
('BIO 101', 'General Botany', 2, 1, 'CASE', 'BS Bio', 0),
('ENV 101', 'Principles of Ecology', 3, 0, 'CASE', 'BSES', 0),
('SW 101', 'Philippine Social Realities and Social Welfare', 3, 0, 'CASE', 'BSSW', 0),
('FM 201', 'Financial Management', 3, 0, 'CBAE', 'BSBA-FM', 0),
('FM 202', 'Investment and Portfolio Management', 3, 0, 'CBAE', 'BSBA-FM', 0),
('MM 201', 'Principles of Marketing', 3, 0, 'CBAE', 'BSBA-MM', 0),
('HRM 201', 'Human Resource Management', 3, 0, 'CBAE', 'BSBA-HRM', 0),
('BE 201', 'Macroeconomics', 3, 0, 'CBAE', 'BSBA-BE', 0),
('ENT 101', 'Entrepreneurial Behavior', 3, 0, 'CBAE', 'BS Entrep', 0),
('REM 101', 'Fundamentals of Real Estate Management', 3, 0, 'CBAE', 'BSREM', 0),
('CS 201', 'Automata Theory and Formal Languages', 3, 0, 'CCE', 'BSCS', 0),
('CS 202', 'Operating Systems', 3, 0, 'CCE', 'BSCS', 0),
('IT 201', 'Information Management', 3, 0, 'CCE', 'BSIT', 0),
('IS 201', 'Fundamentals of Information Systems', 3, 0, 'CCE', 'BSIS', 0),
('CRIM 101', 'Introduction to Criminology', 3, 0, 'CCJE', 'BS Crim', 0),
('CE 201', 'Statics of Rigid Bodies', 3, 0, 'CEE', 'BSCE', 0),
('CE 202', 'Mechanics of Deformable Bodies', 3, 0, 'CEE', 'BSCE', 0),
('EE 201', 'Electrical Circuits 1', 2, 1, 'CEE', 'BSEE', 0),
('ECE 201', 'Electronic Devices and Circuits', 2, 1, 'CEE', 'BSECE', 0),
('ME 201', 'Thermodynamics 1', 3, 0, 'CEE', 'BSME', 0),
('CPE 201', 'Logic Circuits and Design', 2, 1, 'CEE', 'BSCpE', 0),
('CHE 201', 'Chemical Engineering Calculations', 2, 1, 'CEE', 'BSChE', 0),
('HM 101', 'Kitchen Essentials and Basic Food Preparation', 2, 1, 'CHE', 'BSHM', 0),
('TM 101', 'Tour and Travel Management', 2, 1, 'CHE', 'BSTM', 0),
('NCM 101', 'Anatomy and Physiology', 2, 1, 'CHSE', 'BSN', 0),
('NCM 102', 'Fundamentals of Nursing Practice', 2, 1, 'CHSE', 'BSN', 0),
('PHAR 101', 'Pharmaceutical Botany with Taxonomy', 2, 1, 'CHSE', 'BS Pharma', 0),
('ND 101', 'Basic Foods', 3, 0, 'CHSE', 'BSND', 0),
('EED 201', 'Teaching Math in the Primary Grades', 3, 0, 'CTE', 'BEEd', 0),
('SED 201', 'Foundations of Special and Inclusive Education', 3, 0, 'CTE', 'BSEd', 0),
('PED 101', 'Anatomical, Mechanical and Physiological Bases of Movement', 2, 1, 'CTE', 'BPEd', 0),
('SNED 101', 'Introduction to Special Needs Education', 3, 0, 'CTE', 'BSNEd', 0),
('LAW 101', 'Persons and Family Relations', 3, 0, 'CLE', 'JD', 0),
('MBA 201', 'Organizational Behavior and Leadership', 3, 0, 'PS', 'MBA', 0),
('MPA 201', 'Theory and Practice of Public Administration', 3, 0, 'PS', 'MPA', 0),
('MAED 201', 'Philosophical Foundations of Education', 3, 0, 'PS', 'MAEd', 0),
('MSIT 201', 'Advanced Database Systems', 3, 0, 'PS', 'MSIT', 0),
('KDR 101', 'Language, Literacy and Communication', 3, 0, 'BED', 'Preschool / Kindergarten', 0),
('KDR 102', 'Numeracy', 3, 0, 'BED', 'Preschool / Kindergarten', 0),
('KDR 103', 'Socio-Emotional Development', 3, 0, 'BED', 'Preschool / Kindergarten', 0),
('KDR 104', 'Physical Health and Motor Development', 2, 1, 'BED', 'Preschool / Kindergarten', 0),
('ELEM 101', 'English', 3, 0, 'BED', 'Elementary', 0),
('ELEM 102', 'Mathematics', 3, 0, 'BED', 'Elementary', 0),
('ELEM 103', 'Science', 3, 0, 'BED', 'Elementary', 0),
('ELEM 104', 'Araling Panlipunan', 3, 0, 'BED', 'Elementary', 0),
('JHS 101', 'Filipino', 3, 0, 'BED', 'Junior High School', 0),
('JHS 102', 'Mathematics', 3, 0, 'BED', 'Junior High School', 0),
('JHS 103', 'Science', 3, 0, 'BED', 'Junior High School', 0),
('JHS 104', 'Technology and Livelihood Education (TLE)', 3, 0, 'BED', 'Junior High School', 0),
('SHS 101', 'Oral Communication', 3, 0, 'BED', 'Senior High School', 0),
('SHS 102', 'General Mathematics', 3, 0, 'BED', 'Senior High School', 0),
('SHS 103', 'Earth and Life Science', 3, 0, 'BED', 'Senior High School', 0),
('SHS 104', 'Practical Research 1', 2, 1, 'BED', 'Senior High School', 0);

-- Insert each subject once. The subject table keeps one department for compatibility;
-- subject_program is the authoritative program membership table.
DROP TEMPORARY TABLE IF EXISTS tmp_subject_records;
CREATE TEMPORARY TABLE tmp_subject_records AS
SELECT d.departmentID, s.subject_title, s.description, s.lecture_unit, s.lab_unit,
    COALESCE(MIN(s.program_title), 'All College Programs') AS legacy_program,
    s.is_mix,
    CASE
        WHEN s.is_mix = 0 THEN 'Program Subject'
        WHEN s.subject_title LIKE 'GE %' THEN 'General Education'
        WHEN s.subject_title LIKE 'PATHFit%' THEN 'PATHFit'
        WHEN s.subject_title LIKE 'NSTP%' THEN 'NSTP'
        ELSE 'Minor'
    END AS subject_category
FROM tmp_subject_seed s
INNER JOIN department d ON d.department_code = s.department_code
GROUP BY d.departmentID, s.subject_title, s.description, s.lecture_unit, s.lab_unit, s.is_mix;

UPDATE subject existing
INNER JOIN tmp_subject_records s ON existing.departmentID = s.departmentID
    AND existing.title = s.subject_title AND existing.description = s.description
    AND existing.lecture_unit = s.lecture_unit AND existing.lab_unit = s.lab_unit
    AND existing.is_mix = s.is_mix
SET existing.subject_category = s.subject_category;

INSERT INTO subject (departmentID, title, description, lecture_unit, lab_unit, program, is_mix, subject_category)
SELECT s.departmentID, s.subject_title, s.description, s.lecture_unit, s.lab_unit,
    s.legacy_program, s.is_mix, s.subject_category
FROM tmp_subject_records s
WHERE NOT EXISTS (
    SELECT 1 FROM subject existing
    WHERE existing.departmentID = s.departmentID
      AND existing.title = s.subject_title
      AND existing.description = s.description
      AND existing.lecture_unit = s.lecture_unit
      AND existing.lab_unit = s.lab_unit
      AND existing.is_mix = s.is_mix
);

-- Link each subject to the programs selected by the source list.
INSERT IGNORE INTO subject_program (subjectID, programID)
SELECT DISTINCT sub.subjectID, p.programID
FROM tmp_subject_seed s
INNER JOIN department d ON d.department_code = s.department_code
INNER JOIN subject sub ON sub.departmentID = d.departmentID
    AND sub.title = s.subject_title AND sub.description = s.description
    AND sub.lecture_unit = s.lecture_unit AND sub.lab_unit = s.lab_unit
    AND sub.is_mix = s.is_mix
INNER JOIN program p ON (
    (s.is_mix = 1 AND p.departmentID IN (SELECT departmentID FROM department WHERE department_code <> 'BED'))
    OR (s.is_mix = 0 AND p.departmentID = d.departmentID AND p.program_title = s.program_title)
);

DROP TEMPORARY TABLE tmp_subject_seed;
DROP TEMPORARY TABLE tmp_subject_records;

-- ============================================================================
-- user_seeder.sql
USE db_subject_loading;
-- Development seed accounts. All seeded users use password 12345678.
-- Hashes use the application's PBKDF2-SHA256 format (30,000 iterations).
-- Re-running this seed resets these named seed accounts to the shared password.
DROP TEMPORARY TABLE IF EXISTS tmp_user_seed;
CREATE TEMPORARY TABLE tmp_user_seed (
    email VARCHAR(50) NOT NULL PRIMARY KEY,
    password_hash VARCHAR(255) NOT NULL,
    first_name VARCHAR(100) NOT NULL,
    last_name VARCHAR(100) NOT NULL,
    role ENUM('Admin', 'Registrar', 'Faculty') NOT NULL,
    department_code VARCHAR(20) NOT NULL,
    employment_type VARCHAR(50) NOT NULL,
    max_unit INT NOT NULL
) ENGINE=InnoDB;
INSERT INTO tmp_user_seed
    (email, password_hash, first_name, last_name, role, department_code, employment_type, max_unit)
VALUES
('admin@umindanao.edu.ph', 'PBKDF2-SHA256$30000$8dA0KIuryIaDqmHINzXGIA==$J/S1DPL0vx7hN/ol9qFGAlFE537mEnVar6YlNAQIzUA=', 'System', 'Administrator', 'Admin', 'PS', 'Staff', 0),
('faculty1@umindanao.edu.ph', 'PBKDF2-SHA256$30000$MxfKzbHJ2T8fzOq56BdV6g==$CjIUkMbrn/gz1UOichhAmA8JSvvNTyLMARlIaRKHxeQ=', 'Ada', 'Brooks', 'Faculty', 'CAE', 'Full-Time', 18),
('faculty2@umindanao.edu.ph', 'PBKDF2-SHA256$30000$/9SrieDZqpCYAZCi21WhAA==$LDORYAiznt46oz0Dxj03iEA2o1JZiXOCW3YRaQsq0qI=', 'Miguel', 'Santos', 'Faculty', 'CCE', 'Full-Time', 18),
('faculty3@umindanao.edu.ph', 'PBKDF2-SHA256$30000$OOyHlsu6YYz88nlf+658Mw==$ICwUwcznlW872suS5NVLA17V5JFVB81Z3P+O97QJqGY=', 'Lena', 'Cruz', 'Faculty', 'CEE', 'Full-Time', 18),
('faculty4@umindanao.edu.ph', 'PBKDF2-SHA256$30000$QfamUF4+0g65kieVFboTTQ==$gD0dYJNORAKra+e60pWARqfA+YSjlRA96BYJ4/e2Zlk=', 'Noah', 'Reyes', 'Faculty', 'CTE', 'Full-Time', 18),
('faculty5@umindanao.edu.ph', 'PBKDF2-SHA256$30000$x+zrUaoHBiQavUljlTZLKg==$EjbDAT+aS5EzM5W8QvtV0G6/RUnmRTex2bjXnVGkkIE=', 'Mia', 'Flores', 'Faculty', 'CHE', 'Full-Time', 18),
('faculty6@umindanao.edu.ph', 'PBKDF2-SHA256$30000$gx+hcZ5y6fQRlg5+dI9inA==$6PFOa5bDy/2iIiLdIXiAGOWgA3MVHaZoLWxsSyTH4cQ=', 'Omar', 'Patel', 'Faculty', 'CAFAE', 'Full-Time', 18),
('faculty7@umindanao.edu.ph', 'PBKDF2-SHA256$30000$kc89XfUX/709xDhunTSrKg==$2zP5f7flFSd+d0m8/36iL/A3e61RBbG7QEUGx1lcBQM=', 'Sofia', 'Dela Cruz', 'Faculty', 'CASE', 'Full-Time', 18),
('faculty8@umindanao.edu.ph', 'PBKDF2-SHA256$30000$fdrP1FI+4Bg6DgcgonwzgA==$p6XJNcLK5RFjIE2wHC8SONsvHNqUGLzF5NgvZObb/uQ=', 'Ethan', 'Lim', 'Faculty', 'CBAE', 'Full-Time', 18),
('faculty9@umindanao.edu.ph', 'PBKDF2-SHA256$30000$41oVBe9OcLFyA3eIMZ1Y8A==$Aybp62R7aAPskWrGfs7p8wQcdaa4mFdSYo6MsKM6hF0=', 'Andre', 'Ramos', 'Faculty', 'CCJE', 'Full-Time', 18),
('faculty10@umindanao.edu.ph', 'PBKDF2-SHA256$30000$sfDmsPrrUMT9pfiXZ1rgDQ==$M3U2lSMsHUfgOXpnUlQz1jI396XQisiD+vm/mqNDj64=', 'Carla', 'Bautista', 'Faculty', 'CHSE', 'Full-Time', 18),
('faculty11@umindanao.edu.ph', 'PBKDF2-SHA256$30000$zsIy/GnjhOnpTmgBv0sFqw==$tibkeqFSP26BeyuBkFl1dBQ9Ck+HbH05+EzP2VisA9g=', 'Julian', 'Tan', 'Faculty', 'CLE', 'Full-Time', 18),
('faculty12@umindanao.edu.ph', 'PBKDF2-SHA256$30000$kCYbR83z7PEXy0ZOH1kLJA==$VhBPRdF4XM9j2ycFS7LuU24z4S1+4hzBFVJUkznrk3g=', 'Patricia', 'Gomez', 'Faculty', 'PS', 'Full-Time', 18),
('faculty13@umindanao.edu.ph', 'PBKDF2-SHA256$30000$esZwUa56n2DbqcXR6dcTOA==$VbOGhOkyZPdr9oKVCTt6hc8OiByIeGHcO7NPl5EKRPE=', 'Ben', 'Alvarez', 'Faculty', 'BED', 'Full-Time', 18),
('faculty14@umindanao.edu.ph', 'PBKDF2-SHA256$30000$YoiSHZLrn8KdQfNyUMOt7Q==$DkO7enXZ+MTIkazeIPe11GVk44oTJEC3qY2Vyff9DP8=', 'Angela', 'Lopez', 'Faculty', 'MIX', 'Full-Time', 18),
('faculty15@umindanao.edu.ph', 'PBKDF2-SHA256$30000$PwsIxXgfw4H/b512sPYRxg==$ZA6F1/5B9PJzMLeWqiyWvJZiykXduR4/lF97CyPABm0=', 'Marco', 'Villanueva', 'Faculty', 'PATHFIT', 'Full-Time', 18),
('faculty16@umindanao.edu.ph', 'PBKDF2-SHA256$30000$a6PyQGhhuCbPbqOPjq6hyg==$kt8DKRv24b6jEyq8mGDdRu+nUlAJu0MGe/L1F1HrorM=', 'Joy', 'Castillo', 'Faculty', 'NSTP', 'Full-Time', 18),
('registrar1@umindanao.edu.ph', 'PBKDF2-SHA256$30000$2UzSos0qZElWCV+YwgG4Zg==$nbooPifXNxXgGlMu2ZnsulzVMCaCegQPdfe6+uOXVio=', 'Rina', 'Garcia', 'Registrar', 'PS', 'Staff', 0),
('registrar2@umindanao.edu.ph', 'PBKDF2-SHA256$30000$FN5fBCW+X9MpHnpz9Hlmgw==$Of2576tkuEwq4quV1cIBJTCl+CnKVa9lGRVhJcmBYXI=', 'Paolo', 'Mendoza', 'Registrar', 'PS', 'Staff', 0),
('registrar3@umindanao.edu.ph', 'PBKDF2-SHA256$30000$6Jelt/N8U7EozCnblYveFw==$pXBAltVoTdYnBDdNdUKXLfXODCQQsJr6LHFDS/I/tOE=', 'Grace', 'Villanueva', 'Registrar', 'PS', 'Staff', 0);
INSERT INTO `user` (email, password, first_name, last_name, role, is_active)
SELECT seed.email, seed.password_hash, seed.first_name, seed.last_name, seed.role, 1
FROM tmp_user_seed seed
WHERE NOT EXISTS (SELECT 1 FROM `user` existing WHERE existing.email = seed.email);
UPDATE `user` existing
INNER JOIN tmp_user_seed seed ON seed.email = existing.email
SET existing.password = seed.password_hash,
    existing.first_name = seed.first_name,
    existing.last_name = seed.last_name,
    existing.role = seed.role,
    existing.is_active = 1;
INSERT INTO user_profile (userID, departmentID, employment_type, max_unit)
SELECT u.userID, d.departmentID, seed.employment_type, seed.max_unit
FROM tmp_user_seed seed
INNER JOIN `user` u ON u.email = seed.email
INNER JOIN department d ON d.department_code = seed.department_code
WHERE NOT EXISTS (SELECT 1 FROM user_profile profile WHERE profile.userID = u.userID);
DROP TEMPORARY TABLE tmp_user_seed;