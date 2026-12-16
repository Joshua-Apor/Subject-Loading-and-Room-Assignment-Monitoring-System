USE db_subject_loading;

-- Seed 30 approved, staffed offerings in both AY 2025-2026 2nd Semester and
-- AY 2026-2027 1st Semester. The current semester also gets 10 offerings with
-- rooms and meeting times but no faculty assignment. All staffed seed subjects
-- are 3-unit lecture courses. Times, days, and rooms vary across the week.
-- Re-running this file replaces only the reserved offering-code ranges:
--   AY 2025-2026 2nd Semester: 1-30
--   AY 2026-2027 1st Semester: 4-43 (codes 1-3 stay reserved for other samples)

DROP TEMPORARY TABLE IF EXISTS tmp_offering_catalog;
CREATE TEMPORARY TABLE tmp_offering_catalog (
    seed_no INT NOT NULL PRIMARY KEY,
    department_code VARCHAR(20) NOT NULL,
    subject_title VARCHAR(150) NOT NULL,
    faculty_email VARCHAR(50) NULL,
    room_number VARCHAR(50) NOT NULL,
    start_time TIME NOT NULL,
    day1 VARCHAR(10) NOT NULL,
    day2 VARCHAR(10) NOT NULL,
    day3 VARCHAR(10) NOT NULL
) ENGINE=InnoDB;

INSERT INTO tmp_offering_catalog
    (seed_no, department_code, subject_title, faculty_email, room_number,
     start_time, day1, day2, day3)
