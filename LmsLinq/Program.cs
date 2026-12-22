using LmsLinq;
using LmsLinq.Data;
using LmsLinq.Models;

var db = LmsDb.CreateSeeded(seed: 42);


// Q01


var today = new DateTime(2026, 3, 15);

var inactiveStudents = db.StudentList
    .Where(student => student.AdmissionDate.Year == 2025)
    .Where(student => student.User.LastLoginAtUtc == null
    || student.User.LastLoginAtUtc <= today.AddDays(-30))
    .OrderBy(student => student.User.LastLoginAtUtc)
    .Select(student => new
    {
        student.StudentNumber,
        student.User.FirstName,
        student.User.LastName,
        LastLogin = student.User.LastLoginAtUtc
    });

foreach (var student in inactiveStudents)
    Console.WriteLine($"{student.StudentNumber} {student.FirstName} {student.LastName} " +
    $"last login: {student.LastLogin?.ToString("yyyy-MM-dd") ?? "never"}");


// Query Syntax

var inactiveStudentsQuery =
    from student in db.StudentList
    where student.AdmissionDate.Year == 2025
    where student.User.LastLoginAtUtc == null
    || student.User.LastLoginAtUtc <= today.AddDays(-30)
    orderby student.User.LastLoginAtUtc
    select new
    {
        student.StudentNumber,
        student.User.FirstName,
        student.User.LastName,
        LastLogin = student.User.LastLoginAtUtc
    };

foreach (var student in inactiveStudentsQuery)
    Console.WriteLine($"{student.StudentNumber} {student.FirstName} {student.LastName} " +
    $"last login: {student.LastLogin?.ToString("yyyy-MM-dd") ?? "never"}");



// Q02


var firstModule = db.CourseModuleList
    .Where(module => module.Course.Code == "CS101"
    && module.SortOrder == 1)
    .SelectMany(module => module.Lessons)
    .OrderBy(lesson => lesson.SortOrder)
    .Select(lesson => new
    {
        lesson.Title,
        Minutes = lesson.EstimatedMinutes ?? 0
    });

foreach (var lesson in firstModule)
    Console.WriteLine($"{lesson.Title} ({lesson.Minutes} min)");

Console.WriteLine($"Total time: {firstModule.Sum(lesson => lesson.Minutes)} min");


// Query Syntax

var firstModuleQuery =
    from module in db.CourseModuleList
    where module.Course.Code == "CS101" && module.SortOrder == 1
    from lesson in module.Lessons
    orderby lesson.SortOrder
    select new
    {
        lesson.Title,
        Minutes = lesson.EstimatedMinutes ?? 0
    };

foreach (var lesson in firstModuleQuery)
    Console.WriteLine($"{lesson.Title} ({lesson.Minutes} min)");

Console.WriteLine($"Total time: {firstModuleQuery.Sum(lesson => lesson.Minutes)} min");



// Q03


var emptySections = db.SectionList
    .Where(section => section.Term.TermCode == "2026-SPRING")
    .Where(section => section.Enrollments.Count(enrollment =>
        enrollment.EnrollmentStatus.Code == "ENROLLED") == 0)
    .OrderBy(section => section.SectionCode)
    .Select(section => new
    {
        section.SectionCode,
        section.Course.Title,
        section.Capacity
    });

foreach (var section in emptySections)
    Console.WriteLine($"{section.SectionCode} {section.Title} (capacity {section.Capacity})");



// Q04


var seniorInstructors = db.InstructorList
    .Where(instructor => instructor.Department.Code == "SE")
    .OrderBy(instructor => instructor.HireDate)
    .Take(5)
    .Select(instructor => new
    {
        instructor.HireDate,
        instructor.User.FirstName,
        instructor.User.LastName,
        instructor.AcademicTitle
    });

foreach (var instructor in seniorInstructors)
    Console.WriteLine($"{instructor.HireDate:yyyy-MM-dd} " +
    $"{instructor.FirstName} {instructor.LastName}, {instructor.AcademicTitle}");



