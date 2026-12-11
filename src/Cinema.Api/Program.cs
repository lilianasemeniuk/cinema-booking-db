using Cinema.Api.Repositories;

var builder = WebApplication.CreateBuilder(args);

Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<MovieRepository>();
builder.Services.AddScoped<ScreeningRepository>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/", () => "Cinema API працює");

app.MapGet("/movies", (MovieRepository repository) => repository.GetAll());

app.MapGet("/movies/{movieId}/screenings",
    (int movieId, int? page, int? pageSize, ScreeningRepository repository) =>
        repository.GetByMovie(movieId, page ?? 1, pageSize ?? 10));

app.Run();