VALUES
    (1,  'CAE',   'ACC 101',  'faculty1@umindanao.edu.ph',  'LR-201', '12:30:00', 'Monday',    'Wednesday', 'Friday'),
    (2,  'CAE',   'ACC 102',  'faculty1@umindanao.edu.ph',  'LR-201', '14:30:00', 'Tuesday',   'Thursday',  'Saturday'),
    (3,  'CAE',   'ACC 201',  'faculty1@umindanao.edu.ph',  'LR-201', '16:30:00', 'Monday',    'Tuesday',   'Thursday'),
    (4,  'CBAE',  'FM 201',   'faculty8@umindanao.edu.ph',  'LR-201', '13:30:00', 'Monday',    'Wednesday', 'Saturday'),
    (5,  'CBAE',  'FM 202',   'faculty8@umindanao.edu.ph',  'LR-201', '15:30:00', 'Wednesday', 'Friday',    'Saturday'),
    (6,  'CBAE',  'BA 101',   'faculty8@umindanao.edu.ph',  'LR-201', '17:30:00', 'Monday',    'Thursday',  'Saturday'),
    (7,  'CBAE',  'BA 102',   'faculty8@umindanao.edu.ph',  'LR-201', '19:30:00', 'Tuesday',   'Wednesday', 'Friday'),
    (8,  'CBAE',  'BA 103',   'faculty8@umindanao.edu.ph',  'LR-201', '20:30:00', 'Monday',    'Tuesday',   'Saturday'),
    (9,  'CCE',   'CS 201',   'faculty2@umindanao.edu.ph',  'LR-202', '12:30:00', 'Tuesday',   'Thursday',  'Saturday'),
    (10, 'CCE',   'CS 202',   'faculty2@umindanao.edu.ph',  'LR-202', '14:30:00', 'Monday',    'Tuesday',   'Thursday'),
    (11, 'CCE',   'IT 201',   'faculty2@umindanao.edu.ph',  'LR-202', '16:30:00', 'Wednesday', 'Friday',    'Saturday'),
    (12, 'CCE',   'IS 201',   'faculty2@umindanao.edu.ph',  'LR-201', '18:30:00', 'Monday',    'Wednesday', 'Friday'),
    (13, 'CEE',   'ENG 101',  'faculty3@umindanao.edu.ph',  'LR-301', '20:30:00', 'Monday',    'Wednesday', 'Friday'),
    (14, 'CEE',   'ENG 102',  'faculty3@umindanao.edu.ph',  'LR-202', '13:30:00', 'Tuesday',   'Wednesday', 'Friday'),
    (15, 'CEE',   'ENG 104',  'faculty3@umindanao.edu.ph',  'LR-202', '15:30:00', 'Monday',    'Thursday',  'Saturday'),
    (16, 'CEE',   'CE 201',   'faculty3@umindanao.edu.ph',  'LR-202', '17:30:00', 'Monday',    'Wednesday', 'Saturday'),
    (17, 'CEE',   'CE 202',   'faculty3@umindanao.edu.ph',  'LR-202', '19:30:00', 'Tuesday',   'Thursday',  'Saturday'),
    (18, 'CAFAE', 'AR 102',   'faculty6@umindanao.edu.ph',  'LR-301', '14:30:00', 'Monday',    'Wednesday', 'Friday'),
    (19, 'CASE',  'PSY 101',  'faculty7@umindanao.edu.ph',  'LR-301', '12:30:00', 'Monday',    'Tuesday',   'Thursday'),
    (20, 'CASE',  'PSY 201',  'faculty7@umindanao.edu.ph',  'LR-101', '14:30:00', 'Wednesday', 'Friday',    'Saturday'),
    (21, 'CASE',  'POL 101',  'faculty7@umindanao.edu.ph',  'LR-301', '16:30:00', 'Monday',    'Wednesday', 'Friday'),
    (22, 'CASE',  'ENV 101',  'faculty7@umindanao.edu.ph',  'LR-202', '18:30:00', 'Tuesday',   'Thursday',  'Saturday'),
    (23, 'CASE',  'SW 101',   'faculty7@umindanao.edu.ph',  'LR-202', '20:30:00', 'Monday',    'Thursday',  'Saturday'),
    (24, 'CCJE',  'CRIM 101', 'faculty9@umindanao.edu.ph',  'LR-301', '15:30:00', 'Monday',    'Wednesday', 'Friday'),
    (25, 'CHE',   'THC 101',  'faculty5@umindanao.edu.ph',  'LR-301', '13:30:00', 'Monday',    'Thursday',  'Saturday'),
    (26, 'CHE',   'THC 102',  'faculty5@umindanao.edu.ph',  'LR-101', '16:30:00', 'Tuesday',   'Thursday',  'Saturday'),
    (27, 'CHE',   'THC 103',  'faculty5@umindanao.edu.ph',  'LR-301', '19:30:00', 'Monday',    'Wednesday', 'Friday'),
    (28, 'CTE',   'EDUC 101', 'faculty4@umindanao.edu.ph',  'LR-101', '12:30:00', 'Wednesday', 'Friday',    'Saturday'),
    (29, 'CTE',   'EDUC 102', 'faculty4@umindanao.edu.ph',  'LR-101', '15:30:00', 'Tuesday',   'Thursday',  'Saturday'),
    (30, 'CTE',   'EDUC 103', 'faculty4@umindanao.edu.ph',  'LR-301', '18:30:00', 'Monday',    'Tuesday',   'Thursday'),

    -- Ten current-semester offerings intentionally have no faculty load.
    (31, 'CAE',   'ACC 202',  NULL,                        'LR-102', '12:30:00', 'Tuesday',   'Thursday',  'Saturday'),
    (32, 'CBAE',  'MM 201',   NULL,                        'LR-101', '13:30:00', 'Monday',    'Wednesday', 'Friday'),
    (33, 'CBAE',  'HRM 201',  NULL,                        'LR-102', '14:30:00', 'Monday',    'Wednesday', 'Saturday'),
    (34, 'CBAE',  'BE 201',   NULL,                        'LR-102', '15:30:00', 'Tuesday',   'Wednesday', 'Friday'),
    (35, 'CBAE',  'ENT 101',  NULL,                        'LR-102', '16:30:00', 'Monday',    'Tuesday',   'Thursday'),
    (36, 'CEE',   'ME 201',   NULL,                        'LR-301', '17:30:00', 'Tuesday',   'Thursday',  'Saturday'),
    (37, 'CTE',   'EED 201',  NULL,                        'LR-101', '18:30:00', 'Monday',    'Wednesday', 'Friday'),
    (38, 'CTE',   'SED 201',  NULL,                        'LR-101', '19:30:00', 'Tuesday',   'Thursday',  'Saturday'),
    (39, 'PS',    'MPA 201',  NULL,                        'LR-101', '20:30:00', 'Monday',    'Tuesday',   'Saturday'),
    (40, 'BED',   'KDR 102',  NULL,                        'LR-102', '17:30:00', 'Monday',    'Wednesday', 'Friday');

DROP TEMPORARY TABLE IF EXISTS tmp_offering_seed;
CREATE TEMPORARY TABLE tmp_offering_seed (
    semID INT NOT NULL,
    subject_code SMALLINT UNSIGNED NOT NULL,
    seed_no INT NOT NULL,
    department_code VARCHAR(20) NOT NULL,
    subject_title VARCHAR(150) NOT NULL,
    faculty_email VARCHAR(50) NULL,
    room_number VARCHAR(50) NOT NULL,
    start_time TIME NOT NULL,
    day1 VARCHAR(10) NOT NULL,
    day2 VARCHAR(10) NOT NULL,
    day3 VARCHAR(10) NOT NULL,
    PRIMARY KEY (semID, subject_code)
) ENGINE=InnoDB;