// Q05


var studentWeek = db.StudentList
    .Where(student => student.StudentNumber == "S202500108")
    .SelectMany(student => student.Enrollments)
    .Where(enrollment => enrollment.Section.Term.TermCode == "2026-SPRING"
    && enrollment.EnrollmentStatus.Code == "ENROLLED")
    .SelectMany(enrollment => enrollment.Section.MeetingSlots)
    .OrderBy(slot => slot.DayCode == 'S' ? 0
        : slot.DayCode == 'M' ? 1
        : slot.DayCode == 'T' ? 2
        : slot.DayCode == 'W' ? 3
        : slot.DayCode == 'R' ? 4 : 5)
    .ThenBy(slot => slot.StartTime)
    .Select(slot => new
    {
        slot.DayCode,
        slot.StartTime,
        slot.EndTime,
        slot.Section.Course.Code,
        slot.Section.Course.Title,
        Room = slot.Section.Location
    });

foreach (var lesson in studentWeek)
    Console.WriteLine($"{lesson.DayCode} {lesson.StartTime:HH:mm}-{lesson.EndTime:HH:mm} " +
    $"{lesson.Code} {lesson.Title} @ {lesson.Room}");



// Q06


var instructorToday = new DateTime(2026, 3, 15);

var instructorSections = db.InstructorList
    .Where(instructor => instructor.EmployeeNumber == "EMP-2015-1000")
    .SelectMany(instructor => instructor.SectionAssignments)
    .Where(sectionInstructor =>
        sectionInstructor.Section.Term.TermCode == "2026-SPRING")
    .Select(sectionInstructor => sectionInstructor.Section)
    .OrderByDescending(section => section.Enrollments.Count(enrollment =>
        enrollment.EnrollmentStatus.Code == "ENROLLED") * 100m / section.Capacity)
    .Select(section => new
    {
        section.SectionCode,
        Enrolled = section.Enrollments.Count(enrollment =>
            enrollment.EnrollmentStatus.Code == "ENROLLED"),
        section.Capacity,
        Fill = section.Enrollments.Count(enrollment =>
            enrollment.EnrollmentStatus.Code == "ENROLLED") * 100 / section.Capacity,
        Waitlist = section.Enrollments.Count(enrollment =>
            enrollment.EnrollmentStatus.Code == "WAITLIST")
    });

foreach (var section in instructorSections)
    Console.WriteLine($"{section.SectionCode} {section.Enrolled}/{section.Capacity} " +
    $"({section.Fill}%) waitlist {section.Waitlist}");


// Q07


var paymentMethods = db.PaymentMethodList
    .Select(paymentMethod => new
    {
        paymentMethod.Name,
        Payments = paymentMethod.Payments
            .Where(payment => payment.Status == 2
            && payment.CurrencyCode == "EGP"),
        Total = paymentMethod.Payments
            .Where(payment => payment.Status == 2
            && payment.CurrencyCode == "EGP")
            .Sum(payment => payment.Amount),
        Largest = paymentMethod.Payments
            .Where(payment => payment.Status == 2
            && payment.CurrencyCode == "EGP")
            .Select(payment => payment.Amount)
            .DefaultIfEmpty(0)
            .Max()
    })
    .OrderByDescending(paymentMethod => paymentMethod.Total);

foreach (var paymentMethod in paymentMethods)
    Console.WriteLine($"{paymentMethod.Name,-45} " +
    $"{paymentMethod.Total:N0} EGP   largest {paymentMethod.Largest:N0}");



// Q08


var freeInstructors = db.InstructorList
    .Where(instructor => !instructor.SectionAssignments.Any(sectionInstructor =>
        sectionInstructor.Section.Term.TermCode == "2026-SPRING"))
    .OrderBy(instructor => instructor.Department.Code)
    .Select(instructor => new
    {
        Department = instructor.Department.Code,
        instructor.User.FirstName,
        instructor.User.LastName,
        instructor.AcademicTitle
    });

