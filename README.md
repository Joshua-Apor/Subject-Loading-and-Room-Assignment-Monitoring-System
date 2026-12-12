# IT13 Room Assignment Monitoring System Work Progress

## Prerequisites

* **Visual Studio 2022** (with the *.NET desktop development* workload installed)
* **MySQL Server** (via **Laragon**, **XAMPP**, or standalone MySQL Server)
* **Database Client** (**SQLyog**, **HeidiSQL**, **phpMyAdmin**, or **MySQL Workbench**)
* **MySql.Data** NuGet package (`MySql.Data.MySqlClient`)

---

## Database Setup (Required Before Running)

1. **Start MySQL:**
   * **Laragon:** Open Laragon and click **Start All** (ensure MySQL is running on port `3306`).
   * **XAMPP:** Open XAMPP Control Panel and start **MySQL** (and **Apache** if using phpMyAdmin).
2. **Open your MySQL client** (**SQLyog**, **HeidiSQL**, **MySQL Workbench**, or **phpMyAdmin**) and connect to `localhost` (`root`, blank password by default).
3. **Import the Schema:**
   * Create the database `db_subject_loading`.
   * Execute the `.sql` schema script located in the `Database/` folder.
4. **Seed the `department` table** (required so user registration does not trigger a foreign key constraint error on `fk_userprofile_dept`):

## TO DO:

### Validation and Error Handling:
- Validate required input fields.
- Validate numeric fields.
- Validate time slot selections.
- Prevent invalid schedule assignments.
- Implement database exception handling.
- Implement confirmation dialogs for deleting records.
- Display appropriate success and error messages.
- Prevent application crashes caused by invalid input.
- Test all CRUD operations.

### Optional Tasks:

#### User Management Module
- **Faculty Account**
  - View personal schedule.
  - View room assignments.
  - Request schedule changes.
- **Registrar Account**
  - Manage subject loading.
  - Assign rooms.
  - Generate reports.

#### Faculty Loading Module
- Handle overload assignments with approval workflow.

#### Schedule Management Module
- Schedule templates.

#### Reporting Module
- Faculty loading reports (per faculty, per department).
- Room utilization reports.
- Master schedule (per program, per year level).
- Conflict reports.
- Export to PDF/Excel.

---

## IN PROGRESS:

[Joshua-Apor]
- Cleanup of commits, hardcoded and repetitive codes 

---

## DONE:

### UI Design: [AntonSanchez]
- Dashboard Form
- Login Form
- Signup Form
- Main Form
- Reports Form
- Rooms Form
- Schedules Form
- Subjects Form
- Users Form
- Faculty Form

### Database Design and Setup: [ShakeRattleAndRoll]
- Create the project database. 
- Create the Users table.
- Create the Departments table.
- Create the AcademicTerms table.
- Create the Subjects table.
- Create the Faculty table.
- Create the Rooms table.
- Create the TimeSlots table.
- Create the FacultyLoads table.
- Create the Schedules table.
- Create the ScheduleConflicts table.
- Define primary keys and foreign keys.
- Establish table relationships and cardinality.
- Apply database normalization (3NF).
- Configure C# database connection.

### OOP and Project Architecture: [ShakeRattleAndRoll]
- Create the User base class.
- Create the Admin class (inherits User).
- Create the Faculty class (inherits User).
- Create the Registrar class (inherits User).
- Create the Subject class.
- Create the Room class.
- Create the Schedule class.
- Create the TimeSlot class.
- Create the Department class.
- Create the AcademicTerm class.
- Create the FacultyLoad class.
- Create the ScheduleConflictChecker class.

### User Management Module: [ShakeRattleAndRoll]
- Implement Email validation. 
- Implement user login authentication.
- Implement password validation.
- Implement adding user accounts.

### QOL [ShakeRattleAndRoll]
- Added Eye Toggle Password
- Visual Database Connection Indicator (Login/Signup)

### User Management Module: [danicavillaver7]
- Implement role-based access control.
- Implement editing user accounts.
- Implement deleting user accounts.
- Implement searching and filtering users.
- Implement account activation/deactivation.
- Connect User Management DataGridView to database.

### Subject Management Module: [danicavillaver7]
- Implement adding subjects.
- Implement editing subject information.
- Implement deleting subjects.
- Implement searching subjects.
- Implement subject code validation.
- Implement subject units management.
- Implement department and program assignment.
- Implement subject offerings per academic term.
- Implement lecture and laboratory components.
- Display subject records in DataGridView.

### Faculty Loading Module: [danicavillaver7]
- Display available faculty members.
- Display available subjects.
- Implement subject assignment to faculty.
- Implement teaching load calculation.
- Implement maximum teaching load configuration.
- Calculate total teaching units.
- Calculate total teaching hours.
- Prevent faculty loading beyond the allowed limit.
- Display faculty teaching load.
- Validate faculty schedule availability.

### Room Assignment Module: [Joshua-Apor]
- Implement adding rooms.
- Implement editing room information.
- Implement deleting rooms.
- Implement room capacity management.
- Implement room type classification.
- Display available rooms.
- Implement room assignment to classes.
- Prevent double-booking of rooms.
- Implement room availability checking.
- Create visual room availability calendar.
- Display room utilization information.

### Schedule Management Module: [Joshua-Apor]
- Implement schedule creation.
- Implement schedule editing.
- Implement schedule deletion.
- Implement day and time slot selection.
- Implement faculty assignment.
- Implement room assignment.
- Implement subject assignment.
- Implement schedule search and filtering.
- Implement schedule conflict detection for faculty.
- Implement schedule conflict detection for rooms.
- Implement block scheduling support.
- Display the master class schedule.
- Refresh schedule information when changes occur.

### Dashboard and System Integration: [AntonSanchez]
- Display total registered subjects.
- Display total faculty members.
- Display total available rooms.
- Display total scheduled classes.
- Display pending notifications.
- Integrate all modules with the dashboard.
- Implement navigation between forms.
- Implement role-based dashboard access.
- Ensure database updates reflect across forms.

### Fixed Bugs/Added Changes: [Joshua-Apor]
- Added subject title and subject description
- Users password hashed when passed to database
- Update subject units (minimum of 1, maximum of 5)
- Moved subject code to subject offerings
- Added Programs table
- Added Subject Program table
- Added Programs data seeds
- Add Subject now shows the program data seeds
- Added Subject data seeds

### Semestral Viewing and Adding:
- Add Semestral year
- Create frmSemHistory [ShakeRattleAndRoll]

- Fix term to sem
- Added vieiwing of old sem datas
- Added current sem decision
- Error validation for duplicate sem [Joshua-Apor]

