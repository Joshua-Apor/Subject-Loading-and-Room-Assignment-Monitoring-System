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
