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
