var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var courses = new List<Course>
{
    new(1, "MIS 231 - Pazarlama (Marketing)", 3, "Dr. Tuğrul Oğuzhan"),
    new(2, "MIS 259 - Python'a Giriş (Introduction to Python)", 4, "Dr. Görkem Erdoğan"),
    new(3, "MIS 241 - Web Tasarımı ve Geliştirme (Web Design and Development)", 4, "Dr. Selim Sürücü"),
    new(4, "Statistics", 5, "Irmak Uzunbayar"),
    new(5, "CMM", 3, "Ayşe Özdemir"),
    new(6, "English Technical Communication", 2, "Bükte Akkoyunlu")
};

app.MapGet("/courses", () => Results.Ok(courses));

app.MapGet("/courses/{id:int}", (int id) =>
{
    var course = courses.FirstOrDefault(c => c.Id == id);
    return course is not null ? Results.Ok(course) : Results.NotFound();
});

app.MapPost("/courses", (Course newCourse) =>
{
    courses.Add(newCourse);
    return Results.Created($"/courses/{newCourse.Id}", newCourse);
});

app.MapPut("/courses/{id:int}", (int id, Course updatedCourse) =>
{
    var index = courses.FindIndex(c => c.Id == id);
    if (index == -1)
        return Results.NotFound();

    courses[index] = updatedCourse with { Id = id };
    return Results.NoContent();
});

app.MapDelete("/courses/{id:int}", (int id) =>
{
    var course = courses.FirstOrDefault(c => c.Id == id);
    if (course is null)
        return Results.NotFound();

    courses.Remove(course);
    return Results.NoContent();
});

app.Run();

record Course(int Id, string Name, int Credits, string Instructor);