-- Reserve current-semester codes 1-3 for other sample records; the 30 staffed
-- records use 4-33, followed by the 10 no-faculty records using 34-43.
INSERT INTO tmp_offering_seed
    (semID, subject_code, seed_no, department_code, subject_title,
     faculty_email, room_number, start_time, day1, day2, day3)
SELECT sem.semID,
       cat.seed_no + CASE WHEN sem.school_year = '2026-2027' THEN 3 ELSE 0 END,
       cat.seed_no, cat.department_code, cat.subject_title,
       cat.faculty_email, cat.room_number, cat.start_time,
       cat.day1, cat.day2, cat.day3
FROM acad_sem sem
JOIN tmp_offering_catalog cat
  ON (sem.school_year = '2025-2026' AND sem.semester = '2nd Semester' AND cat.seed_no <= 30)
  OR (sem.school_year = '2026-2027' AND sem.semester = '1st Semester');

START TRANSACTION;

-- Refresh the reserved offer codes without disturbing other semester records.
INSERT INTO subject_offer (subjectID, semID, subject_code)
SELECT s.subjectID, seed.semID, seed.subject_code
FROM tmp_offering_seed seed
JOIN department d ON d.department_code = seed.department_code
JOIN subject s ON s.departmentID = d.departmentID
              AND s.title = seed.subject_title
              AND s.lecture_unit = 3
              AND s.lab_unit = 0
ON DUPLICATE KEY UPDATE subjectID = VALUES(subjectID);

-- Remove the prior seeded assignments/meetings first; schedule rows cascade.
DELETE fl
FROM faculty_load fl
JOIN subject_offer so ON so.offerID = fl.offerID
JOIN tmp_offering_seed seed ON seed.semID = so.semID
                           AND seed.subject_code = so.subject_code;

DELETE meeting
FROM offering_meeting meeting
JOIN subject_offer so ON so.offerID = meeting.offerID
JOIN tmp_offering_seed seed ON seed.semID = so.semID
                           AND seed.subject_code = so.subject_code;

-- Create three distinct lecture days for each three-unit course. Room/time
-- combinations are intentionally spread across five lecture rooms and nine
-- afternoon/evening start times, with no seeded room-time overlaps.
INSERT INTO offering_meeting
    (offerID, component_type, day_of_week, start_time, end_time, roomID)
SELECT so.offerID,
       'Lecture',
       CASE day_slot.day_no
           WHEN 1 THEN seed.day1
           WHEN 2 THEN seed.day2
           ELSE seed.day3
       END,
       seed.start_time,
       ADDTIME(seed.start_time, '01:00:00'),
       room.roomID
FROM tmp_offering_seed seed
JOIN subject_offer so ON so.semID = seed.semID
                     AND so.subject_code = seed.subject_code
JOIN room ON room.room_number = seed.room_number
         AND room.room_type = 'Lecture Room'
CROSS JOIN (
    SELECT 1 AS day_no
    UNION ALL SELECT 2
    UNION ALL SELECT 3
) day_slot;

-- Faculty offers are approved for these development examples; the 10 rows
-- with a NULL faculty email deliberately get no faculty_load or schedule rows.
INSERT INTO faculty_load
    (userProfileID, offerID, assigned_unit, is_overload, approval_status)
SELECT profile.userProfileID,
       so.offerID,
       s.lecture_unit + s.lab_unit,
       0,
       'Approved'
FROM tmp_offering_seed seed
JOIN subject_offer so ON so.semID = seed.semID
                     AND so.subject_code = seed.subject_code
JOIN subject s ON s.subjectID = so.subjectID
JOIN department d ON d.departmentID = s.departmentID
                 AND d.department_code = seed.department_code
JOIN `user` u ON u.email = seed.faculty_email
             AND u.role = 'Faculty'
JOIN user_profile profile ON profile.userID = u.userID
                         AND profile.departmentID = d.departmentID
WHERE seed.faculty_email IS NOT NULL;

INSERT INTO schedule (loadID, meetingID)
SELECT fl.loadID, meeting.meetingID
FROM faculty_load fl
JOIN subject_offer so ON so.offerID = fl.offerID
JOIN tmp_offering_seed seed ON seed.semID = so.semID
                           AND seed.subject_code = so.subject_code
JOIN offering_meeting meeting ON meeting.offerID = so.offerID
WHERE seed.faculty_email IS NOT NULL;

COMMIT;

DROP TEMPORARY TABLE tmp_offering_seed;
DROP TEMPORARY TABLE tmp_offering_catalog;
