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
