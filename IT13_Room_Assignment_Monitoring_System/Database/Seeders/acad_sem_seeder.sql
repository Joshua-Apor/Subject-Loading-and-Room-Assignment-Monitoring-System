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
