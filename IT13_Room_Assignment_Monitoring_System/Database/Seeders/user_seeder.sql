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