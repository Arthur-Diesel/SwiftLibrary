using SwiftLibrary.Settings;
using SwiftLibrary.Data;
using SwiftLibrary.Contracts;
using SwiftLibrary.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();

var mongoDBSettings = builder.Configuration.GetSection("MongoDB").Get<SwiftLibraryDBSettings>();
if (mongoDBSettings == null)
{
    throw new InvalidOperationException("MongoDB configuration is missing or invalid.");
}
builder.Services.AddSingleton<SwiftLibraryDBSettings>(mongoDBSettings);
builder.Services.AddSingleton<SwiftLibraryDBContext>();
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IAuthorService, AuthorService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