foreach (var instructor in freeInstructors)
    Console.WriteLine($"{instructor.Department} {instructor.FirstName} " +
    $"{instructor.LastName} ({instructor.AcademicTitle})");


// Q09

var courseSearch = db.CourseList
    .Where(course => course.Title.ToLower().Contains("data"));

var programSearch = db.ProgramList
    .Where(program => program.Name.ToLower().Contains("data"));

var departmentSearch = db.DepartmentList
    .Where(department => department.Name.ToLower().Contains("data"));

var globalResultsCount = courseSearch.Count()
    + programSearch.Count()
    + departmentSearch.Count();

var coursesTab = courseSearch
    .OrderBy(course => course.Code)
    .Select(course => new
    {
        course.Code,
        course.Title
    });

Console.WriteLine($"{globalResultsCount} results; Courses tab:");

foreach (var course in coursesTab)
    Console.WriteLine($"{course.Code} {course.Title}");


// Q10

var nextStudents = db.SectionList
    .Where(section => section.Term.TermCode == "2026-SPRING")
    .Where(section => section.Enrollments.Count(enrollment =>
        enrollment.EnrollmentStatus.Code == "ENROLLED") < section.Capacity)
    .Where(section => section.Enrollments.Any(enrollment =>
        enrollment.EnrollmentStatus.Code == "WAITLIST"))
    .Select(section => new
    {
        section.SectionCode,
        NextStudent = section.Enrollments
            .Where(enrollment => enrollment.EnrollmentStatus.Code == "WAITLIST")
            .OrderBy(enrollment => enrollment.WaitlistPosition)
            .Select(enrollment => new
            {
                enrollment.Student.StudentNumber,
                enrollment.WaitlistPosition
            })
            .FirstOrDefault()
    })
    .Where(section => section.NextStudent != null)
    .OrderBy(section => section.SectionCode);

foreach (var section in nextStudents)
    Console.WriteLine($"{section.SectionCode}: promote " +
    $"{section.NextStudent!.StudentNumber} " +
    $"(waitlist #{section.NextStudent.WaitlistPosition})");


// Q11

int page = 2;
int size = 10;

var roster = db.SectionList
    .Where(section => section.SectionCode == "CS101-T6-S1")
    .SelectMany(section => section.Enrollments)
    .Where(enrollment => enrollment.EnrollmentStatus.Code == "ENROLLED")
    .OrderBy(enrollment => enrollment.Student.User.LastName)
    .ThenBy(enrollment => enrollment.Student.User.FirstName)
    .Skip((page - 1) * size)
    .Take(size)
    .Select(enrollment => new
    {
        enrollment.Student.User.LastName,
        enrollment.Student.User.FirstName
    });

foreach (var student in roster)
    Console.WriteLine($"{student.LastName}, {student.FirstName}");


// Q12


var invoice = db.InvoiceList
    .Where(invoice => invoice.InvoiceNumber ==
        "INV-2026-SPRING-S202100014")
    .Select(invoice => new
    {
        invoice.InvoiceNumber,
        invoice.TotalAmount,
        invoice.PaidAmount,
        Remaining = invoice.TotalAmount - invoice.PaidAmount,
        Items = invoice.Items.Select(item => new
        {
            item.Description,
            Amount = item.LineAmount ?? item.Quantity * item.UnitPrice
        })
    })
    .FirstOrDefault();

if (invoice != null)
{
    foreach (var item in invoice.Items)
        Console.WriteLine($"{item.Description,-45} {item.Amount:N0}");

    Console.WriteLine($"Total {invoice.TotalAmount:N0} " +
    $"Paid {invoice.PaidAmount:N1} Remaining {invoice.Remaining:N1}");
}


// Q13

var unpaidEmails = db.StudentList
    .Where(student => student.Invoices.Any(invoice =>
        invoice.PaidAmount < invoice.TotalAmount))
    .Select(student => student.User.Email)
    .Distinct()
    .OrderBy(email => email)
    .Select((email, index) => new
    {
        Email = email,
        Batch = index / 100
    })
    .GroupBy(email => email.Batch);

