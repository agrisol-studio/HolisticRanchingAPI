using HolisticRanching.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Register application services
builder.Services.AddSingleton<IAnimalService, AnimalService>();
builder.Services.AddSingleton<IMatingSeasonService, MatingSeasonService>();
builder.Services.AddSingleton<IBirthService, BirthService>();
builder.Services.AddSingleton<INoteService, NoteService>();
builder.Services.AddSingleton<IPhotoService, PhotoService>();
builder.Services.AddSingleton<IAuthService, AuthService>();
builder.Services.AddSingleton<IReferenceDataService, ReferenceDataService>();

// Add CORS for development
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors();
app.UseAuthorization();
app.MapControllers();

app.Run();
