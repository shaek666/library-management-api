using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = "Host=localhost;Port=5432;Username=postgres;Password=postgres;Database=thirdclassdb";

builder.Services.AddDbContext<LibraryDbContext>(options =>
{
    options.UseNpgsql(connectionString);
});

var app = builder.Build();

app.MapPost("/api/books", async (LibraryDbContext context, CreateBookDto dto, CancellationToken cancellationToken) =>
{
    var book = new Book
    {
        Title = dto.Title,
        Author = dto.Author,
        ISBN = dto.ISBN,
        AvailableCopies = dto.AvailableCopies
    };

    context.Books.Add(book);
    await context.SaveChangesAsync(cancellationToken);

    return Results.Created($"/api/books/{book.Id}", book);

});

app.MapPost("/api/members", async (LibraryDbContext context, CreateMemberDto dto, CancellationToken cancellationToken) =>
{
    var member = new Member
    {
        FullName = dto.FullName,
        Email = dto.Email,
        IsActive = true
    };

    context.Members.Add(member);
    await context.SaveChangesAsync(cancellationToken);

    return Results.Created($"/api/members/{member.Id}", member);
});

app.MapPost("/api/loans", async (LibraryDbContext context, CreateLoanDto dto, CancellationToken cancellationToken) =>
{

    var book = await context.Books.FindAsync(dto.BookId);
    if (book is null) return Results.NotFound("Book not found.");

    if(book.AvailableCopies <= 0) return Results.BadRequest("No Copies available.");

    var member = await context.Members.FindAsync(dto.MemberId);
    if(member is null) return Results.NotFound("Member not found or inactive.");

    book.AvailableCopies--;

    var loan = new Loan
    {
        BookId = dto.BookId,
        MemberId = dto.MemberId,
        BorrowedAt = dto.BorrowedAt,
        DueDate = dto.DueDate,
    };

    context.Loans.Add(loan);
    await context.SaveChangesAsync(cancellationToken);

    return Results.Created($"/api/loans/{loan.Id}", loan);
});

app.MapGet("/api/loans", async (LibraryDbContext context, CancellationToken cancellationToken) =>
{
    var loans = await context.Loans
        .Include(b => b.Book)
        .Include(m => m.Member)
        .ToListAsync(cancellationToken);

        var result = loans.Select(l => new
        {
            l.Id,
            l.BorrowedAt,
            l.DueDate,
            BookTitle = l.Book.Title,
            MemberName = l.Member.FullName
        });

    return Results.Ok(result);

});

app.Run();