foreach (var batch in unpaidEmails)
{
    var firstEmail = batch.First().Email;
    var lastEmail = batch.Last().Email;

    Console.WriteLine($"batch of {batch.Count()}: {firstEmail} .. {lastEmail}");
}


// Q14

var studentProgram = db.StudentList
    .Where(student => student.StudentNumber == "S202400059")
    .Select(student => new
    {
        Student = student,
        Membership = student.Memberships
            .Where(membership => membership.IsActive)
            .FirstOrDefault()
    })
    .Where(result => result.Membership != null)
    .Select(result => new
    {
        result.Student,
        result.Membership!.Program
    })
    .Select(result => new
    {
        result.Student,
        result.Program,
        PassedCourses = result.Student.Enrollments
            .Where(enrollment => enrollment.FinalScore != null
            && enrollment.FinalScore >= enrollment.Section.Course.PassingScore)
            .Select(enrollment => enrollment.Section.CourseId)
            .Distinct()
    });

foreach (var result in studentProgram)
{
    var availableCourses = result.Program.ProgramCourses
        .Where(programCourse => !result.PassedCourses.Contains(programCourse.CourseId))
        .Where(programCourse => programCourse.Course.Prerequisites.All(prerequisite =>
            result.Student.Enrollments.Any(enrollment =>
                enrollment.Section.CourseId == prerequisite.PrerequisiteCourseId
                && enrollment.FinalScore != null
                && enrollment.FinalScore >= prerequisite.MinimumGradePercent)))
        .OrderBy(programCourse => programCourse.Course.Code)
        .Select(programCourse => programCourse.Course.Code);

    Console.WriteLine($"{result.Program.Code}, " +
    $"passed {result.PassedCourses.Count()} courses");

    Console.WriteLine(string.Join(", ", availableCourses));
}


// Q15

var probationStudents = db.StudentList
    .Where(student => student.CurrentGpa != null
    && student.CurrentGpa < 2.0m)
    .SelectMany(student => student.Enrollments)
    .Where(enrollment => enrollment.Section.Term.TermCode == "2026-SPRING"
    && enrollment.EnrollmentStatus.Code == "ENROLLED")
    .Where(enrollment => enrollment.AttendanceRecords.Any(record =>
        record.AttendanceStatus.Code == "ABSENT"))
    .OrderBy(enrollment => enrollment.Student.CurrentGpa)
    .Select(enrollment => new
    {
        enrollment.Student.StudentNumber,
        GPA = enrollment.Student.CurrentGpa,
        Course = enrollment.Section.Course.Code
    });

foreach (var enrollment in probationStudents)
    Console.WriteLine($"{enrollment.StudentNumber} {enrollment.GPA:F2} " +
    $"{enrollment.Course}");


// Q16

var perfectAttendance = db.EnrollmentList
    .Where(enrollment => enrollment.Section.Term.TermCode == "2025-SPRING")
    .Where(enrollment => enrollment.Section.AttendanceSessions.Count > 0)
    .Where(enrollment => enrollment.Section.AttendanceSessions.All(session =>
        enrollment.AttendanceRecords.Any(record =>
            record.AttendanceSessionId == session.Id
            && record.AttendanceStatus.CountsAsPresent
            && record.MinutesLate == 0)))
    .OrderBy(enrollment => enrollment.Student.StudentNumber)
    .Select(enrollment => new
    {
        enrollment.Student.StudentNumber,
        Course = enrollment.Section.Course.Code,
        Sessions = enrollment.Section.AttendanceSessions.Count
    });

foreach (var enrollment in perfectAttendance)
    Console.WriteLine($"{enrollment.StudentNumber} {enrollment.Course} " +
    $"({enrollment.Sessions} sessions)");


// Q17


var atRiskStudents = db.StudentList
    .Where(student => student.CurrentGpa != null
    && student.CurrentGpa < 2.0m)
    .Where(student => student.Enrollments.Any(enrollment =>
        enrollment.Section.Term.TermCode == "2026-SPRING"
        && enrollment.EnrollmentStatus.Code == "ENROLLED"))
    .Where(student => student.Invoices.Any(invoice =>
        invoice.TotalAmount > invoice.PaidAmount))
    .Select(student => new
    {
        student.StudentNumber,
        GPA = student.CurrentGpa,
        Debt = student.Invoices.Sum(invoice =>
            invoice.TotalAmount - invoice.PaidAmount)
    })
    .Where(student => student.Debt > 0)
    .OrderBy(student => student.GPA)
    .ThenByDescending(student => student.Debt);

foreach (var student in atRiskStudents)
    Console.WriteLine($"{student.StudentNumber} GPA {student.GPA:F2} " +
    $"owes {student.Debt:N1}");


// Q18

var hardestCourses = db.EnrollmentList
    .Where(enrollment => enrollment.Section.Term.TermCode == "2025-SPRING"
    && enrollment.FinalScore != null)
    .GroupBy(enrollment => enrollment.Section.Course)
    .Select(courseGroup => new
    {
        Course = courseGroup.Key,
        Average = courseGroup.Average(enrollment => enrollment.FinalScore!.Value),
        Minimum = courseGroup.Min(enrollment => enrollment.FinalScore!.Value),
        Maximum = courseGroup.Max(enrollment => enrollment.FinalScore!.Value)
    })
    .OrderBy(course => course.Average)
    .Take(5);

foreach (var course in hardestCourses)
    Console.WriteLine($"{course.Course.Code} avg {course.Average:F2} " +
    $"min {course.Minimum:F2} max {course.Maximum:F2}");


// Q19

var transcript = db.StudentList
    .Where(student => student.StudentNumber == "S202300178")
    .Select(student => new
    {
        student.StudentNumber,
        Enrollments = student.Enrollments
            .Where(enrollment => enrollment.FinalScore != null)
            .OrderBy(enrollment => enrollment.Section.Term.StartDate)
            .ThenBy(enrollment => enrollment.Section.Course.Code)
            .Select(enrollment => new
            {
                Term = enrollment.Section.Term.TermCode,
                Course = enrollment.Section.Course.Code,
                enrollment.FinalGrade,
                Credits = enrollment.FinalScore >=
                    enrollment.Section.Course.PassingScore
                    ? enrollment.Section.Course.CreditHours : 0
            }),
        LastTerm = student.Enrollments
            .Where(enrollment => enrollment.FinalScore != null)
            .OrderByDescending(enrollment => enrollment.Section.Term.StartDate)
            .Select(enrollment => enrollment.Section.Term.TermCode)
            .FirstOrDefault()
    });

foreach (var result in transcript)
{
    foreach (var enrollment in result.Enrollments)
        Console.WriteLine($"{enrollment.Term} {enrollment.Course} " +
        $"{enrollment.FinalGrade} {enrollment.Credits}h");

    Console.WriteLine($"Last term studied: {result.LastTerm ?? "none"}");
}


// Q20

var extraSections = db.CourseList
    .Select(course => new
    {
        Course = course,
        Sections = course.Sections
            .Where(section => section.Term.TermCode == "2026-SPRING")
    })
    .Where(course => course.Sections.Count() > 0)
    .Where(course => course.Sections.All(section =>
        section.Enrollments.Count(enrollment =>
            enrollment.EnrollmentStatus.Code == "ENROLLED")
        * 100m / section.Capacity >= 80))
    .Where(course => course.Sections.Any(section =>
        section.Enrollments.Any(enrollment =>
            enrollment.EnrollmentStatus.Code == "WAITLIST")))
    .OrderBy(course => course.Course.Code)
    .Select(course => new
    {
        course.Course.Code,
        SectionsCount = course.Sections.Count()
    });

foreach (var course in extraSections)
    Console.WriteLine($"{course.Code}: {course.SectionsCount} sections");